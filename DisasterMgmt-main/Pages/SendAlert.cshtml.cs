using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Mail;
using System.Net;
using MongoDB.Driver;
using DisasterMgmtSystem.Models;


public class SendAlertModel : PageModel
{
    [BindProperty]
    public string Recipient { get; set; }

    [BindProperty]
    public string MessageText { get; set; }

    public string SentMessage { get; set; }

    public void OnGet()
    {
        SentMessage = string.Empty;
    }

    public IActionResult OnPost()
    {
        if (string.IsNullOrWhiteSpace(Recipient) || string.IsNullOrWhiteSpace(MessageText))
        {
            ModelState.AddModelError("", "All fields are required.");
            return Page();
        }

        try
        {
            var fromAddress = new MailAddress("pratheekshankulal@gmail.com", "DisasterMgmtSystem");
            var toAddress = new MailAddress(Recipient);
            const string subject = "Disaster Alert";
            string body = MessageText;

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("pratheekshankulal@gmail.com", "ixsl zfto bzks mmbc") // use app password
            };

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }

            SentMessage = $"✅ Real email alert sent to {Recipient}: {MessageText}";
        }
        catch (Exception ex)
        {
            SentMessage = $"❌ Failed to send email. Error: {ex.Message}";
        }

        ModelState.Clear();
        return Page();
    }
}
