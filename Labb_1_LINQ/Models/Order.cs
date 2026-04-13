using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1_LINQ.Models
{
    internal class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;

        //navigation properties 
        //en order hör till en kund
        public Customer Customer { get; set; } = null!;
        //en order kan innehålla många produkter. Detta kopplas genom OrderDetails
        public ICollection<OrderDetail> OrderDetails { get; set; } = [];
    }
}
