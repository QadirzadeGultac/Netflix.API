
using Microsoft.EntityFrameworkCore;
using Netflix.API.Models;

namespace Netflix.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
   
    public DbSet<Users> Users { get; set; }

    public DbSet<Profiles> Profiles { get; set; }

    public DbSet<CardData> CardData { get; set; }

    public DbSet<SubscriptionPlans> SubscriptionPlans { get; set; }

    public DbSet<UserSubscriptions> UserSubscriptions { get; set; }

    public DbSet<Payments> Payments { get; set; }

    public DbSet<Contents> Contents { get; set; }

    public DbSet<Episode> Episodes { get; set; }

    public DbSet<Genres> Genres { get; set; }

    public DbSet<ContentGenres> ContentGenres { get; set; }

    public DbSet<WatchHistory> WatchHistories { get; set; }

    public DbSet<Watchlist> Watchlists { get; set; }

    public DbSet<RefreshTokens> RefreshTokens { get; set; }
    public DbSet<Favorite> Favorite { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
