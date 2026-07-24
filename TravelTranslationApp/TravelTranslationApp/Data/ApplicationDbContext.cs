using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelTranslationApp.Models;

namespace TravelTranslationApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

		public DbSet<User> User { get; set; }
        public DbSet<Translation> Translations { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User-Translation relationship (using IdentityUser)
            builder.Entity<Translation>()
                .HasOne(t => t.User)
                .WithMany(u => u.Translations)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User-UserPreference relationship (one-to-one)
            builder.Entity<UserPreference>()
                .HasOne(p => p.User)
                .WithOne(u => u.UserPreference)
                .HasForeignKey<UserPreference>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}