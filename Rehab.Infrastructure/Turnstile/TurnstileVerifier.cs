using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Rehab.Application.Turnstile;
using Rehab.Infrastructure.Settings;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Rehab.Infrastructure.Turnstile
{
    public class TurnstileVerifier : ITurnstileVerifier
    {
        public const int MaxTokenLength = 2048;
        public static readonly TimeSpan HttpTimeout = TimeSpan.FromSeconds(10);
        public static readonly Uri SiteverifyUri = new("https://challenges.cloudflare.com/turnstile/v0/siteverify");

        private readonly HttpClient _http;
        private readonly TurnstileSettings _settings;
        private readonly ILogger<TurnstileVerifier> _logger;

        public TurnstileVerifier(HttpClient http, IOptions<TurnstileSettings> settings, ILogger<TurnstileVerifier> logger)
        {
            _http = http;
            _settings = settings.Value;
            _logger = logger;
        }

        // The token and the secret are never logged.
        public async Task<bool> VerifyAsync(string? token, string? expectedAction = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("Turnstile verification rejected: token is missing.");
                return false;
            }

            if (token.Length > MaxTokenLength)
            {
                _logger.LogWarning("Turnstile verification rejected: token length {Length} exceeds {MaxLength}.", token.Length, MaxTokenLength);
                return false;
            }

            if (string.IsNullOrWhiteSpace(_settings.SecretKey))
            {
                _logger.LogError("Turnstile verification rejected: Turnstile:SecretKey is not configured.");
                return false;
            }

            try
            {
                using var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["secret"] = _settings.SecretKey,
                    ["response"] = token
                });

                using var response = await _http.PostAsync(SiteverifyUri, content, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Turnstile verification failed: Siteverify returned HTTP {StatusCode}.", (int)response.StatusCode);
                    return false;
                }

                var result = await response.Content.ReadFromJsonAsync<SiteverifyResponse>(cancellationToken);
                if (result is null)
                {
                    _logger.LogError("Turnstile verification failed: Siteverify returned an empty response.");
                    return false;
                }

                if (!result.Success)
                {
                    _logger.LogWarning("Turnstile verification rejected by Cloudflare. Error codes: {ErrorCodes}.",
                        string.Join(",", result.ErrorCodes ?? []));
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(_settings.ExpectedHostname) &&
                    !string.Equals(result.Hostname, _settings.ExpectedHostname, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning("Turnstile verification rejected: hostname {Hostname} does not match expected {ExpectedHostname}.",
                        result.Hostname, _settings.ExpectedHostname);
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(expectedAction) &&
                    !string.Equals(result.Action, expectedAction, StringComparison.Ordinal))
                {
                    _logger.LogWarning("Turnstile verification rejected: action {Action} does not match expected {ExpectedAction}.",
                        result.Action, expectedAction);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                // Timeouts (TaskCanceledException), network errors and malformed JSON all fail closed.
                _logger.LogError(ex, "Turnstile verification failed: {ErrorType} while calling Siteverify.", ex.GetType().Name);
                return false;
            }
        }

        private sealed class SiteverifyResponse
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }

            [JsonPropertyName("error-codes")]
            public string[]? ErrorCodes { get; set; }

            [JsonPropertyName("hostname")]
            public string? Hostname { get; set; }

            [JsonPropertyName("action")]
            public string? Action { get; set; }
        }
    }
}
