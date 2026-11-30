using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Data.Interfaces;
using Library.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Data.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        public IEnumerable<Loan> GetAll()
        {
            using var context = new DataContext();

            return context.Loans
                .Include(l => l.Reader)
                .Include(l => l.Publication)
                .Include(l => l.Librarian)
                .AsNoTracking()
                .ToList();
        }

        public void Add(Loan loan)
        {
            using var context = new DataContext();

            var reader = context.Readers
                .Include(r => r.LibraryCard)
                .FirstOrDefault(r => r.Id == loan.ReaderId) ?? throw new Exception("Читатель не найден");

            if (loan.IssueDate.Date < reader.LibraryCard.StartDate.Date ||
                loan.IssueDate.Date > reader.LibraryCard.FinishDate.Date)
            {
                throw new Exception("Читательский билет недействителен");
            }

            var publication = context.Publications.Find(loan.PublicationId) ?? throw new Exception("Издание не найдено");

            bool hasPermission = context.LibrarianThemes.Any(lt => lt.LibrarianId == loan.LibrarianId &&
                lt.ThemeId == publication.ThemeId);

            if (!hasPermission)
            {
                throw new Exception("Библиотекарь не имеет права выдавать издания данной тематики");
            }

            context.Loans.Add(loan);
            context.SaveChanges();
        }
    }
}
