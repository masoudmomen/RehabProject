using NuGet.Packaging.Core;
using Rehab.Application.PaymentLinks;
using Rehab.Domain.Packages.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PackageType = Rehab.Domain.Packages.Enums.PackageType;

namespace Rehab.Application.Common
{
    public static class EmailTemplates
    {
        private static string Enc(string? value) =>
            System.Net.WebUtility.HtmlEncode(value ?? string.Empty);

        private static string EncMultiline(string? value) =>
            Enc(value).Replace("\r\n", "\n").Replace("\n", "<br/>");

        public static string BuildPaymentConfirmationEmailBody(string fname, string lName, string packageName, string centerName)
        {

            return $@"
        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>

            <h2 style='color: #4a6fa5;'>Your Package Request Has Been Submitted</h2>

            <p>Hi there,</p>

            <p>Thank you for your interest! Your package request has been successfully submitted.
            Our team will review your request and contact you shortly.</p>

            <div style='background-color: #f5f7fa; border-left: 4px solid #4a6fa5; padding: 15px; margin: 20px 0;'>
                <h3 style='margin-top: 0;'>Request Summary</h3>
                <p><strong>Package:</strong> {Enc(packageName)}</p>

                <p><strong>Submitted At:</strong> {DateTime.UtcNow:MMMM dd, yyyy HH:mm} UTC</p>
            </div>

            <p>If you need assistance in the meantime, feel free to reach out to our support team:</p>

            <p>
                <a href='https://www.rehabnavigator.com/contact-us'
                   style='display: inline-block; background-color: #4a6fa5; color: white;
                          padding: 10px 20px; text-decoration: none; border-radius: 5px;'>
                    Contact Support
                </a>
            </p>

            <p style='color: #888; font-size: 0.9em; margin-top: 30px;'>
                This is an automated confirmation email. Please do not reply to this message.
            </p>

        </div>
    ";
        }
        public static string BuildPaymentConfirmationAdminEmailBody(string fname, string lName, string packageName, string phone, string email, string centerName, string message)
        {
            return $@"
            <h2>New Package Request</h2>
            <p><strong>Name:</strong> {Enc(fname)}  {Enc(lName)} </p>
            <p><strong>Package:</strong> {Enc(packageName)}</p>

            <p><strong>Center name:</strong> {Enc(centerName)}</p>
            <p><strong>Phone:</strong> {Enc(phone)}</p>
            <p><strong>Email:</strong> {Enc(email)}</p>
            <p><strong>Message:</strong> {EncMultiline(message)}</p>
            <p><strong>Date:</strong> {DateTime.UtcNow}</p>
        ";
        }

