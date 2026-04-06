using System;
using System.Collections.Generic;
using System.Linq;

namespace Linq
{
    #region Data Models
    public class Product
    {
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Order
    {
        public DateTime OrderDate { get; set; }
    }

    public class Customer
    {
        public string CustomerID { get; set; }
        public List<Order> Orders { get; set; }
    }
    #endregion

    class Program
    {
        static void Main(string[] args)
        {
            #region Mock Data Initialization
            List<Product> ProductList = new List<Product>();
            List<Customer> CustomerList = new List<Customer>();
            #endregion

            #region 1
            var seafoodProducts = ProductList.Where(p => p.Category == "Seafood");

            foreach (var p in seafoodProducts)
            {
                Console.WriteLine($"{p.ProductName}: ${p.UnitPrice}");
            }
            #endregion

            #region 2
            var productNames = ProductList.Select(p => p.ProductName);

            foreach (var name in productNames)
            {
                Console.WriteLine(name);
            }
            #endregion

            #region 3
            var sortedProducts = ProductList.OrderBy(p => p.UnitPrice);

            foreach (var p in sortedProducts)
            {
                Console.WriteLine($"{p.ProductName}: ${p.UnitPrice}");
            }
            #endregion

            #region 4
            var midRangeProducts = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in midRangeProducts)
            {
                Console.WriteLine($"{p.ProductName}: ${p.UnitPrice}");
            }
            #endregion

            #region 5
            var inStockCondiments = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            foreach (var p in inStockCondiments)
            {
                Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
            }
            #endregion

            #region 6
            var productStatuses = ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var p in productStatuses)
            {
                Console.WriteLine($"{p.Name} | ${p.Price} | {p.StockStatus}");
            }
            #endregion

            #region 7
            var numberedProducts = ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var p in numberedProducts)
            {
                Console.WriteLine(p);
            }
            #endregion

            #region 8
            var sortedCatAndPrice = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var p in sortedCatAndPrice)
            {
                Console.WriteLine($"{p.Category} - {p.ProductName}: ${p.UnitPrice}");
            }
            #endregion

            #region 9
            var beveragesByStock = ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock);

            foreach (var p in beveragesByStock)
            {
                Console.WriteLine($"{p.ProductName}: {p.UnitsInStock} in stock");
            }
            #endregion

            #region 10
            var ordersFrom97 =
                from c in CustomerList
                from o in c.Orders
                where o.OrderDate.Year >= 1997
                select new { c.CustomerID, o.OrderDate };

            foreach (var order in ordersFrom97)
            {
                Console.WriteLine($"Customer: {order.CustomerID}, Date: {order.OrderDate.ToShortDateString()}");
            }
            #endregion

            #region 11
            var productsWithPosition = ProductList.Select((p, index) => new
            {
                Position = index + 1,
                p.ProductName
            });

            foreach (var p in productsWithPosition)
            {
                Console.WriteLine($"Position: {p.Position}, Name: {p.ProductName}");
            }
            #endregion

            #region 12
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords = Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var word in sortedWords)
            {
                Console.WriteLine(word);
            }
            #endregion

            #region 13
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var reversedIDigits = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse();

            foreach (var digit in reversedIDigits)
            {
                Console.WriteLine(digit);
            }
            #endregion
        }
    }
}