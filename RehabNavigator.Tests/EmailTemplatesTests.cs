using Rehab.Application.Common;
using Rehab.Application.PaymentLinks;

namespace RehabNavigator.Tests
{

    public class EmailTemplatesTests
    {
        private const string Xss = "<script>alert('x')</script>";
        private const string EncodedXss = "&lt;script&gt;alert(&#39;x&#39;)&lt;/script&gt;";

        private static PaymentLinkDto CreatePaymentLink() => new()
        {
            PackageRequestId = 42,
            Amount = 1500m,
            PaidAt = new DateTime(2026, 1, 15, 10, 30, 0)
        };

        [Fact]
        public void BuildPaymentConfirmationEmailBody_WhenPackageNameContainsHtml_ShouldEncodeHtml()
        {
            //Arrange
            var maliciousPackageName = "<script>alert('Hacked')</script>";
            //Act
            var result = EmailTemplates.BuildPaymentConfirmationEmailBody(
              "Maryam",
              "Nabavi",
              maliciousPackageName,
              "Test Center");

            //Assert
            Assert.Contains(
             "&lt;script&gt;alert(&#39;Hacked&#39;)&lt;/script&gt;",
             result
     );

        }
        [Fact]
        public void BuildPaymentConfirmationEmailBody_WhenPackageNameIsNormal_ShouldNotEncodeHtml()
        {
            //Arrange
            var normalPackageName = "Basic Package";
            //Act
            var result = EmailTemplates.BuildPaymentConfirmationEmailBody(
              "Maryam",
              "Nabavi",
              normalPackageName,
              "Test Center");
            //Assert
            Assert.Contains(
             "Basic Package",
             result);
        }
        [Fact]
        public void BuildPaymentConfirmationEmailBody_WhenPackageNameIsNull_ShouldNotThrowException()
        {
            //Arrange
            string? nullPackageName = null;
            //Act
            var result = EmailTemplates.BuildPaymentConfirmationEmailBody(
              "Maryam",
              "Nabavi",
              nullPackageName,
              "Test Center");
            //Assert
            Assert.NotNull(result);
            Assert.DoesNotContain("null", result);
        }

        [Fact]
        public void BuildPaymentConfirmationAdminEmailBody_WhenMessageContainsNewLines_ShouldConvertThemToBr()
        {
            // Arrange
            var message = "Hello\r\nWorld";

            // Act
            var result = EmailTemplates.BuildPaymentConfirmationAdminEmailBody(
                "Maryam", "Nabavi", "Basic Package",
                "09123456789", "maryam@example.com",
                "Test Center", message);

            // Assert
            Assert.Contains("Hello<br/>World", result);
        }
        [Fact]
        public void BuildPaymentConfirmationAdminEmailBody_WhenUserInputsContainHtml_ShouldEncodeEachInput()
        {
            // Arrange
            var result = EmailTemplates.BuildPaymentConfirmationAdminEmailBody(
                "<b>Maryam</b>",
                "<b>Nabavi</b>",
                "<b>Basic</b>",
                "<b>09123</b>",
                "<b>maryam@example.com</b>",
                "<b>Center</b>",
                "Normal message");

            // Assert
            Assert.Contains("&lt;b&gt;Maryam&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Nabavi&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Basic&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;09123&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;maryam@example.com&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Center&lt;/b&gt;", result);
        }

        [Fact]
        public void BuildPaymentConfirmationAdminEmailBody_WhenMessageContainsHtml_ShouldEncodeMessage()
        {
            // Act
            var result = EmailTemplates.BuildPaymentConfirmationAdminEmailBody(
                "Maryam", "Nabavi", "Basic Package",
                "09123456789", "maryam@example.com",
                "Test Center", Xss);

            // Assert
            Assert.Contains(EncodedXss, result);
            Assert.DoesNotContain(Xss, result);
        }

        [Fact]
        public void BuildPaymentConfirmationAdminEmailBody_WhenInputsAreNull_ShouldNotThrowException()
        {
            // Act
            var result = EmailTemplates.BuildPaymentConfirmationAdminEmailBody(
                null!, null!, null!, null!, null!, null!, null!);

            // Assert
            Assert.Contains("New Package Request", result);
        }

        [Fact]
        public void BuildPaymentSuccessEmailBody_WhenInputsAreNormal_ShouldContainValues()
        {
            // Arrange
            var paymentLink = CreatePaymentLink();

            // Act
            var result = EmailTemplates.BuildPaymentSuccessEmailBody("Maryam", paymentLink, "Premium");

            // Assert
            Assert.Contains("Dear Maryam", result);
            Assert.Contains("#42", result);
            Assert.Contains("Premium", result);
            Assert.Contains(paymentLink.Amount.ToString("F2"), result);
        }

