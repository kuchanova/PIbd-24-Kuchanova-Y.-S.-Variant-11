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
    }
}
