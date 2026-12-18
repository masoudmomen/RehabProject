namespace Rehab.Infrastructure.Settings
{
    public class TurnstileSettings
    {
        public const string SectionName = "Turnstile";

        /// <summary>Public key rendered into the widget.</summary>
        public string SiteKey { get; set; } = string.Empty;

        /// <summary>Server-only key sent to Siteverify. Never commit it or send it to the browser.</summary>
        public string SecretKey { get; set; } = string.Empty;

        /// <summary>Optional. When set, the hostname Cloudflare reports must match it.</summary>
        public string ExpectedHostname { get; set; } = string.Empty;
    }
}
