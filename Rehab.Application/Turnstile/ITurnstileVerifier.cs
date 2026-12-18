namespace Rehab.Application.Turnstile
{
    /// <summary>
    /// Server-side verification of a Cloudflare Turnstile token. Fails closed:
    /// any missing configuration, invalid token, or verification error returns false.
    /// </summary>
    public interface ITurnstileVerifier
    {
        /// <param name="token">The token posted by the widget (cf-turnstile-response).</param>
        /// <param name="expectedAction">When set, Cloudflare's returned action must match it exactly.</param>
        Task<bool> VerifyAsync(string? token, string? expectedAction = null, CancellationToken cancellationToken = default);
    }
}
