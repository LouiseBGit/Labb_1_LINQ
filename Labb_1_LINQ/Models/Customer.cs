using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1_LINQ.Models
{
    internal class Customer
    {
        public int Id { get; set; }
        //Required -Namn måste anges, MaxLength -max antal tecken för Namn.
        [Required]
        [MaxLength(50), MinLength(2)]
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Phone { get; set; }
        public string Address { get; set; } = string.Empty;

        //navigation properties
        //en kund kan ha många ordrar = ICollection. Listnamnet är lokalt för klassen
        public ICollection<Order> Orders { get; set; } = [];
    }
}