        [Fact]
        public void BuildPaymentSuccessEmailBody_WhenFirstNameContainsHtml_ShouldEncodeHtml()
        {
            // Act
            var result = EmailTemplates.BuildPaymentSuccessEmailBody(Xss, CreatePaymentLink(), "Premium");

            // Assert
            Assert.Contains(EncodedXss, result);
            Assert.DoesNotContain(Xss, result);
        }

        [Fact]
        public void BuildSubscriptionSuccessEmailBody_WhenInputsAreNormal_ShouldContainValues()
        {
            // Arrange
            var paymentLink = CreatePaymentLink();

            // Act
            var result = EmailTemplates.BuildSubscriptionSuccessEmailBody("Maryam", paymentLink, "Standard");

            // Assert
            Assert.Contains("Dear Maryam", result);
            Assert.Contains("#42", result);
            Assert.Contains("Standard", result);
            Assert.Contains(paymentLink.Amount.ToString("F2"), result);
        }

        [Fact]
        public void BuildSubscriptionSuccessEmailBody_WhenFirstNameContainsHtml_ShouldEncodeHtml()
        {
            // Act
            var result = EmailTemplates.BuildSubscriptionSuccessEmailBody(Xss, CreatePaymentLink(), "Standard");

            // Assert
            Assert.Contains(EncodedXss, result);
            Assert.DoesNotContain(Xss, result);
        }

        [Fact]
        public void BuildPaymentSuccessAdminEmailBody_WhenInputsAreNormal_ShouldContainValues()
        {
            // Act
            var result = EmailTemplates.BuildPaymentSuccessAdminEmailBody(
                CreatePaymentLink(), "Premium", "Maryam", "maryam@example.com", "09123456789");

            // Assert
            Assert.Contains("Maryam", result);
            Assert.Contains("maryam@example.com", result);
            Assert.Contains("09123456789", result);
            Assert.Contains("Premium", result);
            Assert.Contains("/admin/package-requests/42", result);
        }

        [Fact]
        public void BuildPaymentSuccessAdminEmailBody_WhenPayerInputsContainHtml_ShouldEncodeEachInput()
        {
            // Act
            var result = EmailTemplates.BuildPaymentSuccessAdminEmailBody(
                CreatePaymentLink(), "Premium", "<b>Maryam</b>", "<b>maryam@example.com</b>", "<b>09123</b>");

            // Assert
            Assert.Contains("&lt;b&gt;Maryam&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;maryam@example.com&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;09123&lt;/b&gt;", result);
            Assert.DoesNotContain("<b>Maryam</b>", result);
        }

        [Fact]
        public void BuildPaymentSuccessAdminEmailBody_WhenPayerInputsAreNull_ShouldNotThrowException()
        {
            // Act
            var result = EmailTemplates.BuildPaymentSuccessAdminEmailBody(
                CreatePaymentLink(), "Premium", null!, null!, null!);

            // Assert
            Assert.Contains("New Payment Received", result);
        }

        [Fact]
        public void BuildSubscriptionCanceledEmailBody_WhenInputsAreNormal_ShouldContainValues()
        {
            // Arrange
            var canceledAt = new DateTime(2026, 3, 5, 9, 0, 0);

            // Act
            var result = EmailTemplates.BuildSubscriptionCanceledEmailBody("Maryam", "Standard", canceledAt);

            // Assert
            Assert.Contains("Dear Maryam", result);
            Assert.Contains("Standard", result);
            Assert.Contains(canceledAt.ToString("MMMM dd, yyyy HH:mm"), result);
        }

        [Fact]
        public void BuildSubscriptionCanceledEmailBody_WhenFirstNameContainsHtml_ShouldEncodeHtml()
        {
            // Act
            var result = EmailTemplates.BuildSubscriptionCanceledEmailBody(Xss, "Standard", DateTime.UtcNow);

            // Assert
            Assert.Contains(EncodedXss, result);
            Assert.DoesNotContain(Xss, result);
        }

        [Fact]
        public void BuildContactUsEmailBody_WhenInputsAreNormal_ShouldContainValues()
        {
            // Arrange
            var dto = new AdvertiseContactDto("Sunrise Center", "Maryam", "maryam@example.com", "Advertising", "Hello");

            // Act
            var result = EmailTemplates.BuildContactUsEmailBody(dto);

            // Assert
            Assert.Contains("Sunrise Center", result);
            Assert.Contains("Maryam", result);
            Assert.Contains("maryam@example.com", result);
            Assert.Contains("Advertising", result);
            Assert.Contains("Hello", result);
        }

