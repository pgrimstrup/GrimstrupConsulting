using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace GrimstrupConsulting.Services;

public record ContactMessage(string Name, string Email, string? Company, string Message);

public interface IContactEmailSender
{
    /// <summary>Returns true when the enquiry was delivered (or, in Development, logged).</summary>
    Task<bool> SendAsync(ContactMessage message, CancellationToken cancellationToken = default);
}

public class ContactEmailSender(
    IOptions<ContactOptions> options,
    IOptions<SiteOptions> site,
    IHostEnvironment environment,
    ILogger<ContactEmailSender> logger) : IContactEmailSender
{
    public async Task<bool> SendAsync(ContactMessage message, CancellationToken cancellationToken = default)
    {
        var settings = options.Value;

        if (!settings.IsConfigured)
        {
            if (environment.IsDevelopment())
            {
                logger.LogInformation(
                    "Contact form (SMTP not configured, logging only): {Name} <{Email}> ({Company}): {Message}",
                    message.Name, message.Email, message.Company, message.Message);
                return true;
            }

            logger.LogError("Contact form submitted but SMTP is not configured; the enquiry was not delivered.");
            return false;
        }

        try
        {
            using var mail = new MailMessage
            {
                From = new MailAddress(settings.FromAddress, site.Value.Name),
                Subject = $"Website enquiry from {message.Name}",
                Body =
                    $"Name: {message.Name}\n" +
                    $"Email: {message.Email}\n" +
                    $"Company: {message.Company}\n\n" +
                    message.Message
            };
            mail.To.Add(settings.ToAddress);
            mail.ReplyToList.Add(new MailAddress(message.Email, message.Name));

            using var client = new SmtpClient(settings.SmtpHost, settings.SmtpPort)
            {
                EnableSsl = settings.EnableSsl
            };
            if (!string.IsNullOrWhiteSpace(settings.SmtpUser))
            {
                client.Credentials = new NetworkCredential(settings.SmtpUser, settings.SmtpPassword);
            }

            await client.SendMailAsync(mail, cancellationToken);
            return true;
        }
        catch (Exception ex) when (ex is SmtpException or FormatException or InvalidOperationException)
        {
            logger.LogError(ex, "Failed to send contact form email.");
            return false;
        }
    }
}
