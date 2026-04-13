using Labb_1_LINQ.Data;
using Labb_1_LINQ.Models;
using Labb_1_LINQ.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.Versioning;

namespace Labb_1_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var menu = new Meny();
            menu.Welcome();
        }
    }
}
