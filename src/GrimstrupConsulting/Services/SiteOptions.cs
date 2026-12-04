namespace GrimstrupConsulting.Services;

/// <summary>Business details shown across the site. Edit the "Site" section of appsettings.json.</summary>
public class SiteOptions
{
    public string Name { get; set; } = "Grimstrup Consulting";
    public string Tagline { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Location { get; set; } = "";
    public string LinkedInUrl { get; set; } = "";
    public string GitHubUrl { get; set; } = "";
}

/// <summary>Contact form delivery settings. Edit the "Contact" section of appsettings.json.</summary>
public class ContactOptions
{
    public string ToAddress { get; set; } = "";
    public string FromAddress { get; set; } = "";
    public string SmtpHost { get; set; } = "";
    public int SmtpPort { get; set; } = 587;
    public string SmtpUser { get; set; } = "";
    public string SmtpPassword { get; set; } = "";
    public bool EnableSsl { get; set; } = true;

    /// <summary>Most enquiries the form will send in any 24 hours, across all visitors. 0 = no cap.</summary>
    public int DailyLimit { get; set; } = 50;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(SmtpHost) &&
        !string.IsNullOrWhiteSpace(ToAddress) &&
        !string.IsNullOrWhiteSpace(FromAddress);
}
