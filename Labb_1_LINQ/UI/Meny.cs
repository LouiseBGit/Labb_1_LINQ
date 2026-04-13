using Labb_1_LINQ.Models;
using Labb_1_LINQ.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Labb_1_LINQ.UI
{
    internal class Meny
    {
        //gör Query till fält för att slippa upprepning i varje metod
        private readonly Query _query = new Query();
        internal void Welcome()
        {
            Console.WriteLine("Välkommen till denna e-handelsapplikation!");
            _query.Line();
            ShowMenu();
        }
        
        internal void ShowMenu()
        {
            string choice;
            Console.Clear();
            Console.WriteLine("Meny");
            _query.Line();

            Console.WriteLine("Gör ditt val(ange siffran):");

            do
            {
                _query.Line();
                Console.WriteLine("1. Visa alla produkter i kategorin \"Electronics\" sorterat efter pris (högst först)");
                Console.WriteLine("2. Lista alla leverantörer som har produkter med ett lagersaldo under 10 enheter");
                Console.WriteLine("3. Visa det totala ordervärdet för alla ordrar gjorda under den senaste månaden");
                Console.WriteLine("4. Visa de 3 mest sålda produkterna");
                Console.WriteLine("5. Lista alla kategorier och antalet produkter i varje kategori");
                Console.WriteLine("6. Visa alla ordrar med tillhörande kunduppgifter och orderdetaljer där totalbeloppet överstiger 1000 kr");
                Console.WriteLine("0. Avsluta...");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        ShowGetElectronics();
                        break;
                    case "2":
                        Console.Clear();
                        ShowSupplierStatus();
                        break;
                    case "3":
                        Console.Clear();
                        ShowTotalOrderAmoutLastMonth();
                        break;
                    case "4":
                        Console.Clear();
                        ShowMostPopularProducts();
                        break;
                    case "5":
                        Console.Clear();
                        ShowCategories();
                        break;
                    case "6":
                        Console.Clear();
                        ShowOrderOver1000();
                        break;
                }
            } while (choice != "0");
            
            Console.WriteLine("Ha en fin dag!");
        }

        internal void ShowGetElectronics()
        {
            var getElectronics = _query.GetElectronics();
            Console.WriteLine("Produkter i kategorin Elektronik (pris fallande ordning):");
            _query.Line();

            foreach (var p in getElectronics)
            {
                Console.WriteLine($"{p.Name} - {p.Price} kr.");
            }
        }

        internal void ShowSupplierStatus()
        {
            var SupplierStatus = _query.SupplierStatus();
            Console.WriteLine("Namn på leverantör, med produkter där lagersaldo är under 10 st:");
            _query.Line();

            foreach (var p in SupplierStatus)
            {
                Console.WriteLine($"{p.Name}");
            }
        }
        internal void ShowTotalOrderAmoutLastMonth()
        {
            var TotalOrderAmoutLastMonth = _query.TotalOrderAmoutLastMonth();

            Console.WriteLine("Totalt ordervärde för senaste månaden:");
            _query.Line();
            Console.WriteLine($"{TotalOrderAmoutLastMonth} kr");
        }
        internal void ShowMostPopularProducts()
        {
            var MostPopularProducts = _query.MostPopularProducts();
            Console.WriteLine("Namn på leverantör, med produkter där lagersaldo är under 10 st:");
            _query.Line();

            foreach (var i in MostPopularProducts)
            {
                Console.WriteLine(i);
                //Console.WriteLine($"{i.ProductName} - {i.TotalSum} st sålda produkter");
            }
        }

        internal void ShowCategories()
        {
            var Categories = _query.Categories();

            foreach (var c in Categories)
            {
                Console.WriteLine(c);
            }
        }

        internal void ShowOrderOver1000()
        {
            var Orders = _query.OrderOver1000();

            Console.WriteLine("Information kring ordrar över 1000 kr:");
            _query.Line();

            foreach (var o in Orders)
            {
                Console.WriteLine("\nKundinfo:\n");
                Console.WriteLine($"Order {o.Id} - Namn: {o.Customer.Name}, Telefon: {o.Customer.Phone}\nOrderbelopp: {o.TotalAmount} kr");

                foreach (var od in o.OrderDetails)
                {
                    Console.WriteLine("\nOrderdetaljer:\n");
                    Console.WriteLine($"Produktnamn: {od.Product.Name} från produktkategori: {od.Product.Category.Name}\nAntal: {od.Quantity}");
                }
                _query.Line();
            }
        }


    }
}
