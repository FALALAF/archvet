using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BlazorApp1.Models;

namespace BlazorApp1.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Twoje istniejące tabele
        public DbSet<Osoba> Osoby { get; set; }
        public DbSet<Plec> SlownikPlec { get; set; }

        // NOWE: Tabele dla systemu grup
        public DbSet<Group> Groups { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<UserLog> UserLogs { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // WAŻNE! To musi być na początku

            modelBuilder.Entity<Osoba>()
                .ToTable("osoba");

            modelBuilder.Entity<Plec>().HasData(
                new Plec { Id = 1, Nazwa = "Mężczyzna" },
                new Plec { Id = 2, Nazwa = "Kobieta" },
                new Plec { Id = 3, Nazwa = "Inna" }
            );

            // NOWE: Konfiguracja relacji wiele-do-wielu dla grup
            modelBuilder.Entity<UserGroup>()
                .HasKey(ug => new { ug.UserId, ug.GroupId });

            modelBuilder.Entity<UserGroup>()
                .HasOne(ug => ug.User)
                .WithMany()
                .HasForeignKey(ug => ug.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserGroup>()
                .HasOne(ug => ug.Group)
                .WithMany(g => g.UserGroups)
                .HasForeignKey(ug => ug.GroupId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}