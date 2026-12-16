using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Library.Domain.Models
{
    public class Theme
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        public string Name { get; private set; }

        protected Theme()
        {
        }

        private Theme(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public static Theme Create(int id, string name)
        {
            if (id < 0)
                throw new ArgumentException("ID не может быть отрицательным", nameof(id));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название тематики не может быть пустым", nameof(name));

            return new Theme(id, name);
        }
    }
}
