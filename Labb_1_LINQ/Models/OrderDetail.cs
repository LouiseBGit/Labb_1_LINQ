using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1_LINQ.Models
{
    internal class OrderDetail
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        //naviagation properties
        //orderraden hör till en produkt
        public Product Product { get; set; } = null!;
        //OrderDetalil -raden ska veta vilken order den tillhör
        public Order Order { get; set; } = null!;
    }
}
