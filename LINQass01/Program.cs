global using LINQ.DataSources;
global using LINQ.Models;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Globalization;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace LINQass01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1  Get all products from the "Seafood" category. Print each product's name and price

            //var resullt = Source.ProductList.Where(x=>x.Category.Equals( "Seafood", StringComparison.OrdinalIgnoreCase)); //methode

            ////var resullt02 = from p in Source.ProductList        //quary
            ////              where p.Category == "seafood"
            ////              select new { p.ProductName, p.UnitPrice };

            //foreach (var item in resullt)
            //{
            //    Console.WriteLine($"{item.ProductName}      {item.UnitPrice}");
            //}


            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            // Q2 Get a list of only the product names from ProductList. Print each name.

            //var names = Source.ProductList.Select(p => p.ProductName);

            //foreach (var name in names)
            //{
            //    Console.WriteLine(name);
            //}


            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------



            //  3.Sort all products by UnitPrice(ascending). Print each product's name and price.

            //var ascendingunitprice = Source.ProductList.OrderBy(p => p.UnitPrice);

            //foreach (var item in ascendingunitprice)
            //{
            //    Console.WriteLine($"name:{item.ProductName} price:{item.UnitPrice}");
            //}


            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            // Q4 Get all products where UnitPrice is between 10 and 30

            //var fillter = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            //foreach (var item in fillter)
            //{
            //    Console.WriteLine(item);
            //}


            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            // Q5 Get all products that are in stock (UnitsInStock > 0) and belong to the "Condiments" category.
            //var result = Source.ProductList.Where(p => p.UnitsInStock > 0 && p.Category.Contains ("Condiments"));
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------



            /*Q6.Create a new anonymous type with three properties:
            ● Name → the product name
            ● Price → the unit price
            ● StockStatus → a string: "Available" if UnitsInStock > 0,
             otherwise "Out of Stock"
            ● Print the result.*/

            //var res=Source.ProductList .Select (x => new
            //{
            //    name=x.ProductName,
            //    price=x.UnitPrice,
            //    stockstatus=x.UnitsInStock>0? "Available": "Out of Stock"
            //});

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            /*Q7.Print each product's name along with its position (1-based)
            in the list. Expected format: 1.Chai, 2.Chang, etc.*/

            //int index;

            //var result=Source.ProductList.Select((p,i)=> $"{ p.ProductName}   {i-51}");

            //foreach (var item in result) { Console.WriteLine(item); }


            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------



            /*Q8 Sort ProductList by Category ascending, then within each
            category, sort by UnitPrice descending.*/

            //var ascending = Source.ProductList.OrderBy(x => x.Category ).ThenByDescending( x => x.UnitPrice);

            //foreach (var item in ascending)
            //{
            //    Console.WriteLine(item);
            //}


            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            //Q9.Get all products from the "Beverages" category, sorted by
            //UnitsInStock descending. Print name and stock.

            //var info = Source.ProductList.Where(p => p.Category.Equals("Beverages", StringComparison.OrdinalIgnoreCase)).OrderByDescending(x=>x.UnitsInStock);

            //foreach (var item in info)
            //{
            //    Console.WriteLine($"{item.ProductName}   {item.UnitsInStock}");
            //}



            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            /*Q10 10. Using QUERY SYNTAX with a compound from clause, list
            all orders placed in 1997 or later showing CustomerID and
            OrderDate.*/


            //var res = Source.CustomerList.SelectMany(p => p.Orders.Where(o => o.OrderDate.Year >= 1997), (p, o) => new { p.CustomerName, o.OrderDate }); //methode
            //foreach (var order in res)
            //{
            //    Console.WriteLine(order);
            //}


            //quary

            //var res = from p in Source.CustomerList
            //          from o in p.Orders
            //          where o.OrderDate.Year >= 1997
            //        select new { p.CustomerName,o.OrderDate };

            //foreach (var order in res)
            //{
            //    Console.WriteLine(order);
            //}

            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            //Q11. Show position number alongside ProductName

            //var res = Source.ProductList.Select((p, i) => $" { p.ProductName}   {i}");

            //foreach (var order in res)
            //{
            //    Console.WriteLine(order);
            //}

            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            /*Q12 Sort first by-word length and then by a
            Case -insensitive sort of the words in an array.*/

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRrY" };

            //var fillter = Arr.OrderBy(x => x.Length).ThenBy(x => x, StringComparer.OrdinalIgnoreCase);

            //foreach (var order in fillter)
            //{
            //    Console.WriteLine(order);
            //}

            //---------------------------------------------------------------------------
            //---------------------------------------------------------------------------


            /*Q13 Create a list of all digits in the array whose second
             letter is 'i' that is reversed from the order in the
            original array.*/


            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var res= Arr.Where(x => x[1]=='i').Reverse().ToList();

            //foreach (var order in res)
            //{
            //    Console.WriteLine(order);
            //}
        }


    }
}
