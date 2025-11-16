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
    internal class SupplierMenu
    {
        private readonly SupplierService _supplierService;

        public SupplierMenu(SupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- Supplier Management ---");
                Console.WriteLine("1. Add Supplier (FR 3.1)");
                Console.WriteLine("2. Delete Supplier (FR 3.2)");
                Console.WriteLine("3. Update Supplier (FR 3.3)");
                Console.WriteLine("4. View Supplier by ID (FR 3.4)");
                Console.WriteLine("5. View All Suppliers (FR 3.5)");
                Console.WriteLine("6. Sort by First Name (FR 3.5.1)");
                Console.WriteLine("7. Sort by Last Name (FR 3.5.2)");
                Console.WriteLine("0. Return to Main Menu");

                Console.Write("Your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (choice)
                    {
                        case "1": HandleAddSupplier(); break;
                        case "2": HandleDeleteSupplier(); break;
                        case "3": HandleUpdateSupplier(); break;
                        case "4": HandleViewSupplierById(); break;
                        case "5": HandleViewAllSuppliers(); break;
                        case "6": HandleSortSuppliersByName(); break;
                        case "7": HandleSortSuppliersByLastName(); break;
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

        private void HandleAddSupplier()
        {
            Console.WriteLine("--- Add New Supplier (FR 3.1) ---");
            string firstName = ConsoleHelpers.ReadNonEmptyString("Enter first name: ");
            string lastName = ConsoleHelpers.ReadNonEmptyString("Enter last name: ");
            var newSupplier = new Supplier { FirstName = firstName, LastName = lastName };
            _supplierService.AddSupplier(newSupplier);
            Console.WriteLine(">> Supplier successfully added!");
        }

        private void HandleDeleteSupplier()
        {
            Console.WriteLine("--- Delete Supplier (FR 3.2) ---");
            int id = ConsoleHelpers.ReadPositiveInt("Enter supplier ID to delete: ");
            _supplierService.DeleteSupplier(id);
            Console.WriteLine(">> Supplier successfully deleted!");
        }

        private void HandleUpdateSupplier()
        {
            Console.WriteLine("--- Update Supplier (FR 3.3) ---");
            int id = ConsoleHelpers.ReadPositiveInt("Enter supplier ID to update: ");
            var existing = _supplierService.GetSupplierById(id);

            string newFirstName = ConsoleHelpers.ReadStringWithDefault($"Enter new first name [{existing.FirstName}]: ", existing.FirstName);
            string newLastName = ConsoleHelpers.ReadStringWithDefault($"Enter new last name [{existing.LastName}]: ", existing.LastName);

            var updatedSupplier = new Supplier { Id = id, FirstName = newFirstName, LastName = newLastName };
            _supplierService.UpdateSupplier(updatedSupplier);
            Console.WriteLine(">> Supplier data successfully updated!");
        }

        private void HandleViewSupplierById()
        {
            Console.WriteLine("--- View Supplier by ID (FR 3.4) ---");
            int id = ConsoleHelpers.ReadPositiveInt("Enter supplier ID: ");
            var supplier = _supplierService.GetSupplierById(id);
            ConsoleHelpers.PrintSupplierList(new List<Supplier> { supplier });
        }

        private void HandleViewAllSuppliers()
        {
            Console.WriteLine("--- All Suppliers List (FR 3.5) ---");
            var suppliers = _supplierService.GetAllSuppliers();
            ConsoleHelpers.PrintSupplierList(suppliers);
        }

        private void HandleSortSuppliersByName()
        {
            bool ascending = ConsoleHelpers.ReadNonEmptyString("1. Asc | 2. Desc: ") == "1";
            var suppliers = _supplierService.GetAllSuppliersSortedByFirstName(ascending);
            ConsoleHelpers.PrintSupplierList(suppliers);
        }

        private void HandleSortSuppliersByLastName()
        {
            bool ascending = ConsoleHelpers.ReadNonEmptyString("1. Asc | 2. Desc: ") == "1";
            var suppliers = _supplierService.GetAllSuppliersSortedByLastName(ascending);
            ConsoleHelpers.PrintSupplierList(suppliers);
        }
    }
}
