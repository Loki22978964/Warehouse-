using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using Warehouse.BLL;
using Warehouse.BLL.Exceptions;
using Warehouse.BLL.Models;
using Warehouse.DAL.Interfaces;

namespace Warehouse.Tests
{
    [TestClass]
    public class ProductServiceTests
    {
        private Mock<IRepository<Product>> _mockProductRepo = null!;
        private Mock<IRepository<Category>> _mockCategoryRepo = null!;
        private ProductService _productService = null!;

        [TestInitialize]
        public void Setup()
        {
            _mockProductRepo = new Mock<IRepository<Product>>();
            _mockCategoryRepo = new Mock<IRepository<Category>>();

            _mockCategoryRepo.Setup(repo => repo.GetById(1))
                             .Returns(new Category { Id = 1, Name = "Test Category" });

            _productService = new ProductService(_mockProductRepo.Object, _mockCategoryRepo.Object);
        }

        [TestMethod]
        public void AddProduct_WithValidData_ShouldCallCreate()
        {
            var validProduct = new Product
            {
                Name = "Test Product",
                Price = 100,
                Quantity = 10,
                CategoryId = 1
            };

            _productService.AddProduct(validProduct);

            _mockProductRepo.Verify(repo => repo.Create(validProduct), Times.Once());
        }

        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void AddProduct_WithNegativeQuantity_ShouldThrowValidationException()
        {
            var invalidProduct = new Product
            {
                Name = "Negative Product",
                Price = 100,
                Quantity = -5,
                CategoryId = 1
            };

            _productService.AddProduct(invalidProduct);
        }

        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void AddProduct_WithNonExistentCategory_ShouldThrowValidationException()
        {
            var invalidProduct = new Product
            {
                Name = "Orphan Product",
                Price = 100,
                Quantity = 10,
                CategoryId = 99
            };

            _productService.AddProduct(invalidProduct);
        }

        [TestMethod]
        public void DeleteProduct_WithExistingId_ShouldCallDelete()
        {
            int existingId = 5;
            _mockProductRepo.Setup(repo => repo.GetById(existingId))
                            .Returns(new Product { Id = existingId, CategoryId = 1 });

            _productService.DeleteProduct(existingId);

            _mockProductRepo.Verify(repo => repo.Delete(existingId), Times.Once());
        }

        [TestMethod]
        [ExpectedException(typeof(ItemNotFoundException))]
        public void DeleteProduct_WithNonExistentId_ShouldThrowItemNotFoundException()
        {
            int nonExistentId = 99;
            _mockProductRepo.Setup(repo => repo.GetById(nonExistentId))
                            .Returns((Product?)null);

            _productService.DeleteProduct(nonExistentId);
        }

        [TestMethod]
        [ExpectedException(typeof(ValidationException))]
        public void UpdateProductQuantity_WithNegativeQuantity_ShouldThrowValidationException()
        {
            _productService.UpdateProductQuantity(1, -10);
        }

        [TestMethod]
        public void GetAllProductsSortedByPrice_ShouldReturnSortedList()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Price = 100 },
                new Product { Id = 2, Price = 50 },
                new Product { Id = 3, Price = 150 }
            };
            _mockProductRepo.Setup(repo => repo.GetAll()).Returns(products);

            var sortedList = _productService.GetAllProductsSortedByPrice(true).ToList();

            Assert.AreEqual(3, sortedList.Count);
            Assert.AreEqual(50, sortedList[0].Price);
            Assert.AreEqual(100, sortedList[1].Price);
            Assert.AreEqual(150, sortedList[2].Price);
        }
    }
}