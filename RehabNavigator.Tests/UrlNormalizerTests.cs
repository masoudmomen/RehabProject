using System.ComponentModel.DataAnnotations;
using Rehab.EndPoint.Web.Helpers;
using Rehab.EndPoint.Web.ViewModels;

namespace RehabNavigator.Tests
{
    public class UrlNormalizerTests
    {
        [Theory]
        [InlineData("rehabnavigator.com", "https://rehabnavigator.com")]
        [InlineData("www.example.com", "https://www.example.com")]
        [InlineData("  example.com  ", "https://example.com")]
        [InlineData("example.com/contact?x=1", "https://example.com/contact?x=1")]
        [InlineData("http://example.com", "http://example.com")]
        [InlineData("https://example.com", "https://example.com")]
        [InlineData("HTTPS://Example.com", "HTTPS://Example.com")]
        [InlineData("  http://example.com ", "http://example.com")]
        public void Normalizes_valid_input(string input, string expected) =>
            Assert.Equal(expected, UrlNormalizer.NormalizeWebsiteUrl(input));

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Leaves_empty_input_unchanged(string? input) =>
            Assert.Equal(input, UrlNormalizer.NormalizeWebsiteUrl(input));

        [Theory]
        [InlineData("not a url")]
        [InlineData("localhost")]
        [InlineData("example")]
        [InlineData("example.")]
        [InlineData("exa mple.com")]
        public void Does_not_prefix_invalid_input(string input) =>
            Assert.Equal(input, UrlNormalizer.NormalizeWebsiteUrl(input));
    }

    public class ClaimFormModelWebsiteTests
    {
        private static List<ValidationResult> ValidateWebsite(string? website)
        {
            var model = new ClaimFormModel { FacilityWebsite = website };
            var results = new List<ValidationResult>();
            Validator.TryValidateProperty(model.FacilityWebsite,
                new ValidationContext(model) { MemberName = nameof(ClaimFormModel.FacilityWebsite) }, results);
            return results;
        }

        [Theory]
        [InlineData("rehabnavigator.com")]
        [InlineData("www.example.com")]
        [InlineData("http://example.com")]
        [InlineData("https://example.com")]
        public void Accepts_valid_websites(string input) => Assert.Empty(ValidateWebsite(input));

        [Fact]
        public void Setter_stores_normalized_value() =>
            Assert.Equal("https://rehabnavigator.com", new ClaimFormModel { FacilityWebsite = " rehabnavigator.com " }.FacilityWebsite);

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Empty_still_fails_Required(string? input) =>
            Assert.Contains(ValidateWebsite(input), r => r.ErrorMessage == "Facility website is required.");

        [Theory]
        [InlineData("not a url")]
        [InlineData("localhost")]
        [InlineData("exa mple.com")]
        public void Invalid_still_fails_Url(string input) =>
            Assert.Contains(ValidateWebsite(input), r => r.ErrorMessage == "Please enter a valid URL.");

        [Fact]
        public void MaxLength_applies_to_normalized_value()
        {
            // 300 characters as typed, 308 after "https://" is prepended: must be rejected.
            var tooLong = "example.com/" + new string('a', 288);
            Assert.Equal(300, tooLong.Length);
            Assert.Equal("https://" + tooLong, new ClaimFormModel { FacilityWebsite = tooLong }.FacilityWebsite);
            Assert.NotEmpty(ValidateWebsite(tooLong));

            // 292 + "https://" = exactly 300: allowed.
            var fits = "example.com/" + new string('a', 280);
            Assert.Empty(ValidateWebsite(fits));
        }
    }
}
