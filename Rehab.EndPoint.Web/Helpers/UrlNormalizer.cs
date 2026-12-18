namespace Rehab.EndPoint.Web.Helpers
{
    public static class UrlNormalizer
    {
        /// <summary>
        /// Lets users type a bare domain ("example.com", "www.example.com"): trims it and prepends "https://".
        /// Values that already start with http:// or https:// are only trimmed. Empty/whitespace input is returned
        /// unchanged so [Required] still reports it. "https://" is added only when the result is a real http(s)
        /// URL with a domain host; otherwise the trimmed input is returned as typed, so [Url] rejects it
        /// ([Url] checks only the scheme prefix, so prepending to any text would make junk pass).
        /// </summary>
        public static string? NormalizeWebsiteUrl(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;

            var trimmed = value.Trim();
            if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return trimmed;

            var candidate = "https://" + trimmed;
            return IsWebsiteUrl(candidate) ? candidate : trimmed;
        }

        private static bool IsWebsiteUrl(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return false;
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) return false;
            if (uri.HostNameType != UriHostNameType.Dns) return false;

            // A website needs a domain with at least two non-empty labels ("example.com"), not "localhost" or "example.".
            var labels = uri.Host.Split('.');
            return labels.Length >= 2 && labels.All(l => l.Length > 0);
        }
    }
}
