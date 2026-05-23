namespace OrderSystem.Domain.Entities;

using Common;

public class Merchant : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string WebhookUrl { get; private set; } = string.Empty;
    public string WebhookSecret { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private Merchant() { }

    public static Merchant Create(string name, string email, string webhookUrl)
    {
        return new Merchant
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = email,
            WebhookUrl = webhookUrl,
            WebhookSecret = GenerateSecret(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    private static string GenerateSecret()
        => Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
}