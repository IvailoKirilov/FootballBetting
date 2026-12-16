using FootballBetting.Models;
using Microsoft.EntityFrameworkCore;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Country> Countries { get; }
    public DbSet<Town> Towns { get; }
    public DbSet<Color> Colors { get; }
    public DbSet<Team> Teams { get; }
    public DbSet<Position> Positions { get; }
    public DbSet<Player> Players { get; }
    public DbSet<PlayerStatistic> PlayerStatistics { get; }
    public DbSet<Game> Games { get; }
    public DbSet<Bet> Bets { get; }
    public DbSet<User> Users { get; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=FootballBettingDb;User Id=sa;Password=Strong!Password123;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlayerStatistic>()
            .HasKey(ps => new { ps.GameId, ps.PlayerId });

        modelBuilder.Entity<Town>()
            .HasOne(t => t.Country)
            .WithMany(c => c.Towns)
            .HasForeignKey(t => t.CountryId);

        modelBuilder.Entity<Team>()
            .HasOne(t => t.Town)
            .WithMany(town => town.Teams)
            .HasForeignKey(t => t.TownId);

        modelBuilder.Entity<Team>()
            .HasOne(t => t.PrimaryKitColor)
            .WithMany()
            .HasForeignKey(t => t.PrimaryKitColorId);

        modelBuilder.Entity<Team>()
            .HasOne(t => t.SecondaryKitColor)
            .WithMany()
            .HasForeignKey(t => t.SecondaryKitColorId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Player>()
            .HasOne(p => p.Team)
            .WithMany(t => t.Players)
            .HasForeignKey(p => p.TeamId);

        modelBuilder.Entity<Player>()
            .HasOne(p => p.Position)
            .WithMany(position => position.Players)
            .HasForeignKey(p => p.PositionId);

        modelBuilder.Entity<Game>()
            .HasOne(g => g.HomeTeam)
            .WithMany(t => t.HomeGames)
            .HasForeignKey(g => g.HomeTeamId);

        modelBuilder.Entity<Game>()
            .HasOne(g => g.AwayTeam)
            .WithMany(t => t.AwayGames)
            .HasForeignKey(g => g.AwayTeamId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<PlayerStatistic>()
            .HasOne(ps => ps.Game)
            .WithMany(g => g.PlayerStatistics)
            .HasForeignKey(ps => ps.GameId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<PlayerStatistic>()
            .HasOne(ps => ps.Player)
            .WithMany(p => p.PlayerStatistics)
            .HasForeignKey(ps => ps.PlayerId);

        modelBuilder.Entity<Bet>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bets)
            .HasForeignKey(b => b.UserId);

        modelBuilder.Entity<Bet>()
            .HasOne(b => b.Game)
            .WithMany(g => g.Bets)
            .HasForeignKey(b => b.GameId);
    }
}
