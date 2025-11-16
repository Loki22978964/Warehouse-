using System;
using System.Collections.Generic;
using System.Linq;
using Warehouse.BLL.Exceptions;
using Warehouse.BLL.Models;
using Warehouse.DAL.Interfaces;

namespace Warehouse.BLL
{
    public class SupplierService
    {
        private readonly IRepository<Supplier> _supplierRepository;

        public SupplierService(IRepository<Supplier> supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }

        private Supplier GetSupplierOrFail(int supplierId)
        {
            var supplier = _supplierRepository.GetById(supplierId);
            if (supplier == null)
            {
                throw new ItemNotFoundException($"Supplier with Id={supplierId} not found.");
            }

            return supplier;
        }

        private void ValidateSupplier(Supplier supplier)
        {
            if (supplier == null)
            {
                throw new ArgumentNullException(nameof(supplier));
            }

            if (string.IsNullOrWhiteSpace(supplier.FirstName))
            {
                throw new ValidationException("The supplier's first name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(supplier.LastName))
            {
                throw new ValidationException("The supplier's last name cannot be empty.");
            }
        }

        public void AddSupplier(Supplier supplier)
        {
            ValidateSupplier(supplier);
            _supplierRepository.Create(supplier);
        }

        public void DeleteSupplier(int supplierId)
        {
            GetSupplierOrFail(supplierId);
            _supplierRepository.Delete(supplierId);
        }

        public void UpdateSupplier(Supplier supplier)
        {
            GetSupplierOrFail(supplier.Id);
            ValidateSupplier(supplier);
            _supplierRepository.Update(supplier);
        }

        public Supplier GetSupplierById(int supplierId) => GetSupplierOrFail(supplierId);

        public IEnumerable<Supplier> GetAllSuppliers() => _supplierRepository.GetAll();

        public IEnumerable<Supplier> GetAllSuppliersSortedByFirstName(bool ascending = true)
        {
            var suppliers = _supplierRepository.GetAll();
            return ascending
                ? suppliers.OrderBy(s => s.FirstName)
                : suppliers.OrderByDescending(s => s.FirstName);
        }

        public IEnumerable<Supplier> GetAllSuppliersSortedByLastName(bool ascending = true)
        {
            var suppliers = _supplierRepository.GetAll();
            return ascending
                ? suppliers.OrderBy(s => s.LastName)
                : suppliers.OrderByDescending(s => s.LastName);
        }

        public IEnumerable<Supplier> SearchSuppliers(string keyword)
        {
            var suppliers = _supplierRepository.GetAll();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return suppliers;
            }

            var lowerKeyword = keyword.ToLowerInvariant();
            return suppliers.Where(s =>
                (!string.IsNullOrEmpty(s.FirstName) && s.FirstName.ToLowerInvariant().Contains(lowerKeyword)) ||
                (!string.IsNullOrEmpty(s.LastName) && s.LastName.ToLowerInvariant().Contains(lowerKeyword)));
        }
    }
}

