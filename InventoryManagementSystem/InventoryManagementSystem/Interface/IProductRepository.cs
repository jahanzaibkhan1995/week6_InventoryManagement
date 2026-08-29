using System;
using System.Collections.Generic;
using System.Text;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Interface
{
    public interface IProductRepository
    {
        void Add(Product product);
        void Remove(int id);
        Product? GetById(int id);
        List<Product> GetAll();
    }
}
