using System;
using System.Collections.Generic;
using System.Linq;
using Warehouse.BLL.Exceptions;
using Warehouse.BLL.Models;
using Warehouse.DAL.Interfaces;

namespace Warehouse.BLL
{
    public class ProductService
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Category> _categoryRepository;

        public ProductService(IRepository<Product> productRepository, IRepository<Category> categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        private void ValidateProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ValidationException("The product name cannot be empty.");
            if (product.Price < 0)
                throw new ValidationException("The price of a product cannot be negative.");
            if (product.Quantity < 0)
                throw new ValidationException("The quantity of the product cannot be negative.");

            var categoryExists = _categoryRepository.GetById(product.CategoryId) != null;
            if (!categoryExists)
            {
                throw new ValidationException($"Category with Id={product.CategoryId} does not exist.");
            }
        }

        private Product GetProductOrFail(int productId)
        {
            var product = _productRepository.GetById(productId);
            if (product == null)
            {
                throw new ItemNotFoundException($"Product with Id={productId} not found.");
            }
            return product;
        }

        public void AddProduct(Product product)
        {
            ValidateProduct(product);
            _productRepository.Create(product);
        }

        public void DeleteProduct(int productId)
        {
            GetProductOrFail(productId); 
            _productRepository.Delete(productId);
        }

        public void UpdateProduct(Product product)
        {
            GetProductOrFail(product.Id); 
            ValidateProduct(product);
            _productRepository.Update(product);
        }

        public void UpdateProductQuantity(int productId, int newQuantity)
        {
            if (newQuantity < 0)
            {
                throw new ValidationException("The quantity of the product cannot be negative.");
            }
            var product = GetProductOrFail(productId);
            product.Quantity = newQuantity;
            _productRepository.Update(product);
        }

        public Product GetProductById(int productId)
        {
            return GetProductOrFail(productId);
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _productRepository.GetAll();
        }

        public IEnumerable<Product> GetAllProductsSortedByName(bool ascending = true)
        {
            var products = _productRepository.GetAll();
            return ascending ? products.OrderBy(p => p.Name) : products.OrderByDescending(p => p.Name);
        }

        public IEnumerable<Product> GetAllProductsSortedByBrand(bool ascending = true)
        {
            var products = _productRepository.GetAll();
            return ascending ? products.OrderBy(p => p.Brand) : products.OrderByDescending(p => p.Brand);
        }

        public IEnumerable<Product> GetAllProductsSortedByPrice(bool ascending = true)
        {
            var products = _productRepository.GetAll();
            return ascending ? products.OrderBy(p => p.Price) : products.OrderByDescending(p => p.Price);
        }

        public IEnumerable<Product> SearchProducts(string keyword)
        {
            var allProducts = _productRepository.GetAll();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return allProducts; 
            }
            string lowerKeyword = keyword.ToLower();
            return allProducts.Where(p =>
                (p.Name != null && p.Name.ToLower().Contains(lowerKeyword)) ||
                (p.Brand != null && p.Brand.ToLower().Contains(lowerKeyword))
            );
        }
    }
}