using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.BLL;
using Warehouse.BLL.Exceptions;
using Warehouse.BLL.Models;

namespace Warehouse.PL.Helpers
{
    internal class CategoryMenu
    {
        private readonly CategoryService _categoryService;

        public CategoryMenu(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Category Management ---");
                Console.WriteLine("1. Add Category (FR 1.1)");
                Console.WriteLine("2. Delete Category (FR 1.2)");
                Console.WriteLine("3. Update Category (FR 1.3)");
                Console.WriteLine("4. View Category by ID (FR 1.4)");
                Console.WriteLine("5. View All Categories (FR 1.5)");
                Console.WriteLine("0. Return to Main Menu");

                Console.Write("Your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (choice)
                    {
                        case "1": HandleAddCategory(); break;
                        case "2": HandleDeleteCategory(); break;
                        case "3": HandleUpdateCategory(); break;
                        case "4": HandleViewCategoryById(); break;
                        case "5": HandleViewAllCategories(); break;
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

        private void HandleAddCategory()
        {
            Console.WriteLine("--- Add New Category ---");
            string name = ConsoleHelpers.ReadNonEmptyString("Enter category name: ");
            var newCategory = new Category { Name = name };
            _categoryService.AddCategory(newCategory);
            Console.WriteLine(">> Category successfully added!");
        }

        private void HandleDeleteCategory()
        {
            Console.WriteLine("--- Delete Category ---");
            int categoryId = ConsoleHelpers.ReadPositiveInt("Enter category ID to delete: ");
            _categoryService.DeleteCategory(categoryId);
            Console.WriteLine(">> Category successfully deleted!");
        }

        private void HandleUpdateCategory()
        {
            Console.WriteLine("--- Update Category ---");
            int categoryId = ConsoleHelpers.ReadPositiveInt("Enter category ID to update: ");
            var existingCategory = _categoryService.GetCategoryById(categoryId);

            string newName = ConsoleHelpers.ReadStringWithDefault($"Enter new name [{existingCategory.Name}]: ", existingCategory.Name);

            var updatedCategory = new Category { Id = categoryId, Name = newName };
            _categoryService.UpdateCategory(updatedCategory);
            Console.WriteLine(">> Category successfully updated!");
        }

        private void HandleViewCategoryById()
        {
            Console.WriteLine("--- View Category by ID ---");
            int categoryId = ConsoleHelpers.ReadPositiveInt("Enter category ID: ");
            var category = _categoryService.GetCategoryById(categoryId);
            Console.WriteLine($"ID: {category.Id}, Name: {category.Name}");
        }

        private void HandleViewAllCategories()
        {
            Console.WriteLine("--- All Categories List ---");
            var categories = _categoryService.GetAllCategories();
            if (!categories.Any())
            {
                Console.WriteLine("No categories created yet.");
                return;
            }
            foreach (var c in categories)
            {
                Console.WriteLine($"ID: {c.Id}, Name: {c.Name}");
            }
        }
    }
}
