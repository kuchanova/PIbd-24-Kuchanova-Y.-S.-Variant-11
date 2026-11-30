using Library.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Reader> Readers { get; set; }
        public DbSet<LibraryCard> LibraryCards { get; set; }
        public DbSet<Librarian> Librarians { get; set; }
        public DbSet<Theme> Themes { get; set; }
        public DbSet<Publication> Publications { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<LibrarianTheme> LibrarianThemes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var password = Environment.GetEnvironmentVariable("LIBRARY_DB_PASSWORD");

            optionsBuilder.UseNpgsql($"Host=localhost;Port=5432;Database=LibraryDb;Username=postgres;Password={password}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Reader>()
                .HasOne(r => r.LibraryCard)
                .WithOne()
                .HasForeignKey<Reader>(r => r.CardId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Publication>()
                .HasOne(p => p.Theme)
                .WithMany()
                .HasForeignKey(p => p.ThemeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LibrarianTheme>()
                .HasKey(lt => new { lt.LibrarianId, lt.ThemeId });

            modelBuilder.Entity<LibrarianTheme>()
                .HasOne(lt => lt.Librarian)
                .WithMany()
                .HasForeignKey(lt => lt.LibrarianId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LibrarianTheme>()
                .HasOne(lt => lt.Theme)
                .WithMany()
                .HasForeignKey(lt => lt.ThemeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Reader)
                .WithMany()
                .HasForeignKey(l => l.ReaderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Publication)
                .WithMany()
                .HasForeignKey(l => l.PublicationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Librarian)
                .WithMany()
                .HasForeignKey(l => l.LibrarianId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
