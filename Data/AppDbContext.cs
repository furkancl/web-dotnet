using gazibnb_dotnet_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace gazibnb_dotnet_backend.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Listing> Listings => Set<Listing>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.Username).HasColumnName("username");
            entity.Property(x => x.Email).HasColumnName("email");
            entity.Property(x => x.EmailVerified).HasColumnName("email_verified");
            entity.Property(x => x.Image).HasColumnName("image");
            entity.Property(x => x.PasswordHash).HasColumnName("password");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<Listing>(entity =>
        {
            entity.ToTable("listings");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.Title).HasColumnName("title");
            entity.Property(x => x.Description).HasColumnName("description");
            entity.Property(x => x.Category).HasColumnName("category");
            entity.Property(x => x.RoomCount).HasColumnName("room_count");
            entity.Property(x => x.BathroomCount).HasColumnName("bathroom_count");
            entity.Property(x => x.GuestCount).HasColumnName("guest_count");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.Price).HasColumnName("price");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.Property(x => x.ImageData).HasColumnName("image_data").HasColumnType("bytea");
            entity.Property(x => x.ImageContentType).HasColumnName("image_content_type");

            entity.OwnsOne(x => x.Location, owned =>
            {
                owned.Property(p => p.Value).HasColumnName("value");
                owned.Property(p => p.Latitude).HasColumnName("latitude");
                owned.Property(p => p.Longitude).HasColumnName("longitude");
            });
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("reservations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.ListingId).HasColumnName("listing_id");
            entity.Property(x => x.StartDate).HasColumnName("start_date");
            entity.Property(x => x.EndDate).HasColumnName("end_date");
            entity.Property(x => x.TotalPrice).HasColumnName("total_price");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<UserFavorite>(entity =>
        {
            entity.ToTable("user_favorites");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.ListingId).HasColumnName("listing_id");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");

            entity.HasOne(x => x.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(x => x.UserId);

            entity.HasOne(x => x.Listing)
                .WithMany()
                .HasForeignKey(x => x.ListingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => new { x.UserId, x.ListingId }).IsUnique();
        });
    }

    public override int SaveChanges()
    {
        ApplyTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyTimestamps()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified))
                continue;

            switch (entry.Entity)
            {
                case User user:
                    if (entry.State == EntityState.Added) user.CreatedAt = utcNow;
                    user.UpdatedAt = utcNow;
                    break;

                case Listing listing:
                    if (entry.State == EntityState.Added) listing.CreatedAt = utcNow;
                    listing.UpdatedAt = utcNow;
                    break;

                case Reservation reservation:
                    if (entry.State == EntityState.Added) reservation.CreatedAt = utcNow;
                    reservation.UpdatedAt = utcNow;
                    break;

                case UserFavorite favorite when entry.State == EntityState.Added:
                    favorite.CreatedAt = utcNow;
                    break;
            }
        }
    }
}
