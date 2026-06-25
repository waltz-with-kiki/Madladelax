using Madladelax.Domain.Authentication.PhoneCode;
using Madladelax.Domain.Authentication.Session;
using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Authentication.Users.Login.Gmail;
using Madladelax.Domain.Authentication.Users.Login.Phone;
using Madladelax.Domain.Betting.BetSessions;
using Madladelax.Domain.Betting.BetSituations;
using Madladelax.Domain.Betting.GameSessions;
using Madladelax.Domain.Betting.MemberPrediction;
using Madladelax.Domain.Betting.Predictions;
using Madladelax.Domain.Betting.Predictions.SkinPredictions;
using Madladelax.Domain.Catalogs.Skins;
using Madladelax.Domain.Catalogs.Skins.Prices;
using Madladelax.Domain.Catalogs.Teams;
using Madladelax.Domain.Catalogs.Tournaments;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Postgres;

public sealed class AppContextPostgres : DbContext
{
    public AppContextPostgres(DbContextOptions<AppContextPostgres> options) : base(options)
    {
    }

    #region Catalogs
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<Skin> Skins { get; set; }
    public DbSet<Price> Prices { get; set; }

    #endregion

    #region MainSets
    public DbSet<User> Users => Set<User>();
    public DbSet<GameSession> GameSessions => Set<GameSession>();
    public DbSet<BetSession> BetSessions => Set<BetSession>();
    public DbSet<BetSituation> BetSituations => Set<BetSituation>();
    public DbSet<Prediction> Predictions => Set<Prediction>();
    public DbSet<MemberPrediction> MemberPredictions => Set<MemberPrediction>();
    public DbSet<SkinPrediction> SkinPredictions { get; set; }

    #endregion

    #region Auth
    public DbSet<GmailLogin> GmailLogins => Set<GmailLogin>();
    public DbSet<PhoneLogin> PhoneLogins => Set<PhoneLogin>();
    public DbSet<PhoneCode> PhoneCodes => Set<PhoneCode>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();

    #endregion


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppContextPostgres).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
