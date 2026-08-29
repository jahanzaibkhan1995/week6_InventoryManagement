using InventoryManagementSystem.Interface;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryManagementSystem.Services
{
    public class InventoryService
    {
        private readonly IProductRepository repository;


        public InventoryService(IProductRepository repository)
        {
            this.repository = repository;
        }
        public void AddProduct(Product product)
        {
            Product? products = repository.GetById(product.Id);
            if (products == null)
            {
                repository.Add(product);
            }
            else
            {
                Console.WriteLine($"The {product.Name} is already present");
            }
        }
        public List<Product> GetAllProduct()
        {
            return repository.GetAll();
        }
        public void RemoveProduct(int id)
        {
           Product? product = repository.GetById(id);
         
            if (product == null)
            {
                repository.Remove(id);
                Console.WriteLine("Product remove Succesfully");
            }
            else
            {
                Console.WriteLine($"This Product {id} is not in inventory ");
            }
        }
        public Product? FindProduct(int id)
        {
            return repository.GetById(id);
        }
        public bool AddStock(int productid, int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("Given quantity is not valid please enter positive number");
                return false;

            }
            Product? product=FindProduct(productid);
            if (product == null)
            {
                Console.WriteLine("This id prodcut is not in inventory");
                return false;
            }
            product.Quantity += quantity;
            return true;
        }
        public bool RemoveStock(int productid, int quantity) 
        {
            if (quantity <= 0)
            {
                Console.WriteLine("You quantity is less than zero ");
                return false;
            }
            Product? product = FindProduct(productid);
            if(product == null)
            {
                Console.WriteLine("product is not in the Invnetory list");
                return false;
            }
            if(product.Quantity < quantity)
            {
                Console.WriteLine("your remove quantity is more than quantity available in this inventory");
                return false;
            }
            product.Quantity -= quantity;
            return true;
        }
        public List<Product> GetLowStockProducts()
        {
            List<Product> products = GetAllProduct();

            return products.Where(p => p.Quantity <= p.MinimumStock).ToList();
        }
    }

}
