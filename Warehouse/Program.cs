using System;
using Warehouse.BLL;
using Warehouse.BLL.Models;
using Warehouse.DAL;
using Warehouse.PL.Helpers;

namespace Warehouse.PL
{
    internal class Program
    {
        private readonly ProductService _productService;
        private readonly CategoryService _categoryService;
        private readonly SupplierService _supplierService;

        public static void Main(string[] args)
        {
            const string dataFolderPath = @"F:\cursova\Warehouse\for_Warehouse_DAL";

            string productFile = Path.Combine(dataFolderPath, "products.json");
            string categoryFile = Path.Combine(dataFolderPath, "categories.json");
            string supplierFile = Path.Combine(dataFolderPath, "suppliers.json");

            var productRepo = new FileRepository<Product>(productFile);
            var categoryRepo = new FileRepository<Category>(categoryFile);
            var supplierRepo = new FileRepository<Supplier>(supplierFile);

            var productService = new ProductService(productRepo, categoryRepo);
            var categoryService = new CategoryService(categoryRepo, productRepo);
            var supplierService = new SupplierService(supplierRepo);

            Program app = new Program(productService, categoryService, supplierService);

            app.RunMainMenu();
        }

        public Program(ProductService productService, CategoryService categoryService, SupplierService supplierService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _supplierService = supplierService;
        }

        public void RunMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- MAIN MENU ---");
                Console.WriteLine("1. Product Management");
                Console.WriteLine("2. Category Management");
                Console.WriteLine("3. Supplier Management");
                Console.WriteLine("4. Search");
                Console.WriteLine("0. Exit");

                Console.Write("Your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;

                switch (choice)
                {
                    case "1":
                        ProductMenu productMenu = new ProductMenu(_productService, _categoryService);
                        productMenu.Run();
                        break;

                    case "2":
                        CategoryMenu categoryMenu = new CategoryMenu(_categoryService);
                        categoryMenu.Run();
                        break;
                    case "3":
                        SupplierMenu supplierMenu = new SupplierMenu(_supplierService);
                        supplierMenu.Run();
                        break;
                    case "4":
                        SearchMenu searchMenu = new SearchMenu(_productService, _supplierService);
                        searchMenu.Run();
                        break;

                    case "0":
                        return;
                    default:
                        Console.WriteLine("Error: Unknown command. Press Enter.");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}