using System.ComponentModel.DataAnnotations;
using GrimstrupConsulting.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GrimstrupConsulting.Pages;

public class ContactModel(IContactEmailSender emailSender) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool Sent { get; private set; }
    public bool SendFailed { get; private set; }

    public void OnGet(bool sent = false) => Sent = sent;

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

        var delivered = await emailSender.SendAsync(
            new ContactMessage(Input.Name.Trim(), Input.Email.Trim(), Input.Company?.Trim(), Input.Message.Trim()),
            cancellationToken);

        if (!delivered)
        {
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
