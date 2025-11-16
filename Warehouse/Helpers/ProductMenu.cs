using System;
using System.Collections.Generic;
using System.Linq;
using Warehouse.BLL;
using Warehouse.BLL.Exceptions;
using Warehouse.BLL.Models;

namespace Warehouse.PL.Helpers
{
    internal class ProductMenu
    {
        private readonly ProductService _productService;
        private readonly CategoryService _categoryService;

        public ProductMenu(ProductService productService, CategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Product Management ---");
                Console.WriteLine("1. Add Product (FR 2.1)");
                Console.WriteLine("2. Delete Product (FR 2.2)");
                Console.WriteLine("3. Update Product Data (FR 2.3)");
                Console.WriteLine("4. Update Product Quantity (FR 2.4)");
                Console.WriteLine("5. View Product by ID (FR 2.5)");
                Console.WriteLine("6. View All Products (FR 2.6)");
                Console.WriteLine("7. Sort Products by Name (FR 2.6.1)");
                Console.WriteLine("8. Sort Products by Brand (FR 2.6.2)");
                Console.WriteLine("9. Sort Products by Price (FR 2.6.3)");
                Console.WriteLine("0. Return to Main Menu");

                Console.Write("Your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (choice)
                    {
                        case "1": HandleAddProduct(); break;
                        case "2": HandleDeleteProduct(); break;
                        case "3": HandleUpdateProduct(); break;
                        case "4": HandleUpdateQuantity(); break;
                        case "5": HandleViewProductById(); break;
                        case "6": HandleViewAllProducts(); break;
                        case "7": HandleSortProductsByName(); break;
                        case "8": HandleSortProductsByBrand(); break;
                        case "9": HandleSortProductsByPrice(); break;
                        case "0": return;
                        default: Console.WriteLine("Error: Unknown command."); break;
                    }
                }
                catch (ValidationException ex) { Console.WriteLine($"!! Validation Error: {ex.Message}"); }
                catch (ItemNotFoundException ex) { Console.WriteLine($"!! Error: {ex.Message}"); }
                catch (Exception ex) { Console.WriteLine($"!! An unexpected system error occurred: {ex.Message}"); }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }

        private void HandleAddProduct()
        {
            Console.WriteLine("--- Add New Product ---");

            ShowAvailableCategories();

            string name = ConsoleHelpers.ReadNonEmptyString("Enter product name: ");
            string brand = ConsoleHelpers.ReadNonEmptyString("Enter brand: ");
            decimal price = ConsoleHelpers.ReadPositiveDecimal("Enter price: ");
            int quantity = ConsoleHelpers.ReadPositiveInt("Enter quantity in stock: ");
            int categoryId = ReadValidCategoryId("Enter category ID: ");

            var newProduct = new Product
            {
                Name = name,
                Brand = brand,
                Price = price,
                Quantity = quantity,
                CategoryId = categoryId
            };
            _productService.AddProduct(newProduct);
            Console.WriteLine(">> Product successfully added!");
        }

        private void HandleDeleteProduct()
        {
            Console.WriteLine("--- Delete Product (FR 2.2) ---");
            int productId = ConsoleHelpers.ReadPositiveInt("Enter product ID to delete: ");
            _productService.DeleteProduct(productId);
            Console.WriteLine(">> Product successfully deleted!");
        }

        private void HandleUpdateProduct()
        {
            Console.WriteLine("--- Update Product (FR 2.3) ---");

            int productId = ConsoleHelpers.ReadPositiveInt("Enter product ID to update: ");
            var existingProduct = _productService.GetProductById(productId);

            Console.WriteLine($"Enter new values (press Enter to keep current):");

            ShowAvailableCategories();

            string name = ConsoleHelpers.ReadStringWithDefault($"Name [{existingProduct.Name}]: ", existingProduct.Name);
            string brand = ConsoleHelpers.ReadStringWithDefault($"Brand [{existingProduct.Brand}]: ", existingProduct.Brand);
            decimal price = ConsoleHelpers.ReadPositiveDecimalWithDefault($"Price [{existingProduct.Price:C}]: ", existingProduct.Price);
            int quantity = ConsoleHelpers.ReadPositiveIntWithDefault($"Quantity [{existingProduct.Quantity}]: ", existingProduct.Quantity);
            
            int defaultCategoryId = existingProduct.CategoryId;
            bool categoryExists = _categoryService.GetAllCategories().Any(c => c.Id == defaultCategoryId);
            if (!categoryExists)
            {
                Console.WriteLine($"Warning: Current category ID {defaultCategoryId} does not exist. Please select a valid category.");
                defaultCategoryId = ReadValidCategoryId($"Category ID: ");
            }
            else
            {
                defaultCategoryId = ReadValidCategoryIdWithDefault($"Category ID [{existingProduct.CategoryId}]: ", existingProduct.CategoryId);
            }

            var updatedProduct = new Product
            {
                Id = productId,
                Name = name,
                Brand = brand,
                Price = price,
                Quantity = quantity,
                CategoryId = defaultCategoryId
            };

            _productService.UpdateProduct(updatedProduct);
            Console.WriteLine(">> Product successfully updated!");
        }

