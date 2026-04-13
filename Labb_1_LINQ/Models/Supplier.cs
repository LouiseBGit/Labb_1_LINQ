using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1_LINQ.Models
{
    internal class Supplier
    {
        public int Id { get; set; }
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Phone { get; set; }

        //navigation properties
        //en leverantör kan ha många produkter = ICollection. Listnamnet är lokalt för klassen
        public ICollection<Product> Products { get; set; } = [];

    }
}
