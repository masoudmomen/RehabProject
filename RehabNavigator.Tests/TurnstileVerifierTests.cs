using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Rehab.Infrastructure.Settings;
using Rehab.Infrastructure.Turnstile;

namespace RehabNavigator.Tests
{
    public class TurnstileVerifierTests
    {
        private const string Secret = "test-secret";
        private const string Token = "test-token";

        private sealed class FakeHandler : HttpMessageHandler
        {
            private readonly Func<HttpResponseMessage> _respond;
            public int CallCount { get; private set; }
            public string? LastBody { get; private set; }
            public Uri? LastUri { get; private set; }

            public FakeHandler(Func<HttpResponseMessage> respond) => _respond = respond;

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                CallCount++;
                LastUri = request.RequestUri;
                LastBody = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
                return _respond();
            }
        }

        private static FakeHandler Respond(string json, HttpStatusCode status = HttpStatusCode.OK) =>
            new(() => new HttpResponseMessage(status) { Content = new StringContent(json) });

        private static TurnstileVerifier CreateVerifier(FakeHandler handler, string secret = Secret, string expectedHostname = "") =>
            new(new HttpClient(handler),
                Options.Create(new TurnstileSettings { SecretKey = secret, ExpectedHostname = expectedHostname }),
                NullLogger<TurnstileVerifier>.Instance);

        [Fact]
        public async Task VerifyAsync_WhenCloudflareReturnsSuccess_ShouldReturnTrueAndPostSecretAndToken()
        {
            // Arrange
            var handler = Respond("""{"success":true,"hostname":"rehabnavigator.com","action":"contact"}""");
            var verifier = CreateVerifier(handler, expectedHostname: "rehabnavigator.com");

            // Act
            var result = await verifier.VerifyAsync(Token, "contact");

            // Assert
            Assert.True(result);
            Assert.Equal(TurnstileVerifier.SiteverifyUri, handler.LastUri);
            Assert.Contains("secret=test-secret", handler.LastBody);
            Assert.Contains("response=test-token", handler.LastBody);
        }

        [Fact]
        public async Task VerifyAsync_WhenCloudflareReturnsUnsuccessful_ShouldReturnFalse()
        {
            // Arrange
            var verifier = CreateVerifier(Respond("""{"success":false,"error-codes":["timeout-or-duplicate"]}"""));

            // Act
            var result = await verifier.VerifyAsync(Token);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task VerifyAsync_WhenHostnameDoesNotMatch_ShouldReturnFalse()
        {
            // Arrange
            var verifier = CreateVerifier(
                Respond("""{"success":true,"hostname":"evil.example"}"""),
                expectedHostname: "rehabnavigator.com");

            // Act
            var result = await verifier.VerifyAsync(Token);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task VerifyAsync_WhenActionDoesNotMatch_ShouldReturnFalse()
        {
            // Arrange
            var verifier = CreateVerifier(Respond("""{"success":true,"action":"claim"}"""));

            // Act
            var result = await verifier.VerifyAsync(Token, "contact");

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task VerifyAsync_WhenTokenIsMissing_ShouldReturnFalseWithoutCallingCloudflare(string? token)
        {
            // Arrange
            var handler = Respond("""{"success":true}""");
            var verifier = CreateVerifier(handler);

            // Act
            var result = await verifier.VerifyAsync(token);

            // Assert
            Assert.False(result);
            Assert.Equal(0, handler.CallCount);
        }

        [Fact]
        public async Task VerifyAsync_WhenTokenIsTooLong_ShouldReturnFalseWithoutCallingCloudflare()
        {
            // Arrange
            var handler = Respond("""{"success":true}""");
            var verifier = CreateVerifier(handler);

            // Act
            var result = await verifier.VerifyAsync(new string('a', TurnstileVerifier.MaxTokenLength + 1));

            // Assert
            Assert.False(result);
            Assert.Equal(0, handler.CallCount);
        }

        [Fact]
        public async Task VerifyAsync_WhenSecretKeyIsMissing_ShouldReturnFalseWithoutCallingCloudflare()
        {
            // Arrange
            var handler = Respond("""{"success":true}""");
            var verifier = CreateVerifier(handler, secret: "");

            // Act
            var result = await verifier.VerifyAsync(Token);

            // Assert
            Assert.False(result);
            Assert.Equal(0, handler.CallCount);
        }

        [Theory]
        [InlineData(HttpStatusCode.InternalServerError, """{"success":true}""")]
        [InlineData(HttpStatusCode.OK, "not json")]
        public async Task VerifyAsync_WhenResponseIsAnErrorOrInvalid_ShouldReturnFalse(HttpStatusCode status, string body)
        {
            // Arrange
            var verifier = CreateVerifier(Respond(body, status));

            // Act
            var result = await verifier.VerifyAsync(Token);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task VerifyAsync_WhenRequestTimesOut_ShouldReturnFalse()
        {
            // Arrange: HttpClient surfaces its timeout as a TaskCanceledException.
            var verifier = CreateVerifier(new FakeHandler(() => throw new TaskCanceledException("timeout")));

            // Act
            var result = await verifier.VerifyAsync(Token);

            // Assert
            Assert.False(result);
        }
    }
}
