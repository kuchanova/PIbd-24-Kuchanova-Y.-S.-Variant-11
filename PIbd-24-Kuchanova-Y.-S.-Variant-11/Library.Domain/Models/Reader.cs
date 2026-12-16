using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Domain.Models
{
    public class Reader
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        public string FullName { get; private set; }

        public int CardId { get; private set; }

        [ForeignKey(nameof(CardId))]
        public LibraryCard LibraryCard { get; private set; }

        protected Reader()
        {
        }

        private Reader(int id, string fullName, int cardId)
        {
            Id = id;
            FullName = fullName;
            CardId = cardId;
        }

        public static Reader Create(int id, string fullName, int cardId)
        {
            if (id < 0)
                throw new ArgumentException("ID не может быть отрицательным", nameof(id));

            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО читателя не может быть пустым", nameof(fullName));

            if (cardId <= 0)
                throw new ArgumentException("Некорректный ID читательского билета", nameof(cardId));

            return new Reader(id, fullName, cardId);
        }
    }
}
