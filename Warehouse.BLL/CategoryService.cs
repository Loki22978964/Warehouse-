using System;
using System.Collections.Generic;
using System.Linq;
using Warehouse.BLL.Exceptions;
using Warehouse.BLL.Models;
using Warehouse.DAL.Interfaces;

namespace Warehouse.BLL
{
    public class CategoryService
    {
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Product> _productRepository;

        public CategoryService(IRepository<Category> categoryRepository, IRepository<Product> productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }

        private Category GetCategoryOrFail(int categoryId)
        {
            var category = _categoryRepository.GetById(categoryId);
            if (category == null)
            {
                throw new ItemNotFoundException($"Category with Id={categoryId} not found.");
            }
            return category;
        }

        private void ValidateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));
            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ValidationException("The category name cannot be empty.");

            var existing = _categoryRepository.GetAll()
                .FirstOrDefault(c => c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase));

            if (existing != null && existing.Id != category.Id)
            {
                throw new ValidationException("A category with this name already exists.");
            }
        }

        public void AddCategory(Category category)
        {
            ValidateCategory(category);
            _categoryRepository.Create(category);
        }

        public void DeleteCategory(int categoryId)
        {
            GetCategoryOrFail(categoryId);

            bool hasProducts = _productRepository.GetAll().Any(p => p.CategoryId == categoryId);
            if (hasProducts)
            {
                throw new ValidationException("Cannot delete category because it contains products.");
            }

            _categoryRepository.Delete(categoryId);
        }

        public void UpdateCategory(Category category)
        {
            GetCategoryOrFail(category.Id);

            ValidateCategory(category);

            _categoryRepository.Update(category);
        }

        public Category GetCategoryById(int categoryId)
        {
            return GetCategoryOrFail(categoryId);
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _categoryRepository.GetAll();
        }
    }
}