
using Domain.Primitives.EntityTemplates;
using System.ComponentModel.DataAnnotations.Schema;

namespace Madladelax.Domain.Authentication.Users.Login;

public abstract class UserLogin : DomainAuditableEntity
{
    public Guid? UserId { get; protected set; }
    public bool IsVerified { get; protected set; }
    [NotMapped]
    public abstract string AuthCode { get; }

    public bool IsPendingUser => UserId is null;

    public void AttachUser(Guid userId)
    {
        if (UserId is not null)
            throw new Exception("User already attached");

        UserId = userId;
    }

    public abstract void Verify();
}