        private void HandleUpdateQuantity()
        {
            Console.WriteLine("--- Update Product Quantity (FR 2.4) ---");
            int productId = ConsoleHelpers.ReadPositiveInt("Enter product ID: ");
            int newQuantity = ConsoleHelpers.ReadPositiveInt("Enter new quantity: ");
            _productService.UpdateProductQuantity(productId, newQuantity);
            Console.WriteLine(">> Quantity successfully updated!");
        }

        private void HandleViewProductById()
        {
            Console.WriteLine("--- View Product by ID (FR 2.5) ---");
            int productId = ConsoleHelpers.ReadPositiveInt("Enter product ID: ");
            var product = _productService.GetProductById(productId);
            ConsoleHelpers.PrintProductList(new List<Product> { product });
        }

        private void HandleViewAllProducts()
        {
            Console.WriteLine("--- All Products List (FR 2.6) ---");
            var products = _productService.GetAllProducts();
            ConsoleHelpers.PrintProductList(products);
        }

        private void HandleSortProductsByName()
        {
            bool ascending = ConsoleHelpers.ReadNonEmptyString("1. Asc | 2. Desc: ") == "1";
            var products = _productService.GetAllProductsSortedByName(ascending);
            ConsoleHelpers.PrintProductList(products);
        }

        private void HandleSortProductsByBrand()
        {
            bool ascending = ConsoleHelpers.ReadNonEmptyString("1. Asc | 2. Desc: ") == "1";
            var products = _productService.GetAllProductsSortedByBrand(ascending);
            ConsoleHelpers.PrintProductList(products);
        }

        private void HandleSortProductsByPrice()
        {
            bool ascending = ConsoleHelpers.ReadNonEmptyString("1. Asc | 2. Desc: ") == "1";
            var products = _productService.GetAllProductsSortedByPrice(ascending);
            ConsoleHelpers.PrintProductList(products);
        }

        private void ShowAvailableCategories()
        {
            var categories = _categoryService.GetAllCategories();
            if (categories.Any())
            {
                Console.WriteLine("\nAvailable categories:");
                foreach (var category in categories)
                {
                    Console.WriteLine($"  ID: {category.Id}, Name: {category.Name}");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("\nWarning: No categories available. Please create a category first.\n");
            }
        }

        private int ReadValidCategoryId(string prompt)
        {
            while (true)
            {
                int categoryId = ConsoleHelpers.ReadPositiveInt(prompt);
                bool categoryExists = _categoryService.GetAllCategories().Any(c => c.Id == categoryId);
                if (categoryExists)
                {
                    return categoryId;
                }
                Console.WriteLine($"Error: Category with ID {categoryId} does not exist. Please enter a valid category ID.");
            }
        }

        private int ReadValidCategoryIdWithDefault(string prompt, int defaultValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(input))
                {
                    bool categoryExists = _categoryService.GetAllCategories().Any(c => c.Id == defaultValue);
                    if (categoryExists)
                    {
                        return defaultValue;
                    }
                    Console.WriteLine($"Error: Default category ID {defaultValue} does not exist. Please enter a valid category ID.");
                    continue;
                }

                if (int.TryParse(input, out int categoryId) && categoryId >= 0)
                {
                    bool categoryExists = _categoryService.GetAllCategories().Any(c => c.Id == categoryId);
                    if (categoryExists)
                    {
                        return categoryId;
                    }
                    Console.WriteLine($"Error: Category with ID {categoryId} does not exist. Please enter a valid category ID.");
                }
                else
                {
                    Console.WriteLine("Error: Please enter a valid positive number (or 0).");
                }
            }
        }
    }
}