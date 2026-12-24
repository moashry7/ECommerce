namespace ECommerce.UseCases.Common.Settings;

public sealed class EmailSettings
{
    public const string SectionName = "Email";

    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "ECommerce";
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string? Username { get; set; }
    public string? Password { get; set; }
}
