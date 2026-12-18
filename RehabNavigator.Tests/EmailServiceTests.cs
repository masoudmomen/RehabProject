using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Rehab.Application.Email;
using Xunit;
namespace RehabNavigator.Tests
{
    public class EmailServiceTests
    {
        [Fact]
        public async Task SendEmailAsync_WhenRecipientContainsCRLF_ShouldThrowException()
        {
            // Arrange
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Email:From"] = "admin@rehabnavigator.com"
                })
                .Build();

            var logger = NullLogger<EmailService>.Instance;
            var emailService = new EmailService(config, logger);

            var recipients = new[]
            {
              "maryam@example.com\r\nBcc: attacker@example.com"
            };

            // Act
            await Assert.ThrowsAsync<MimeKit.ParseException>(() =>
     emailService.SendEmailAsync(
         recipients,
         "Test Subject",
         "Test Body"));
        }
    }
}