        [Fact]
        public void BuildContactUsEmailBody_WhenInputsContainHtml_ShouldEncodeEachInput()
        {
            // Arrange
            var dto = new AdvertiseContactDto("<b>Facility</b>", "<b>Contact</b>", "<b>Email</b>", "<b>Topic</b>", Xss);

            // Act
            var result = EmailTemplates.BuildContactUsEmailBody(dto);

            // Assert
            Assert.Contains("&lt;b&gt;Facility&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Contact&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Email&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Topic&lt;/b&gt;", result);
            Assert.Contains(EncodedXss, result);
            Assert.DoesNotContain(Xss, result);
        }

        [Fact]
        public void BuildContactUsEmailBody_WhenMessageContainsNewLines_ShouldConvertThemToBr()
        {
            // Arrange
            var dto = new AdvertiseContactDto("Facility", "Maryam", "maryam@example.com", "Topic", "Line1\r\nLine2\nLine3");

            // Act
            var result = EmailTemplates.BuildContactUsEmailBody(dto);

            // Assert
            Assert.Contains("Line1<br/>Line2<br/>Line3", result);
        }

        [Fact]
        public void BuildContactUsEmailBody_WhenOptionalFieldsAreNull_ShouldNotThrowException()
        {
            // Arrange
            var dto = new AdvertiseContactDto("Facility", "Maryam", "maryam@example.com", null, null);

            // Act
            var result = EmailTemplates.BuildContactUsEmailBody(dto);

            // Assert
            Assert.Contains("Advertise With Us", result);
        }

        [Fact]
        public void BuildGeneralContactEmailBody_WhenInputsAreNormal_ShouldContainValues()
        {
            // Arrange
            var dto = new ContactFormDto("Support", "Maryam", "maryam@example.com", "09123456789", "Sunrise Center", "Hello");

            // Act
            var result = EmailTemplates.BuildGeneralContactEmailBody(dto);

            // Assert
            Assert.Contains("Support", result);
            Assert.Contains("Maryam", result);
            Assert.Contains("maryam@example.com", result);
            Assert.Contains("<strong>Phone:</strong> 09123456789", result);
            Assert.Contains("<strong>Facility:</strong> Sunrise Center", result);
            Assert.Contains("Hello", result);
        }

        [Fact]
        public void BuildGeneralContactEmailBody_WhenInputsContainHtml_ShouldEncodeEachInput()
        {
            // Arrange
            var dto = new ContactFormDto("<b>Type</b>", "<b>Name</b>", "<b>Email</b>", "<b>Phone</b>", "<b>Facility</b>", Xss);

            // Act
            var result = EmailTemplates.BuildGeneralContactEmailBody(dto);

            // Assert
            Assert.Contains("&lt;b&gt;Type&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Name&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Email&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Phone&lt;/b&gt;", result);
            Assert.Contains("&lt;b&gt;Facility&lt;/b&gt;", result);
            Assert.Contains(EncodedXss, result);
            Assert.DoesNotContain(Xss, result);
        }

        [Fact]
        public void BuildGeneralContactEmailBody_WhenMessageContainsNewLines_ShouldConvertThemToBr()
        {
            // Arrange
            var dto = new ContactFormDto("Support", "Maryam", "maryam@example.com", null, null, "Line1\r\nLine2");

            // Act
            var result = EmailTemplates.BuildGeneralContactEmailBody(dto);

            // Assert
            Assert.Contains("Line1<br/>Line2", result);
        }

        [Fact]
        public void BuildGeneralContactEmailBody_WhenOptionalFieldsAreEmpty_ShouldOmitTheirRows()
        {
            // Arrange
            var dto = new ContactFormDto("Support", "Maryam", "maryam@example.com", null, "  ", "Hello");

            // Act
            var result = EmailTemplates.BuildGeneralContactEmailBody(dto);

            // Assert
            Assert.DoesNotContain("Phone:", result);
            Assert.DoesNotContain("Facility:", result);
        }

        [Fact]
        public void BuildClaim_WhenInputsAreNormal_ShouldContainValues()
        {
            // Arrange
            var dto = new ClaimForModelDto(
                "Yes", "Sunrise Center", "1 Main St", "https://sunrise.example", "555-0100",
                "info@sunrise.example", "Residential", "Maryam", "maryam@sunrise.example",
                "Owner", "555-0101", "Some details");

            // Act
            var result = EmailTemplates.BuildClaim(dto);

            // Assert
            Assert.Contains("Sunrise Center", result);
            Assert.Contains("1 Main St", result);
            Assert.Contains("Residential", result);
            Assert.Contains("Owner", result);
            Assert.Contains("Some details", result);
            Assert.Contains("mailto:maryam@sunrise.example", result);
        }

