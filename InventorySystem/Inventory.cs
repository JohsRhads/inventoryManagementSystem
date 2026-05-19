using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace InventorySystem
{
    public class Inventory
    {
        public List<Product> Products { get; set; } = new List<Product>();

        public void AddProduct(Product product)
        {
            Console.WriteLine("════════════════════════════════");
            Console.WriteLine("     ADD PRODUCT");
            Console.WriteLine("════════════════════════════════");

            if (Products.Any(P => P.Name.Equals(product.Name,StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Product already exists in inventory.");
                return;
            }
            Products.Add(product);
        }

        public void ViewProducts()
        {
            Console.WriteLine("════════════════════════════════");
            Console.WriteLine("     VIEW PRODUCTS");
            Console.WriteLine("════════════════════════════════");

            if (Products.Count == 0)
            {
                Console.WriteLine("No products in inventory.");
                return;
            }
            Console.WriteLine("════════════════════════════════");
            Console.WriteLine("     PRODUCT INVENTORY");
            Console.WriteLine("════════════════════════════════");
            foreach (var product in Products)
            {
                Console.WriteLine($"Name: {product.Name}, Quantity: {product.Quantity}, Price: ${product.Price}");
            }
        }

        public void SearchProduct(string name)
        {
            Console.WriteLine("════════════════════════════════");
            Console.WriteLine("     SEARCH PRODUCT");
            Console.WriteLine("════════════════════════════════");

            var products = Products.FindAll(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (products.Count > 0)
            {
                Console.WriteLine("════════════════════════════════");
                Console.WriteLine("     SEARCH RESULTS");
                Console.WriteLine("════════════════════════════════");
                foreach (var product in products)
                {
                    Console.WriteLine($"Name: {product.Name}, Quantity: {product.Quantity}, Price: ${product.Price}");
                }
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        public void UpdateQuantity(string name, int quantity)
        {
            Console.WriteLine("════════════════════════════════");
            Console.WriteLine("     UPDATE QUANTITY");
            Console.WriteLine("════════════════════════════════");

            var product = Products.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product != null)
            {
                product.Quantity = quantity;
                Console.WriteLine($"Quantity Updated to {quantity}");
            }
            else
            {
                Console.WriteLine($"Product '{name}' not found.");
            }
        }

        public void RemoveProduct(string name)
        {
            Console.WriteLine("════════════════════════════════");
            Console.WriteLine("     REMOVE PRODUCT");
            Console.WriteLine("════════════════════════════════");

            var product = Products.RemoveAll(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (product > 0)
            {
                Console.WriteLine($"Product {name} has been removed.");
            }
            else
            {
                Console.WriteLine($"Product {name} not found.");
            }
        }

        public void TotalInventory()
        {
            Console.WriteLine("════════════════════════════════");
            Console.WriteLine("     TOTAL INVENTORY");
            Console.WriteLine("════════════════════════════════");

            decimal total = 0;
            foreach (var product in Products)
            {
                decimal producttotal = (decimal)product.Price * product.Quantity;
                Console.WriteLine($"{product.Name} = {producttotal}");
                total += producttotal;
            }
            Console.WriteLine($"TOTAL = {total}");
        }
        public void LowStockAlert(int threshold)
        {
            if (Products.Count == 0)
            {
                Console.WriteLine("NO PRODUCT IN INVENTORY");
                return;
            }

            Console.WriteLine("════════════════════════════════");
            Console.WriteLine("     LOW STOCK ALERT");
            Console.WriteLine("════════════════════════════════");

            bool hasLowStock = false;
            foreach (var product in Products)
            {
                if (product.Quantity <= threshold)
                {
                    hasLowStock = true;
                    Console.WriteLine($"{product.Name} - {product.Quantity} Remaining (LOW STOCK!)");
                }
                
            }

            if (!hasLowStock)
            {
                Console.WriteLine("All products have sufficient stock.");
            }
        }
    }
}