
using Domain.Primitives.EntityTemplates;
using Madladelax.Domain.Authentication.PhoneCode.Services.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace Madladelax.Domain.Authentication.PhoneCode;

public sealed class PhoneCode : DomainAuditableEntity
{
    public Guid PhoneLoginId { get; private set; }
    public string HashedCode { get; set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsUsed { get; private set; }
    public int Attempts { get; private set; }
    [NotMapped]
    public string RawKey;
    public PhoneCode() { }
    private PhoneCode(Guid phoneLoginId, string code, DateTime expiresAt)
    {
        PhoneLoginId = phoneLoginId;
        HashedCode = code;
        ExpiresAt = expiresAt;
        IsUsed = false;
        Attempts = 0;
    }

    public void CodeIsUsed()
    {
        IsUsed = true;
    }

    public void BadAttempt()
    {
        Attempts++;
    }

    public static string GenerateKey() =>
        Random.Shared.Next(100000, 999999).ToString();

    internal static PhoneCode Create(Guid phoneLoginId, string key, string hashedCode)
    {
        var phoneCode = new PhoneCode(phoneLoginId, hashedCode, DateTime.UtcNow.AddMinutes(1));
        phoneCode.RawKey = key;
        return phoneCode;
    }
}
