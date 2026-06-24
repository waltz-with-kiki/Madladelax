
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login;
using Madladelax.Domain.Authentication.Users.Login.Gmail;
using Madladelax.Domain.Authentication.Users.Login.Phone;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Repositories.Authentication;

internal sealed class LoginRepository : ILoginRepository
{
    private readonly AppContextPostgres _dbContext;
    public LoginRepository(AppContextPostgres dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<PhoneLogin?> GetByPhoneAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        return await _dbContext.PhoneLogins.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber, cancellationToken);
    }
    public async Task<GmailLogin?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await _dbContext.GmailLogins.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }
    public async Task<UserAuth> GetUserAuthByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var notAuth = "Неавторизованный пользователь";

        var userAuth = await _dbContext.Users.Where(x => x.Id == userId)
            .GroupJoin(_dbContext.GmailLogins,
                user => user.Id,
                gmailLoginGroup => gmailLoginGroup.UserId,
                (user, gmailLoginGroup) => new { user, gmailLoginGroup })
            .SelectMany(x => x.gmailLoginGroup.DefaultIfEmpty(),
                (x, gmailLogin) => new { User = x.user, GmailLogin = gmailLogin })
            .GroupJoin(_dbContext.PhoneLogins,
                x => x.User.Id,
                phoneLoginGroup => phoneLoginGroup.UserId,
                (x, phoneLoginGroup) => new { x.User, x.GmailLogin, phoneLoginGroup })
            .SelectMany(x => x.phoneLoginGroup.DefaultIfEmpty(),
                (x, phoneLogin) => new { x.User, x.GmailLogin, PhoneLogin = phoneLogin })
            .Select(x => new UserAuth
            {
                Id = x.User.Id,
                Nick = x.User.Nick,
                Role = x.User.Role,
                AuthCode = x.GmailLogin != null ? x.GmailLogin.AuthCode :
                x.PhoneLogin != null ? x.PhoneLogin.AuthCode : notAuth,
                GmailLoginId = x.GmailLogin != null ? x.GmailLogin.Id
                : null,
                PhoneLoginId = x.PhoneLogin != null ? x.PhoneLogin.Id 
                : null,
            }).FirstOrDefaultAsync(cancellationToken);

        if (userAuth == null ||
            userAuth.AuthCode != notAuth)
                throw new Exception("Не удалось получить авторизованного пользователя");

        return userAuth;
    }
}
