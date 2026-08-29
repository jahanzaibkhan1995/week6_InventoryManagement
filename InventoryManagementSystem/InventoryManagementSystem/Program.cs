using InventoryManagementSystem.Interface;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Repository;
using InventoryManagementSystem.Services;
using System.Net.NetworkInformation;
namespace InventoryManagementSystem
{
    public class Program
    {
        public static IProductRepository repository ;
        public static InventoryService service; 
        /// <summary>
        /// This Enum is used to select different menu item 
        /// </summary>
        enum MenuItem
        {
            Exit = 0,
            Add_Product,
            Remove_Product,
            Show_All_Products,
            Search_Product,
            Add_Stock,
            Remove_Stock,
            Show_Low_Stock,
        }
        public static bool IsRunning = true;
        /// <summary>
        /// This is Main method to initaite form this program 
        /// </summary>
        public static void Main()
        {
             repository = new ProductRepository();
             service = new InventoryService(repository);
             AddInitialProducts();
            while (IsRunning)
            {
                ShowMenuList();
                SelectChoice();
            }

        }
        /// <summary>
        /// This method is show all the menu in the item 
        /// </summary>
        public static void ShowMenuList()
        {
            Console.WriteLine("================ INVENTORY SYSTEM ================");
            Console.WriteLine("1. ADD PRODUCT");
            Console.WriteLine("2. REMOVE PRODUCT");
            Console.WriteLine("3. SHOW ALL PRODUCT");
            Console.WriteLine("4. SEARCH PRODUCT");
            Console.WriteLine("5. ADD STOCK");
            Console.WriteLine("6. REMOVE STOCK");
            Console.WriteLine("7. SHOW LOW STOCK");
            Console.WriteLine("0. EXIT");
        }
        /// <summary>
        /// This Method to select the Menu item and call method that need to implemented 
        /// </summary>
        public static void SelectChoice()
        {
            int choice = 0;
            Console.Write("Enter Your Choice:");
            choice = Convert.ToInt16(Console.ReadLine());
            switch (choice)
            {
                case (int)MenuItem.Add_Product:
                    Console.WriteLine("--------Adding Products--------");
                    AddProduct();
                    break;
                case (int)MenuItem.Remove_Product:
                    Console.WriteLine("Removing Products");
                    RemoveProduct();
                    break;
                case (int)MenuItem.Show_All_Products:
                    Console.WriteLine("********Show all Products*******");
                    ShowAllProduct();
                    break;
                case (int)MenuItem.Search_Product:
                    Console.WriteLine("********Searching Products******");
                    SearchProduct();
                    break;
                case (int)MenuItem.Add_Stock:
                    Console.WriteLine("Adding Stock");
                    AddStock();
                    break;
                case (int)MenuItem.Remove_Stock:
                    Console.WriteLine("Removing Stock");
                    RemoveStock();
                    break;
                case (int)MenuItem.Show_Low_Stock:
                    Console.WriteLine("**********Show Low Stock********");
                    ShowAllLowStockProduct();
                    break;
                case (int)MenuItem.Exit:
                    Console.WriteLine("Exit");
                    IsRunning = false;
                    break;
            }
        }
        /// <summary>
        /// Add Method that call Add product method repository
        /// </summary>
        public static void AddProduct()
        {
            Console.Write("Enter Product ID:");
            int id = Convert.ToInt16(Console.ReadLine());

            Console.Write("Enter Product Name :");
            string name = Console.ReadLine();

            Console.Write("Enter Product Price:");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter Product Quantity:");
            int quantity = Convert.ToInt16(Console.ReadLine());

            Console.Write("Enter Product Minimum Stock:");
            int minimumstock = Convert.ToInt16(Console.ReadLine());
            Product product = new Product
            {
                Id = id,
                Name = name,
                Price = price,
                Quantity = quantity,
                MinimumStock = minimumstock
            };
            service.AddProduct(product);
        }
        /// <summary>
        /// This Method that call show all product method repository
        /// </summary>
        public static void ShowAllProduct()
        {
            var product = service.GetAllProduct();

            if (product.Count == 0)
            {
                Console.WriteLine("Inventory is empty");
                return;
            }
            foreach (Product item in product) 
            {
                Console.WriteLine("--------------------");
                Console.WriteLine($"Name:{item.Name}");
                Console.WriteLine($"ID:{item.Id}");
                Console.WriteLine($"Price:{item.Price}");
                Console.WriteLine($"Quantity:{item.Quantity}");
                Console.WriteLine($"Minmum Stock:{item.MinimumStock}");
            }
            Console.WriteLine("***************************");
        }
        /// <summary>
        /// This Method that call Show all Low Stock product method repository
        /// </summary>
        public static void ShowAllLowStockProduct()
        {
            var product = service.GetLowStockProducts();
            if (product.Count == 0)
            {
                Console.WriteLine("There is no Low Stock Prodcut in the inventory");
                return;
            }
            foreach (Product item in product)
            {
                Console.WriteLine("--------------------");
                Console.WriteLine($"Name:{item.Name}");
                Console.WriteLine($"Quantity:{item.Quantity}");
            }
            Console.WriteLine("***************************");
        }
        /// <summary>
        /// This Method that call Remove Product method from reposiptory
        /// </summary>
        public static void RemoveProduct()
        {
            Console.Write("Enter you Id of remove product:");
            int _id = Convert.ToInt32(Console.ReadLine());     
            service.RemoveProduct( _id );        
        }
        /// <summary>
        /// This Method that call search product method from repositpory
        /// </summary>
        public static void SearchProduct()
        {
            Console.Write("Enter ID your need seacrh in Inventory");
            int id = Convert.ToInt32(Console.ReadLine());
            var product = service.FindProduct(id);
            if (product == null)
            {
                Console.WriteLine("This product is not in inventory");
                return;
            }

            Console.WriteLine("***************************");
            Console.WriteLine($"ID:{product.Id}");
            Console.WriteLine($"Name:{product.Name}");
            Console.WriteLine($"Quantity:{product.Quantity}");
            Console.WriteLine("***************************");
        }
        /// <summary>
        /// This Method that call Add stock method from repository
        /// </summary>
        public static void AddStock()
        {
            Console.Write("Enter Product ID:");
            int id = Convert.ToInt16(Console.ReadLine());

            Console.Write("Enter Product Quantity:");
            int quantity = Convert.ToInt16(Console.ReadLine());
            bool isaddatockdone = service.AddStock(id, quantity);
            if (!isaddatockdone)
            {
                Console.WriteLine("Your Product is not in Inventory");
            }
            else
            {
                Console.WriteLine("Your Product is successfully Add");
            }
        }
        /// <summary>
        /// This Method that call Remove stock method from repository
        /// </summary>
        public static void RemoveStock()
        {
            Console.Write("Enter Product ID:");
            int id = Convert.ToInt16(Console.ReadLine());

            Console.Write("Enter Product Quantity:");
            int quantity = Convert.ToInt16(Console.ReadLine());
            bool isaddatockdone = service.RemoveStock(id, quantity);
            if (!isaddatockdone)
            {
                Console.WriteLine("Your Product is not in Inventory");
            }
            else
            {
                Console.WriteLine("Your Product is successfully Remove");
            }
        }
        /// <summary>
        /// This Method that initial add some data from testing
        /// </summary>
        public static void AddInitialProducts()
        {
            service.AddProduct(new Product
            {
                Id = 1,
                Name = "Keyboard",
                Price = 35.99m,
                Quantity = 10,
                MinimumStock = 3
            });

            service.AddProduct(new Product
            {
                Id = 2,
                Name = "Mouse",
                Price = 19.99m,
                Quantity = 4,
                MinimumStock = 5
            });

            service.AddProduct(new Product
            {
                Id = 3,
                Name = "Monitor",
                Price = 249.99m,
                Quantity = 8,
                MinimumStock = 2
            });

            service.AddProduct(new Product
            {
                Id = 4,
                Name = "USB Cable",
                Price = 8.99m,
                Quantity = 2,
                MinimumStock = 5
            });

            service.AddProduct(new Product
            {
                Id = 5,
                Name = "Laptop Stand",
                Price = 45.99m,
                Quantity = 6,
                MinimumStock = 3
            });
        }
    }
}
