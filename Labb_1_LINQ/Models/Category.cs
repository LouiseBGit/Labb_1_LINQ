using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1_LINQ.Models
{
    internal class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        //navigation properties
        //en kategori kan ha många produkter = ICollection. Listnamnet är lokalt för klassen
        public ICollection<Product> Products { get; set; } = [];
    }
}
