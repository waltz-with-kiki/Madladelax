namespace Madladelax.Domain.Authentication.Users.Login.Phone;

public sealed class PhoneLogin : UserLogin
{
    public string PhoneNumber { get; private set; }
    public override string AuthCode => PhoneNumber;
    private PhoneLogin() { }

    public static PhoneLogin Register(string phoneNumber)
    {
        return new PhoneLogin
        {
            UserId = null,
            PhoneNumber = phoneNumber,
            IsVerified = false
        };
    }

    public override void Verify() => IsVerified = true;
}
