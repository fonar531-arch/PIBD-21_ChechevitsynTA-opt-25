using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otp_lab_25
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        protected Category() { }
        public ICollection<Product> Products { get; internal set; } = new List<Product>();
        public static Category Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название категории не может быть пустым.", nameof(name));

            return new Category { Name = name.Trim() };
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название категории не может быть пустым.", nameof(name));

            Name = name.Trim();
        }
    }
}