        public static string BuildPaymentSuccessEmailBody(string fname, PaymentLinkDto paymentLink, string packageName)
        {
            return $@"
        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>

            <div style='background-color: #4a6fa5; padding: 24px 28px; border-radius: 8px 8px 0 0;'>
                <h2 style='margin: 0; color: white; font-size: 20px;'>Payment Successful</h2>
                <p style='margin: 6px 0 0; color: rgba(255,255,255,0.8); font-size: 13px;'>REHAB NAVIGATOR</p>
            </div>

            <div style='border: 1px solid #e0e0e0; border-top: none; border-radius: 0 0 8px 8px; padding: 28px;'>

                <div style='text-align: center; margin-bottom: 24px;'>
                    <div style='display: inline-block; background-color: #e8f5e9; border-radius: 50%; width: 56px; height: 56px; line-height: 56px; font-size: 28px;'>✓</div>
                    <p style='margin: 10px 0 0; font-size: 16px; color: #2e7d32; font-weight: bold;'>Your payment was successful!</p>
                </div>

                <p>Dear {Enc(fname)} ,</p>
                <p style='color: #555; line-height: 1.7;'>
                 <b>  Welcome to RehabNavigator! </b>

                    Thank you for trusting us as your partner. We’re truly glad to have you onboard. Your provider plan is confirmed.
                    <br/>
                    Your Account Success Manager will reach out soon to help you get started and guide you through next steps. For now, there’s nothing you need to do.
                    <br/>
                    We’re excited to have you with us!
                    <br/>
                    Warm regards,
                    The RehabNavigator Team
                </p>

                <div style='background-color: #f5f7fa; border-left: 4px solid #4a6fa5; border-radius: 0 6px 6px 0; padding: 16px 20px; margin: 24px 0;'>
                    <h3 style='margin: 0 0 14px; font-size: 15px; color: #333;'>Payment Receipt</h3>
                    <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                        <tr>
                            <td style='padding: 6px 0; color: #777;'>Order ID</td>
                            <td style='padding: 6px 0; text-align: right; color: #333; font-weight: bold;'>#{paymentLink.PackageRequestId}</td>
                        </tr>
                        <tr style='border-top: 1px solid #e0e0e0;'>
                            <td style='padding: 6px 0; color: #777;'>Package</td>
                            <td style='padding: 6px 0; text-align: right; color: #333;'>{packageName}</td>
                        </tr>
                        <tr style='border-top: 1px solid #e0e0e0;'>
                            <td style='padding: 6px 0; color: #777;'>Payment Date</td>
                            <td style='padding: 6px 0; text-align: right; color: #333;'>{paymentLink.PaidAt:MMMM dd, yyyy HH:mm} UTC</td>
                        </tr>
                        <tr style='border-top: 2px solid #4a6fa5; margin-top: 4px;'>
                            <td style='padding: 10px 0 4px; color: #333; font-weight: bold; font-size: 15px;'>Amount Paid</td>
                            <td style='padding: 10px 0 4px; text-align: right; color: #4a6fa5; font-weight: bold; font-size: 18px;'>${paymentLink.Amount:F2}</td>
                        </tr>
                    </table>
                </div>

                <p style='color: #555; line-height: 1.7;'>
                    If you have any questions about your payment or need further assistance, please don't hesitate to contact us:
                </p>

                <p>
                    <a href='https://www.rehabnavigator.com/contact-us'
                       style='display: inline-block; background-color: #4a6fa5; color: white;
                              padding: 10px 22px; text-decoration: none; border-radius: 5px; font-size: 14px;'>
                        Contact Support
                    </a>
                </p>

                <p style='color: #aaa; font-size: 12px; margin-top: 30px; border-top: 1px solid #eee; padding-top: 16px;'>
                    This is an automated email. Please do not reply to this message.
                </p>
             </div>
        </div>
    ";
        }
        public static string BuildSubscriptionSuccessEmailBody(string fname, PaymentLinkDto paymentLink, string packageName)
        {
            return $@"
        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>

            <div style='background-color: #4a6fa5; padding: 24px 28px; border-radius: 8px 8px 0 0;'>
                <h2 style='margin: 0; color: white; font-size: 20px;'>Payment Successful</h2>
                <p style='margin: 6px 0 0; color: rgba(255,255,255,0.8); font-size: 13px;'>REHAB NAVIGATOR</p>
            </div>

            <div style='border: 1px solid #e0e0e0; border-top: none; border-radius: 0 0 8px 8px; padding: 28px;'>

                <div style='text-align: center; margin-bottom: 24px;'>
                    <div style='display: inline-block; background-color: #e8f5e9; border-radius: 50%; width: 56px; height: 56px; line-height: 56px; font-size: 28px;'>✓</div>
                    <p style='margin: 10px 0 0; font-size: 16px; color: #2e7d32; font-weight: bold;'>Your payment was successful!</p>
                </div>

                <p>Dear {Enc(fname)} ,</p>
                <p style='color: #555; line-height: 1.7;'>
                 <b>  Welcome to RehabNavigator! </b>

                    Thank you for trusting us as your partner. We’re truly glad to have you onboard. Your provider plan is confirmed.
                    <br/>
                    Your Account Success Manager will reach out soon to help you get started and guide you through next steps. For now, there’s nothing you need to do.
                    <br/>
                    We’re excited to have you with us!
                    <br/>
                    Warm regards,
                    The RehabNavigator Team
                </p>

                <div style='background-color: #f5f7fa; border-left: 4px solid #4a6fa5; border-radius: 0 6px 6px 0; padding: 16px 20px; margin: 24px 0;'>
                    <h3 style='margin: 0 0 14px; font-size: 15px; color: #333;'>Payment Receipt</h3>
                    <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                        <tr>
                            <td style='padding: 6px 0; color: #777;'>Order ID</td>
                            <td style='padding: 6px 0; text-align: right; color: #333; font-weight: bold;'>#{paymentLink.PackageRequestId}</td>
                        </tr>
                        <tr style='border-top: 1px solid #e0e0e0;'>
                            <td style='padding: 6px 0; color: #777;'>Package</td>
                            <td style='padding: 6px 0; text-align: right; color: #333;'>{packageName}</td>
                        </tr>
                        <tr style='border-top: 1px solid #e0e0e0;'>
                            <td style='padding: 6px 0; color: #777;'>Payment Date</td>
                            <td style='padding: 6px 0; text-align: right; color: #333;'>{paymentLink.PaidAt:MMMM dd, yyyy HH:mm} UTC</td>
                        </tr>
                        <tr style='border-top: 2px solid #4a6fa5; margin-top: 4px;'>
                            <td style='padding: 10px 0 4px; color: #333; font-weight: bold; font-size: 15px;'>Amount Paid</td>
                            <td style='padding: 10px 0 4px; text-align: right; color: #4a6fa5; font-weight: bold; font-size: 18px;'>${paymentLink.Amount:F2}</td>
                        </tr>
                    </table>
                </div>

                <p style='color: #555; line-height: 1.7;'>
                    If you have any questions about your payment or need further assistance, please don't hesitate to contact us:
                </p>

                <p>
                    <a href='https://www.rehabnavigator.com/contact-us'
                       style='display: inline-block; background-color: #4a6fa5; color: white;
                              padding: 10px 22px; text-decoration: none; border-radius: 5px; font-size: 14px;'>
                        Contact Support
                    </a>
                </p>

                <p style='color: #aaa; font-size: 12px; margin-top: 30px; border-top: 1px solid #eee; padding-top: 16px;'>
                    This is an automated email. Please do not reply to this message.
                </p>
<p> If you ever need to make changes to your subscription or billing, our team is here to help. Simply contact us, and we'll be happy to assist you.</p>
            </div>
        </div>
    ";
        }
        public static string BuildPaymentSuccessAdminEmailBody(PaymentLinkDto paymentLink, string packageName, string payerFullName, string payerEmail, string payerPhone)
        {
            return $@"
<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>

    <div style='background-color: #4a6fa5; padding: 24px 28px; border-radius: 8px 8px 0 0;'>
        <h2 style='margin: 0; color: white; font-size: 20px;'>New Payment Received</h2>
        <p style='margin: 6px 0 0; color: rgba(255,255,255,0.8); font-size: 13px;'>REHAB NAVIGATOR — ADMIN NOTIFICATION</p>
    </div>

    <div style='border: 1px solid #e0e0e0; border-top: none; border-radius: 0 0 8px 8px; padding: 28px;'>

        <div style='text-align: center; margin-bottom: 24px;'>
            <div style='display: inline-block; background-color: #e8f5e9; border-radius: 50%; width: 56px; height: 56px; line-height: 56px; font-size: 28px;'>✓</div>
            <p style='margin: 10px 0 0; font-size: 16px; color: #2e7d32; font-weight: bold;'>A new payment has been completed.</p>
        </div>

        <p style='color: #555; line-height: 1.7;'>
            A provider has successfully completed a payment on RehabNavigator. Details are below.
        </p>

        <div style='background-color: #f5f7fa; border-left: 4px solid #4a6fa5; border-radius: 0 6px 6px 0; padding: 16px 20px; margin: 24px 0;'>
            <h3 style='margin: 0 0 14px; font-size: 15px; color: #333;'>Payer Information</h3>
            <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                <tr>
                    <td style='padding: 6px 0; color: #777;'>Name</td>
                    <td style='padding: 6px 0; text-align: right; color: #333; font-weight: bold;'>{Enc(payerFullName)}</td>
                </tr>
                <tr style='border-top: 1px solid #e0e0e0;'>
                    <td style='padding: 6px 0; color: #777;'>Email</td>
                    <td style='padding: 6px 0; text-align: right; color: #333;'>{Enc(payerEmail)}</td>
                </tr>
                <tr style='border-top: 1px solid #e0e0e0;'>
                    <td style='padding: 6px 0; color: #777;'>Phone</td>
                    <td style='padding: 6px 0; text-align: right; color: #333;'>{Enc(payerPhone)}</td>
                </tr>
            </table>
        </div>

        <div style='background-color: #f5f7fa; border-left: 4px solid #4a6fa5; border-radius: 0 6px 6px 0; padding: 16px 20px; margin: 24px 0;'>
            <h3 style='margin: 0 0 14px; font-size: 15px; color: #333;'>Payment Receipt</h3>
            <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                <tr>
                    <td style='padding: 6px 0; color: #777;'>Order ID</td>
                    <td style='padding: 6px 0; text-align: right; color: #333; font-weight: bold;'>#{paymentLink.PackageRequestId}</td>
                </tr>
                <tr style='border-top: 1px solid #e0e0e0;'>
                    <td style='padding: 6px 0; color: #777;'>Package</td>
                    <td style='padding: 6px 0; text-align: right; color: #333;'>{packageName}</td>
                </tr>
                <tr style='border-top: 1px solid #e0e0e0;'>
                    <td style='padding: 6px 0; color: #777;'>Payment Date</td>
                    <td style='padding: 6px 0; text-align: right; color: #333;'>{paymentLink.PaidAt:MMMM dd, yyyy HH:mm} UTC</td>
                </tr>
                <tr style='border-top: 2px solid #4a6fa5; margin-top: 4px;'>
                    <td style='padding: 10px 0 4px; color: #333; font-weight: bold; font-size: 15px;'>Amount Paid</td>
                    <td style='padding: 10px 0 4px; text-align: right; color: #4a6fa5; font-weight: bold; font-size: 18px;'>${paymentLink.Amount:F2}</td>
                </tr>
            </table>
        </div>

        <p>
            <a href='https://www.rehabnavigator.com/admin/package-requests/{paymentLink.PackageRequestId}'
               style='display: inline-block; background-color: #4a6fa5; color: white;
                      padding: 10px 22px; text-decoration: none; border-radius: 5px; font-size: 14px;'>
                View Request in Admin Panel
            </a>
        </p>

        <p style='color: #aaa; font-size: 12px; margin-top: 30px; border-top: 1px solid #eee; padding-top: 16px;'>
            This is an automated internal notification. Please do not reply to this message.
        </p>

    </div>
</div>
";
        }
        public static string BuildContactUsEmailBody(AdvertiseContactDto model)
        {

            return $@"
            <h2>Contact Us | Advertise With Us</h2>
            <p><strong>Facility:</strong> {Enc(model.FacilityName)}</p>
            <p><strong>Contact:</strong> {Enc(model.ContactName)}</p>
            <p><strong>Email:</strong> {Enc(model.Email)}</p>
            <p><strong>Topic:</strong> {Enc(model.HelpTopic)}</p>
            <p><strong>Message:</strong> {EncMultiline(model.Message)}</p>
            ";
        }
        public static string BuildAdvertiseContactConfirmationBody(string contactName)
        {
            return $@"
            <div style=""font-family:sans-serif; max-width:600px; margin:auto;"">
                <h2 style=""color:#2c3e50;"">Thank you for reaching out!</h2>
                <p>We've received your request and will get back to you shortly.</p>
                <p>If you have any urgent questions, feel free to reply to this email.</p>
                <br/>
                <p style=""color:#888; font-size:13px;"">— The RehabNavigator Team</p>
            </div>
        ";

        }
        public static string BuildContactUsConfirmationBody(string? fullName)
        {
            return $@"
            <div style=""font-family:sans-serif; max-width:600px; margin:auto;"">
                <p>Hi there,</p>
                <p>Thanks so much for reaching out to RehabNavigator! We’re happy to hear from you and appreciate you taking the time to connect with us.</p>
                <p>We’ve received your message, and a member of our team will be in touch soon. We look forward to learning more about how we can help!</p>
                <p>Warmly,</p>
                <p>The RehabNavigator Team</p>
            </div>
        ";
        }
        public static string BuildClaim(ClaimForModelDto dto)
        {
            string Row(string label, string? value) =>
                string.IsNullOrWhiteSpace(value) ? "" : $@"
                    <tr>
                        <td style=""padding:6px 12px; color:#666; font-size:13px; white-space:nowrap;"">{label}</td>
                        <td style=""padding:6px 12px; font-size:13px;"">{Enc(value)}</td>
                    </tr>";

            return $@"
                <div style=""font-family:sans-serif; max-width:600px; margin:auto;"">
                    <h2 style=""color:#2c3e50;"">New Claim Request</h2>
                    <p>A new facility claim request has been submitted. Review the details below.</p>

                    <table style=""width:100%; border-collapse:collapse; margin:20px 0; background:#f9f9f9; border-radius:8px; overflow:hidden;"">
                        <thead>
                            <tr style=""background:#2c3e50;"">
                                <th colspan=""2"" style=""padding:10px 12px; color:#fff; font-size:14px; text-align:left;"">Facility Information</th>
                            </tr>
                        </thead>
                        <tbody>
                            {Row("Listed on RehabNavigator?", dto.IsFacilityListed)}
                            {Row("Facility Name", dto.FacilityName)}
                            {Row("Facility Address", dto.FacilityAddress)}
                            {Row("Facility Website", dto.FacilityWebsite)}
                            {Row("Facility Phone Number", dto.FacilityPhone)}
                            {Row("Facility Email Address", dto.FacilityEmail)}
                            {Row("Primary Level of Care", dto.PrimaryLevelOfCare)}
                        </tbody>
                        <thead>
                            <tr style=""background:#2c3e50;"">
                                <th colspan=""2"" style=""padding:10px 12px; color:#fff; font-size:14px; text-align:left;"">Submitted By</th>
                            </tr>
                        </thead>
                        <tbody>
                            {Row("Name", dto.ContactName)}
                            {Row("Work Email", dto.WorkEmail)}
                            {Row("Phone", dto.ContactPhone)}
                            {Row("Role", dto.RoleOrConnection)}
                        </tbody>
                    </table>

                    {(!string.IsNullOrWhiteSpace(dto.AdditionalInformation) ? $@"
                    <div style=""background:#f0f4f8; border-left:4px solid #2c3e50; padding:12px 16px; margin:20px 0; border-radius:0 6px 6px 0;"">
                        <p style=""margin:0 0 6px; font-size:13px; color:#666;"">Additional Information</p>
                        <p style=""margin:0; font-size:13px;"">{EncMultiline(dto.AdditionalInformation)}</p>
                    </div>" : "")}

                    <p style=""font-size:13px; color:#666;"">
                        To respond to this request, reply directly to 
                        <a href=""mailto:{Enc(dto.WorkEmail)}"">{Enc(dto.WorkEmail)}</a>.
                    </p>
                </div>";
        }
        public static string BuildSubscriptionCanceledEmailBody(string fname, string packageName, DateTime canceledAt)
        {
            return $@"
<div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>

    <div style='background-color: #4a6fa5; padding: 24px 28px; border-radius: 8px 8px 0 0;'>
        <h2 style='margin: 0; color: white; font-size: 20px;'>Subscription Canceled</h2>
        <p style='margin: 6px 0 0; color: rgba(255,255,255,0.8); font-size: 13px;'>REHAB NAVIGATOR</p>
    </div>

    <div style='border: 1px solid #e0e0e0; border-top: none; border-radius: 0 0 8px 8px; padding: 28px;'>

        <div style='text-align: center; margin-bottom: 24px;'>
            <div style='display: inline-block; background-color: #fdecea; border-radius: 50%; width: 56px; height: 56px; line-height: 56px; font-size: 28px;'>✕</div>
            <p style='margin: 10px 0 0; font-size: 16px; color: #c62828; font-weight: bold;'>Your subscription has been canceled</p>
        </div>

        <p>Dear {Enc(fname)},</p>
        <p style='color: #555; line-height: 1.7;'>
            We're writing to confirm that your subscription for the <b>{packageName}</b> package has been successfully canceled.
            <br/>
            You will not be charged again going forward. If this was a mistake or you'd like to resubscribe at any time, please reach out to our support team.
            <br/>
            We're sorry to see you go, and we hope to have the opportunity to work with you again in the future.
            <br/>
            Warm regards,
            The RehabNavigator Team
        </p>

        <div style='background-color: #f5f7fa; border-left: 4px solid #4a6fa5; border-radius: 0 6px 6px 0; padding: 16px 20px; margin: 24px 0;'>
            <h3 style='margin: 0 0 14px; font-size: 15px; color: #333;'>Cancellation Details</h3>
            <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                <tr>
                    <td style='padding: 6px 0; color: #777;'>Package</td>
                    <td style='padding: 6px 0; text-align: right; color: #333;'>{packageName}</td>
                </tr>
                <tr style='border-top: 1px solid #e0e0e0;'>
                    <td style='padding: 6px 0; color: #777;'>Canceled On</td>
                    <td style='padding: 6px 0; text-align: right; color: #333;'>{canceledAt:MMMM dd, yyyy HH:mm} UTC</td>
                </tr>
            </table>
        </div>

        <p style='color: #555; line-height: 1.7;'>
            If you have any questions about this cancellation or need further assistance, please don't hesitate to contact us:
        </p>

        <p>
            <a href='https://www.rehabnavigator.com/contact-us'
               style='display: inline-block; background-color: #4a6fa5; color: white;
                      padding: 10px 22px; text-decoration: none; border-radius: 5px; font-size: 14px;'>
                Contact Support
            </a>
        </p>

        <p style='color: #aaa; font-size: 12px; margin-top: 30px; border-top: 1px solid #eee; padding-top: 16px;'>
            This is an automated email. Please do not reply to this message.
        </p>

    </div>
</div>
";
        }
        public static string BuildGeneralContactEmailBody(ContactFormDto model)
        {
            var phoneRow = string.IsNullOrWhiteSpace(model.Phone)
                ? string.Empty
                : $"<p><strong>Phone:</strong> {Enc(model.Phone)}</p>";

            var facilityRow = string.IsNullOrWhiteSpace(model.FacilityName)
                ? string.Empty
                : $"<p><strong>Facility:</strong> {Enc(model.FacilityName)}</p>";

            return $@"
    <h2>Contact Us | General Inquiry</h2>
    <p><strong>Inquiry Type:</strong> {Enc(model.InquiryType)}</p>
    <p><strong>Name:</strong> {Enc(model.Name)}</p>
    <p><strong>Email:</strong> {Enc(model.Email)}</p>
    {phoneRow}
    {facilityRow}
    <p><strong>Message:</strong> {EncMultiline(model.Message)}</p>
    ";
        }

        public static string BuildPaymentEmailBody(string firstName, string packageName, string billingType ,string paymentToken, string packagePrice)
        {
            string paymentUrl = "http://rehabnavigator.com/packages/pay/" + paymentToken;

            return $@"
       <!DOCTYPE html>
       <html>
       <body style='font-family: Arial, sans-serif; color: #333; max-width: 600px; margin: auto; padding: 20px;'>
           <h2 style='color: #2c7be5;'>RehabNavigator</h2>
           <p>Hi {Enc(firstName)},</p>
           <p>Thank you for your interest in <strong>{packageName}</strong>.</p>
           <p>Your personalized payment link has been created and is ready for you to complete your purchase.
           Simply click the button below to proceed:</p>
           <div style='text-align: center; margin: 30px 0;'>
               <a href='{paymentUrl}'
                  style='background-color: #2c7be5; color: white; padding: 14px 28px;
                         text-decoration: none; border-radius: 6px; font-size: 16px;'>
                   Complete Your Purchase
               </a>
           </div>

           <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;' />
           <p><strong>Package Name:</strong><br/>
           •   {packageName}<br/>
           </p>
           <p><strong>Billing Type:</strong><br/>
           •   {billingType}<br/>
           </p>
           <p><strong>Price:</strong><br/>
           •   {packagePrice}<br/>
           </p>
           <p>If you have any questions or run into any issues, don't hesitate to reach out to our support team.</p>
           <p>Warm regards,<br/>
           <strong>RehabNavigator Support Team</strong></p>
       </body>
       </html>";
        }



    }


}
