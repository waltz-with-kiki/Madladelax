using Madladelax.Domain.Authentication.Users;
using Madladelax.Domain.Betting.BetSessions;
using Madladelax.Domain.Betting.BetSituations;
using Madladelax.Domain.Betting.GameSessions;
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

    #endregion

    #region MainSets
    public DbSet<User> Users => Set<User>();
    public DbSet<GameSession> GameSessions => Set<GameSession>();
    public DbSet<BetSession> BetSessions => Set<BetSession>();
    public DbSet<BetSituation> BetSituations => Set<BetSituation>();

    #endregion


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppContextPostgres).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
