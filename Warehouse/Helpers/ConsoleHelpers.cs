using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.BLL.Models;

namespace Warehouse.PL.Helpers
{
    internal static class ConsoleHelpers
    {
        public static void PrintProductList(IEnumerable<Product> products)
        {
            if (!products.Any())
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (var p in products)
            {
                Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Brand: {p.Brand}, Price: {p.Price:C}, Quantity: {p.Quantity}");
            }
        }

        public static void PrintSupplierList(IEnumerable<Supplier> suppliers)
        {
            if (!suppliers.Any())
            {
                Console.WriteLine("Supplier list is empty.");
                return;
            }

            foreach (var s in suppliers)
            {
                Console.WriteLine($"ID: {s.Id}, First Name: {s.FirstName}, Last Name: {s.LastName}");
            }
        }

        public static string ReadNonEmptyString(string prompt)
        {
            string input;
            do
            {
                Console.Write(prompt);
                input = Console.ReadLine() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Error: Input cannot be empty.");
                }
            } while (string.IsNullOrWhiteSpace(input));
            return input;
        }

        public static int ReadPositiveIntWithDefault(string prompt, int defaultValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(input))
                {
                    return defaultValue;
                }

                if (int.TryParse(input, out int number) && number >= 0)
                {
                    return number;
                }
                Console.WriteLine("Error: Please enter a valid positive number (or 0).");
            }
        }

        public static int ReadPositiveInt(string prompt)
        {
            int number;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out number) && number >= 0)
                {
                    return number;
                }
                Console.WriteLine("Error: Please enter a valid positive number (or 0).");
            }
        }

        public static decimal ReadPositiveDecimalWithDefault(string prompt, decimal defaultValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(input))
                {
                    return defaultValue;
                }

                if (decimal.TryParse(input, out decimal number) && number >= 0)
                {
                    return number;
                }
                Console.WriteLine("Error: Please enter a valid positive number (e.g., 150.99).");
            }
        }

        public static decimal ReadPositiveDecimal(string prompt)
        {
            decimal number;
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out number) && number >= 0)
                {
                    return number;
                }
                Console.WriteLine("Error: Please enter a valid positive number (e.g., 150.99).");
            }
        }

        public static string ReadStringWithDefault(string prompt, string defaultValue)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;
            return string.IsNullOrWhiteSpace(input) ? defaultValue : input;
        }
    }
}
