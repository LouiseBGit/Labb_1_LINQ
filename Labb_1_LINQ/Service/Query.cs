using Labb_1_LINQ.Data;
using Labb_1_LINQ.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1_LINQ.Service
{
    internal class Query
    {
        internal List<Product> GetElectronics()
        {
            //koppling till databasen. Using stängs automatiskt när det är klart
            using var context = new AppDbContext();

            //använder navigation property (Where: Products --> Category)
            return context.Products
                .Where(p => p.Category.Name == "Electronics")
                .OrderByDescending(p => p.Price)
                .ToList();
        }

        
        internal List<Supplier> SupplierStatus()
        {
            using var context = new AppDbContext();
            //product --> Supplier. Ger leverantör till varje produkt
            //Destinct() används för att det inte ska komma dubbelt
            return context.Products
                .Where(p => p.StockQuantity < 10)
                .Select(p => p.Supplier)
                .Distinct()
                .ToList();
        }

        
        internal decimal TotalOrderAmoutLastMonth()
        {
            using var context = new AppDbContext();
            //Sum() istället för List() = totalbelopp och inte en lista med belopp
            return context.Orders
                .Where(o => o.OrderDate >= DateTime.Now.AddMonths(-1))
                .Sum(o => o.TotalAmount);
        }

        
        internal List<string> MostPopularProducts()
        {
            using var context = new AppDbContext();
            //OrderDetails --> Product
            //Grupperar efter produkt och lägger alla likadan produkter i samma grupp.
            //Key = Product
            return context.OrderDetails
                .GroupBy(od => od.Product)
                .Select(group =>
                    $"{group.Key.Name} - {group.Sum(od => od.Quantity)}")
                .OrderByDescending(od => od)
                .Take(3)
                .ToList();
        }

        internal List<string> Categories()
        {
            using var context = new AppDbContext();

            return context.Categories //hämtar alla kategorier
                .Select(c =>//väljer vad som ska fås ut. (anonymt objekt -hämtar bara de delar jag bestämmer)
                    $"Kategori: {c.Name} innehåller {c.Products.Count()} produkter")  //hämtar namnet på kategorin. c.Product = Navigation property -koppling till product
                .ToList(); //gör om resultatet till en lista
        }

        internal List<Order> OrderOver1000()
        {
            using var context = new AppDbContext();
            //navigation property
            //med Include funkar o.Customer.Name (o.Customer kan bli null.)
            return context.Orders
            .Include(o => o.Customer) //-Order --> Customer
            .Include(o => o.OrderDetails) //Order-- > OrderDetails
            .ThenInclude(od => od.Product) //OrderDetail --> Product
                .ThenInclude(p => p.Category) //Product --> Category
            .Where(o => o.TotalAmount > 1000)
            .ToList();

        }
        internal void Line()
        {
            Console.WriteLine("----------------------------------------------------------------\n");
        }
    }
}
