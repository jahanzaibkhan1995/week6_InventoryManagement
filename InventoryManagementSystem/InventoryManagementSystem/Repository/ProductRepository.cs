using InventoryManagementSystem.Interface;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace InventoryManagementSystem.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> products = new();

        public void Add(Product product)
        {
            products.Add(product);
        }

        public void Remove(int id)
        {
            Product? product = GetById(id);

            if (product != null)
            {
                products.Remove(product);
            }
        }

        public Product? GetById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> GetAll()
        {
            return products;
        }
    }
}
