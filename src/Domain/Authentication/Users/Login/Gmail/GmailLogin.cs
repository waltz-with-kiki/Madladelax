namespace Madladelax.Domain.Authentication.Users.Login.Gmail;

public sealed class GmailLogin : UserLogin
{
    public string Email { get; private set; }
    public string? GoogleSub { get; private set; }
    public string? PictureUrl { get; private set; }
    public override string AuthCode => Email;

    private GmailLogin() { }

    public static GmailLogin Register(string email, string? googleSub = null)
    {
        return new GmailLogin
        {
            UserId = null,
            Email = email,
            GoogleSub = googleSub,
            IsVerified = googleSub is not null
        };
    }

    public void UpdateGoogleProfile(string pictureUrl) => PictureUrl = pictureUrl;
    public override void Verify() => IsVerified = true;
}
