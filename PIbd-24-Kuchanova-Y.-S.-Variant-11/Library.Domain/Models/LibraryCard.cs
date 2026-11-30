using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Domain.Models
{
    public class LibraryCard
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        public string Number { get; private set; }

        [Column(TypeName = "date")]
        public DateTime StartDate { get; private set; }

        [Column(TypeName = "date")]
        public DateTime FinishDate { get; private set; }

        protected LibraryCard()
        {
        }

        private LibraryCard(int id, string number, DateTime startDate, DateTime finishDate)
        {
            Id = id;
            Number = number;
            StartDate = startDate;
            FinishDate = finishDate;
        }

        public static LibraryCard Create(int id, string number, DateTime startDate, DateTime finishDate)
        {
            if (id < 0)
                throw new ArgumentException("ID не может быть отрицательным", nameof(id));

            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Номер билета не может быть пустым", nameof(number));

            if (finishDate < startDate)
                throw new ArgumentException("Дата окончания не может быть раньше даты выдачи", nameof(finishDate));

            return new LibraryCard(id, number, startDate, finishDate);
        }
    }
}
