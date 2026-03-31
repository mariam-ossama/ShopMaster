using System.Xml.Linq;
using ShopMaster.Models;
using ShopMaster.Services;

namespace ShopMaster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Product Catalog
            List<Product> catalog = new() {
    new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
    new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
    new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
    new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
    new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
    new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
    new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
    new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
    new Product { Id=9,Name="Headphones", Category="Electronics", Price=150, Stock = 15 }
            };
            #endregion

            #region Task 01 : Smart Product Search

            Helper.ChangeTextColor("======== Task 01 ========\n", ConsoleColor.DarkCyan);

            List<Product> electronics = ProductService.SearchProducts(catalog, 
                p => p.Category == "Electronics");
            List<Product> productsLessThan50 = ProductService.SearchProducts(catalog, 
                p => p.Price < 50);
            List<Product> productsInStock = ProductService.SearchProducts(catalog, 
                p => p.Stock > 0);
            List<Product> clothesBelow100 = ProductService.SearchProducts(catalog, 
                p => (p.Category == "Clothing") && (p.Price < 100));

            //  PRINT
            Helper.PrintList("Electronics", electronics);
            Helper.PrintList("Under $50", productsLessThan50);
            Helper.PrintList("In Stock", productsInStock);
            Helper.PrintList("Clothes Below $100", clothesBelow100);
            #endregion

            #region Task 03 : Custom Report Generator

            // 3.1  Print Reports
            Helper.ChangeTextColor("\n======== Task 03 ========\n", ConsoleColor.DarkCyan);

            Helper.ChangeTextColor($"--- Short Report ---", ConsoleColor.Magenta);
            ProductService.PrintReport(catalog, p => 
                  Console.WriteLine($"{p.Name} - ${p.Price}"));

            Helper.ChangeTextColor($"--- Detailed Report ---", ConsoleColor.Magenta);
            ProductService.PrintReport(catalog, p => 
                  Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));


            // 3.2  Transform Products 
            Helper.ChangeTextColor("\n======== Task 03 ========\n", ConsoleColor.DarkCyan);


            var summaryList = ProductService.TransformProducts(catalog, 
                p => $"{p.Name} (${p.Price})");
            Helper.PrintList("Summary List", summaryList);

            var priceLabels = ProductService.TransformProducts(catalog, 
                p => p.Price > 100 ? $"{p.Name}: Expensive!" : $"{p.Name}: Affordable!");
            Helper.PrintList("Price Labels", priceLabels);


            // 3.3. Filter Products
            var stockAlert = ProductService.FilterProducts(catalog, 
                p => p.Stock < 20 );

            Helper.ChangeTextColor($"--- Low-Stock Alert ---", ConsoleColor.Magenta);
            ProductService.PrintReport(stockAlert, 
                p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));
            #endregion
        }
    }
}
