using Microsoft.EntityFrameworkCore;
using Szallasfoglalas.Models;

namespace Szallasfoglalas.Data
{
    public class PensionDbContext(DbContextOptions<PensionDbContext> options) : DbContext(options)
    {
        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Guest> Guests => Set<Guest>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Review> Reviews => Set<Review>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Models.RoomType>(e =>
            {
                e.HasIndex(x => x.Name).IsUnique();
                e.Property(x => x.Name).IsRequired().HasMaxLength(50);
                e.Property(x => x.PricePerNight).HasPrecision(10, 2);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_RoomType_Capacity", "Capacity BETWEEN 1 AND 10");
                    t.HasCheckConstraint("CK_RoomType_PricePerNight", "PricePerNight > 0");
                });
            });

            modelBuilder.Entity<Models.Room>(e =>
            {
                e.HasIndex(x => new { x.Number, x.Floor }).IsUnique();
                e.Property(x => x.Number).IsRequired();
                e.Property(x => x.Floor).IsRequired();
                e.Property(x => x.IsActive).IsRequired();
                e.HasOne(x => x.RoomType)
                    .WithMany(x => x.Rooms)
                    .HasForeignKey(x => x.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Models.Guest>(e =>
            {
                e.Property(x => x.Name).IsRequired().HasMaxLength(100);
                e.Property(x => x.Email).IsRequired().HasMaxLength(100);
                e.Property(x => x.Phone).IsRequired().HasMaxLength(20);
            });

            modelBuilder.Entity<Models.Booking>(e =>
            {
                e.Property(x => x.CheckIn).IsRequired();
                e.Property(x => x.CheckOut).IsRequired();
                e.Property(x => x.NumberOfGuests).IsRequired();
                e.Property(x => x.Status).IsRequired();
                e.Property(x => x.TotalPrice).HasPrecision(12, 2);
                e.HasOne(x => x.Guest)
                    .WithMany(x => x.Bookings)
                    .HasForeignKey(x => x.GuestId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Room)
                    .WithMany()
                    .HasForeignKey(x => x.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Booking_CheckIn", "CheckIn < CheckOut");
                    t.HasCheckConstraint("CK_Booking_NumberOfGuests", "NumberOfGuests > 0");
                    t.HasCheckConstraint("CK_Booking_TotalPrice", "TotalPrice >= 0");
                });
            });

            modelBuilder.Entity<Models.Review>(e =>
            {
                e.Property(x => x.Rating).IsRequired();
                e.Property(x => x.Comment).HasMaxLength(500);
                e.HasOne(x => x.Booking)
                    .WithOne(x => x.Review)
                    .HasForeignKey(x => x.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Review_Rating", "Rating BETWEEN 1 AND 5");
                });
            });
        }
    }
}
