using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BlazorApp1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // --- Tabele ---
        public DbSet<Pies> Psy { get; set; } = default!;

        // Jeśli planujesz inne tabele, możesz dodać:
        // public DbSet<Osoba> Osoby { get; set; } = default!;
        // public DbSet<Plec> Plcie { get; set; } = default!;
        // public DbSet<Rasa> Rasy { get; set; } = default!;
        // public DbSet<TypSiersci> TypySiersci { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Mapowanie tabeli "psy" ---
            modelBuilder.Entity<Pies>(entity =>
            {
                entity.ToTable("psy");

                entity.HasKey(e => e.Id);

                // Relacja z Osoba (jeśli będzie dodana)
                // entity.HasOne<Osoba>()
                //       .WithMany()
                //       .HasForeignKey(e => e.IdOsoby)
                //       .OnDelete(DeleteBehavior.Restrict);

                // Można też zdefiniować relacje rodzic–dziecko (ojciec, matka)
                // entity.HasOne<Pies>()
                //       .WithMany()
                //       .HasForeignKey(e => e.IdOjca)
                //       .OnDelete(DeleteBehavior.Restrict);
                // entity.HasOne<Pies>()
                //       .WithMany()
                //       .HasForeignKey(e => e.IdMatki)
                //       .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
