using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace StockMarket.Services
{
    public class ResendEmailService
    {
        private readonly string _apiKey;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public ResendEmailService()
        {
            _apiKey = ConfigurationManager.AppSettings["ResendApiKey"];
            _fromEmail = ConfigurationManager.AppSettings["ResendFromEmail"];
            _fromName = ConfigurationManager.AppSettings["ResendFromName"];
        }

        public async Task SendEmailConfirmationAsync(string toEmail, string confirmLink)
        {
            var subject = "Konfirmo email-in tënd";
            var html = $@"
                <div style='font-family:Arial,sans-serif;max-width:600px;margin:0 auto;line-height:1.6;color:#222;'>
                    <h2>Mirë se erdhe në MarketPulse</h2>
                    <p>Faleminderit që krijove llogari.</p>
                    <p>Kliko butonin më poshtë për të verifikuar email-in tënd:</p>
                    <p style='margin:24px 0;'>
                        <a href='{confirmLink}' style='background:#111;color:#fff;padding:12px 20px;text-decoration:none;border-radius:6px;display:inline-block;'>
                            Verifiko Email-in
                        </a>
                    </p>
                    <p>Nëse butoni nuk punon, kopjo këtë link në shfletues:</p>
                    <p><a href='{confirmLink}'>{confirmLink}</a></p>
                </div>";

            await SendEmailAsync(toEmail, subject, html);
        }

        public async Task SendPasswordResetAsync(string toEmail, string resetLink)
        {
            var subject = "Reset password";
            var html = $@"
                <div style='font-family:Arial,sans-serif;max-width:600px;margin:0 auto;line-height:1.6;color:#222;'>
                    <h2>Reset password</h2>
                    <p>Kemi marrë një kërkesë për ndryshimin e fjalëkalimit.</p>
                    <p>Kliko butonin më poshtë për të vendosur një password të ri:</p>
                    <p style='margin:24px 0;'>
                        <a href='{resetLink}' style='background:#111;color:#fff;padding:12px 20px;text-decoration:none;border-radius:6px;display:inline-block;'>
                            Reset Password
                        </a>
                    </p>
                    <p>Nëse nuk e ke kërkuar ti këtë veprim, mund ta injorosh këtë email.</p>
                    <p>Nëse butoni nuk punon, përdor këtë link:</p>
                    <p><a href='{resetLink}'>{resetLink}</a></p>
                </div>";

            await SendEmailAsync(toEmail, subject, html);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string html)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _apiKey);

                var payload = new
                {
                    from = $"{_fromName} <{_fromEmail}>",
                    to = new[] { toEmail },
                    subject = subject,
                    html = html
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://api.resend.com/emails", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception("Resend email failed: " + error);
                }
            }
        }
    }
}