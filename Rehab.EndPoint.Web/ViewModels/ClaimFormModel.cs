using System.ComponentModel.DataAnnotations;
using Rehab.EndPoint.Web.Helpers;

namespace Rehab.EndPoint.Web.ViewModels
{
    public class ClaimFormModel
    {
        [Required(ErrorMessage = "The field 'IsFacilityListed' is required.")]
        public string? IsFacilityListed { get; set; }

        [Required(ErrorMessage = "Facility name is required.")]
        [MaxLength(200)]
        public string? FacilityName { get; set; }

        [MaxLength(500)]
        public string? FacilityAddress { get; set; }

        // Normalized on set (server-side, when Blazor binds the input), so validation below always sees
        // the final value: "example.com" becomes "https://example.com", and MaxLength counts the prefix.
        private string? _facilityWebsite;

        [Required(ErrorMessage = "Facility website is required.")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        [MaxLength(300)]
        public string? FacilityWebsite
        {
            get => _facilityWebsite;
            set => _facilityWebsite = UrlNormalizer.NormalizeWebsiteUrl(value);
        }

        [Required(ErrorMessage = "Facility phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [MaxLength(50)]
        public string? FacilityPhone { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [MaxLength(200)]
        public string? FacilityEmail { get; set; }

        public string? PrimaryLevelOfCare { get; set; }

        [Required(ErrorMessage = "Your name is required.")]
        [MaxLength(200)]
        public string? ContactName { get; set; }

        [Required(ErrorMessage = "Work email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [MaxLength(200)]
        public string? WorkEmail { get; set; }

        public string? RoleOrConnection { get; set; }

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [MaxLength(50)]
        public string? ContactPhone { get; set; }

        // Single source for the limit: also drives the textarea's maxlength and its remaining-characters counter.
        public const int AdditionalInformationMaxLength = 1000;

        [MaxLength(AdditionalInformationMaxLength)]
        public string? AdditionalInformation { get; set; }
    }
}
