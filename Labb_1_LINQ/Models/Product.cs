using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1_LINQ.Models
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        //navigation properties, för att koppla ihop klasserna
        //För att hitta vad det specifika CategoryId innehåller (inte vara en siffra (-id))
        public Category Category { get; set; } = null!;
        //för att hitta vad för leverantör och inte bara ett Id-nummer.
        public Supplier Supplier { get; set; } = null!;
    }
}
