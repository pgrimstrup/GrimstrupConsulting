using System.ComponentModel.DataAnnotations;
using GrimstrupConsulting.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GrimstrupConsulting.Pages;

public class ContactModel(
    IContactEmailSender emailSender,
    ContactRateLimiter rateLimiter,
    ILogger<ContactModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool Sent { get; private set; }
    public bool SendFailed { get; private set; }

    /// <summary>Time this visitor must wait before submitting again; zero if not rate limited.</summary>
    public TimeSpan RateLimitRemaining { get; private set; }
    public bool IsRateLimited => RateLimitRemaining > TimeSpan.Zero;
    public string RateLimitText => ContactRateLimiter.Describe(RateLimitRemaining);

    /// <summary>True when the site-wide daily cap on enquiries has been reached.</summary>
    public bool DailyCapReached { get; private set; }
    public bool SubmitDisabled => IsRateLimited || DailyCapReached;

    public void OnGet(bool sent = false)
    {
        Sent = sent;
        DailyCapReached = rateLimiter.IsDailyCapReached();
        RateLimitRemaining = rateLimiter.GetRemaining(HttpContext.Connection.RemoteIpAddress);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        // Honeypot: real visitors never see or fill this field. Pretend success to bots.
        if (!string.IsNullOrEmpty(Input.Website))
        {
            return RedirectToPage(new { sent = true });
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var address = HttpContext.Connection.RemoteIpAddress;
        if (!rateLimiter.TryBegin(address, out var remaining, out var dailyCapReached))
        {
            // Daily cap reached, or too soon after this visitor's last submission:
            // keep what they typed, send nothing.
            if (dailyCapReached)
            {
                logger.LogWarning("Contact form daily limit reached; an enquiry was not sent.");
            }
            DailyCapReached = dailyCapReached;
            RateLimitRemaining = remaining;
            return Page();
        }

        var delivered = await emailSender.SendAsync(
            new ContactMessage(Input.Name.Trim(), Input.Email.Trim(), Input.Company?.Trim(), Input.Message.Trim()),
            cancellationToken);

        if (!delivered)
        {
            // Nothing was sent, so this attempt should not count against the visitor.
            rateLimiter.Cancel(address);
            SendFailed = true;
            return Page();
        }

        // Redirect so a browser refresh does not resubmit the form.
        return RedirectToPage(new { sent = true });
    }

    public class InputModel
    {
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100)]
        [Display(Name = "Name")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(200)]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [StringLength(150)]
        [Display(Name = "Company (optional)")]
        public string? Company { get; set; }

        [Required(ErrorMessage = "Please tell me a little about your project.")]
        [StringLength(5000, MinimumLength = 10, ErrorMessage = "Please enter between 10 and 5000 characters.")]
        [Display(Name = "How can I help?")]
        public string Message { get; set; } = "";

        // Honeypot field, hidden from people with CSS.
        public string? Website { get; set; }
    }
}
