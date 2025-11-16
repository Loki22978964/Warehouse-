using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.BLL;

namespace Warehouse.PL.Helpers
{
    internal class SearchMenu
    {
        private readonly ProductService _productService;
        private readonly SupplierService _supplierService;

        public SearchMenu(ProductService productService, SupplierService supplierService)
        {
            _productService = productService;
            _supplierService = supplierService;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Search ---");
                Console.WriteLine("1. Search Products (FR 4.1)");
                Console.WriteLine("2. Search Suppliers (FR 4.2)");
                Console.WriteLine("0. Return to Main Menu");

                Console.Write("Your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (choice)
                    {
                        case "1": HandleSearchProducts(); break;
                        case "2": HandleSearchSuppliers(); break;
                        case "0": return;
                        default: Console.WriteLine("Error: Unknown command."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"!! An unexpected system error occurred: {ex.Message}");
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }

        private void HandleSearchProducts()
        {
            Console.WriteLine("--- Search Products (FR 4.1) ---");
            string keyword = ConsoleHelpers.ReadNonEmptyString("Enter keyword (for Name or Brand): ");
            var products = _productService.SearchProducts(keyword);
            Console.WriteLine($"--- Search results for '{keyword}' ---");
            ConsoleHelpers.PrintProductList(products);
        }

        private void HandleSearchSuppliers()
        {
            Console.WriteLine("--- Search Suppliers (FR 4.2) ---");
            string keyword = ConsoleHelpers.ReadNonEmptyString("Enter keyword (for First Name or Last Name): ");
            var suppliers = _supplierService.SearchSuppliers(keyword);
            Console.WriteLine($"--- Search results for '{keyword}' ---");
            ConsoleHelpers.PrintSupplierList(suppliers);
        }
    }
}