        [Fact]
        public void BuildClaim_WhenInputsContainHtml_ShouldEncodeEachInput()
        {
            // Arrange
            var dto = new ClaimForModelDto(
                "<b>Listed</b>", "<b>Name</b>", "<b>Address</b>", "<b>Website</b>", "<b>Phone</b>",
                "<b>FacilityEmail</b>", "<b>Care</b>", "<b>Contact</b>", "<b>WorkEmail</b>",
                "<b>Role</b>", "<b>ContactPhone</b>", Xss);

            // Act
            var result = EmailTemplates.BuildClaim(dto);

            // Assert
            foreach (var field in new[] { "Listed", "Name", "Address", "Website", "Phone",
                                          "FacilityEmail", "Care", "Contact", "WorkEmail",
                                          "Role", "ContactPhone" })
            {
                Assert.Contains($"&lt;b&gt;{field}&lt;/b&gt;", result);
                Assert.DoesNotContain($"<b>{field}</b>", result);
            }
            Assert.Contains(EncodedXss, result);
            Assert.DoesNotContain(Xss, result);
        }

        [Fact]
        public void BuildClaim_WhenWorkEmailContainsQuote_ShouldNotBreakOutOfMailtoAttribute()
        {
            // Arrange
            var dto = new ClaimForModelDto(
                "Yes", "Facility", null, null, null, null, null,
                "Maryam", "a@b.com\" onclick=\"alert(1)", null, null, null);

            // Act
            var result = EmailTemplates.BuildClaim(dto);

            // Assert
            Assert.Contains("mailto:a@b.com&quot; onclick=&quot;alert(1)", result);
            Assert.DoesNotContain("\" onclick=\"", result);
        }

        [Fact]
        public void BuildClaim_WhenAdditionalInformationContainsNewLines_ShouldConvertThemToBr()
        {
            // Arrange
            var dto = new ClaimForModelDto(
                "Yes", "Facility", null, null, null, null, null,
                "Maryam", "maryam@example.com", null, null, "Line1\r\nLine2");

            // Act
            var result = EmailTemplates.BuildClaim(dto);

            // Assert
            Assert.Contains("Line1<br/>Line2", result);
        }

        [Fact]
        public void BuildClaim_WhenOptionalFieldsAreNull_ShouldOmitTheirRows()
        {
            // Arrange
            var dto = new ClaimForModelDto(
                "Yes", "Facility", null, null, null, null, null,
                "Maryam", "maryam@example.com", null, null, null);

            // Act
            var result = EmailTemplates.BuildClaim(dto);

            // Assert
            Assert.DoesNotContain("Facility Address", result);
            Assert.DoesNotContain("Role", result);
            Assert.DoesNotContain("Additional Information", result);
        }

        [Fact]
        public void BuildPaymentEmailBody_WhenFirstNameContainsHtml_ShouldEncodeHtml()
        {
            // Act
            var result = EmailTemplates.BuildPaymentEmailBody(Xss, "Premium", "Monthly", "abc123", "1500");

            // Assert
            Assert.Contains($"Hi {EncodedXss},", result);
            Assert.DoesNotContain(Xss, result);
            Assert.Contains("<strong>Premium</strong>", result);
            Assert.Contains("href='http://rehabnavigator.com/packages/pay/abc123'", result);
        }

        [Fact]
        public void BuildAdvertiseContactConfirmationBody_WhenContactNameContainsHtml_ShouldNotIncludeIt()
        {
            // Act
            var result = EmailTemplates.BuildAdvertiseContactConfirmationBody(Xss);

            // Assert
            Assert.DoesNotContain(Xss, result);
            Assert.DoesNotContain(EncodedXss, result);
            Assert.Contains("Thank you for reaching out!", result);
        }

        [Fact]
        public void BuildContactUsConfirmationBody_WhenFullNameContainsHtml_ShouldNotIncludeIt()
        {
            // Act
            var result = EmailTemplates.BuildContactUsConfirmationBody(Xss);

            // Assert
            Assert.DoesNotContain(Xss, result);
            Assert.DoesNotContain(EncodedXss, result);
            Assert.Contains("Thanks so much for reaching out", result);
        }

    }
}
