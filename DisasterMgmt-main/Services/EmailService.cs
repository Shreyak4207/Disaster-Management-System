using Microsoft.Extensions.Configuration;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace DisasterMgmtSystem.Services
{
    public class EmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var host = _config["EmailSettings:Host"];
                var port = int.Parse(_config["EmailSettings:Port"]);
                var enableSSL = bool.Parse(_config["EmailSettings:EnableSSL"]);
                var fromEmail = _config["EmailSettings:SenderEmail"];
                var password = _config["EmailSettings:SenderPassword"];

                var smtpClient = new SmtpClient(host)
                {
                    Port = port,
                    EnableSsl = enableSSL,
                    UseDefaultCredentials = false, // ✅ This line is important
                    Credentials = new NetworkCredential(fromEmail, password)
                };

                var mailMessage = new MailMessage(fromEmail, toEmail, subject, body);
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to send email: " + ex.Message);
            }
        }
    }
}
