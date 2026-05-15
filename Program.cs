using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Core;

namespace ConsoleUI
{
    class Program
    {
        static void ModifyPrice(Price p)
        {
            p.Amount = 9999;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА 2 ===\n");

            // 🔹 STRUCT
            Price price = new Price(100, "UAH");
            ModifyPrice(price);

            Console.WriteLine("ТЕСТ STRUCT:");
            Console.WriteLine($"Ціна після методу: {price.Amount} (не змінилась)\n");

            // 🔹 BOXING / UNBOXING
            object obj = 5;

            Stopwatch sw = new Stopwatch();

            // ArrayList
            sw.Start();

            ArrayList arrayList = new ArrayList();

            for (int i = 0; i < 1_000_000; i++)
            {
                arrayList.Add(i);
            }

            sw.Stop();

            long arrayListTime = sw.ElapsedMilliseconds;

            // List<int>
            sw.Restart();

            List<int> list = new List<int>();

            for (int i = 0; i < 1_000_000; i++)
            {
                list.Add(i);
            }

            sw.Stop();

            long listTime = sw.ElapsedMilliseconds;

            Console.WriteLine("ТЕСТ BOXING/UNBOXING:");
            Console.WriteLine($"ArrayList: {arrayListTime} мс");
            Console.WriteLine($"List<int>: {listTime} мс\n");

            // 🔹 СПИСОК КНИГ
            List<Book> books = new List<Book>
            {
                new Book("Кобзар", 1840, 150, true),
                new Book("Лісова пісня", 1911, 320, true),
                new Book("Тигролови", 1944, 500, false),
                new Book("Місто", 1928, 270, true),
                new Book("Енеїда", 1798, 700, true),
                new Book("Чорна рада", 1857, 450, false),
                new Book("Захар Беркут", 1883, 380, true),
                new Book("Кайдашева сім’я", 1879, 220, true),
                new Book("Інтернат", 2017, 600, false),
                new Book("Фелікс Австрія", 2014, 410, true)
            };

            // 🔹 WHERE
            var expensiveBooks = books.Where(b => b.Price > 300);

            Console.WriteLine("ФІЛЬТРАЦІЯ (ціна > 300):");
            Console.WriteLine("--------------------------------");

            foreach (var b in expensiveBooks)
            {
                Console.WriteLine($"{b.Title,-20} | {b.Price,5}");
            }

            Console.WriteLine();

            // 🔹 ORDER BY
            var sortedBooks = books
                .OrderBy(b => b.Year)
                .ThenBy(b => b.Price);

            Console.WriteLine("СОРТУВАННЯ (рік, ціна):");
            Console.WriteLine("------------------------------------------------");

            foreach (var b in sortedBooks)
            {
                Console.WriteLine($"{b.Title,-20} | {b.Year} | {b.Price}");
            }

            Console.WriteLine();

            // 🔹 SELECT
            var titles = books.Select(b => b.Title);

            Console.WriteLine("ТІЛЬКИ НАЗВИ КНИГ:");
            Console.WriteLine("--------------------------");

            foreach (var t in titles)
            {
                Console.WriteLine(t);
            }

            Console.WriteLine();

            // 🔹 FIRST OR DEFAULT
            var foundBook = books.FirstOrDefault(b => b.Title == "Тигролови");

            Console.WriteLine("ПОШУК КНИГИ:");
            Console.WriteLine("----------------");

            if (foundBook != null)
            {
                Console.WriteLine(foundBook.GetInfo());
            }
            else
            {
                Console.WriteLine("Книгу не знайдено");
            }

            Console.WriteLine("\nНатисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}