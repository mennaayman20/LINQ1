using LINQ1.DataSource;
using LINQ1.Models;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Globalization;
using System.Xml.Linq;
namespace LINQ1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1.Get all products from the "Seafood" category.Print each product's name and price. 

            var q1 = Source.ProductList.Where(p => p.Category == "Seafood");

            foreach (var item in q1)
                Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");

            //2.Get a list of only the product names from ProductList.Print each name.

            var q2 = Source.ProductList.Select(p => p.ProductName);

            foreach (var name in q2)
                Console.WriteLine(name);

            //3.Sort all products by UnitPrice(ascending). Print each product's name and price.

            var q3 = Source.ProductList.OrderBy(p => p.UnitPrice);

            foreach (var item in q3)
                Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");

            //4.Get all products where UnitPrice is between 10 and 30
            var q4 = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            //5.Get all products that are in stock(UnitsInStock > 0) and belong to the "Condiments" category.
            var q5 = Source.ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Spices & Condiments");

//            6.Create a new anonymous type with three properties: 
//● Name → the product name
//● Price → the unit price
//● StockStatus → a string: "Available" if UnitsInStock > 0, 
//otherwise "Out of Stock"
//● Print the result.

            var q6 = Source.ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in q6)
                Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");

            //7.Print each product's name along with its position (1-based)  in the list. Expected format: 1.Chai, 2.Chang, etc.

            var q7 = Source.ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");

            foreach (var line in q7)
                Console.WriteLine(line);

            //8.Sort ProductList by Category ascending, then within each category, sort by UnitPrice descending.
            
            var q8 = Source.ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            foreach (var item in q8)
                Console.WriteLine($"{item.Category} - {item.ProductName} - {item.UnitPrice}");

            //9.Get all products from the "Beverages" category, sorted by
            //UnitsInStock descending. Print name and stock.

            var q9 = Source.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);

            foreach (var item in q9)
                Console.WriteLine($"{item.ProductName} - {item.UnitsInStock}");


            //            10.Using QUERY SYNTAX with a compound from clause, list
            //all orders placed in 1997 or later showing CustomerID and
            //OrderDate.


            var q10 = from c in Source.CustomerList
                      from o in c.Orders
                      where o.OrderDate.Year >= 1997
                      select new { c.CustomerID, o.OrderDate };
            foreach (var item in q10)
                Console.WriteLine($"{item.CustomerID} - {item.OrderDate:d}");


            //11.Show position number alongside ProductName
            var q11 = Source.ProductList.Select((p, i) => new
            {
                Position = i + 1,
                p.ProductName
            });



//            12.Sort first by-word length and then by a
//case -insensitive sort of the words in an array.
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BIUeBeRrY", "ClOvEr", "cHeRry" };

            var q12 = Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);


            //            13.Create a list of all digits in the array whose second
            //letter is 'i' that is reversed from the order in the
            //original array.

            string[] Arr2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var q13 = Arr2
                .Where(w => w.Length > 1 && w[1] == 'i')
                .Reverse();
            foreach (var item in q13)
                Console.WriteLine(item);

        }
    }
}
