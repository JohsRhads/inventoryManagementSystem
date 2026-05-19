using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
using System.Transactions;

namespace InventorySystem
{
    public class ShowMenu
    {
        private     Inventory _inventory;

        public ShowMenu(Inventory inventory)
        {
            _inventory = inventory;
        }

        public void Show()
        {

            while (true)
            {   
                Console.WriteLine("════════════════════════════════");
                Console.WriteLine("     INVENTORY MANAGEMENT");
                Console.WriteLine("════════════════════════════════");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View All Products");
                Console.WriteLine("3. Search Product");
                Console.WriteLine("4. Update Quantity");
                Console.WriteLine("5. Remove Product");
                Console.WriteLine("6. Total Inventory Value");
                Console.WriteLine("7. Low Stock Alert");
                Console.WriteLine("8. Exit");
                Console.WriteLine("════════════════════════════════");
                Console.Write("\nEnter your choice: ");
                string choice = Console.ReadLine();
                int parseChoice;
                if(int.TryParse(choice, out parseChoice))
                {
                    switch (parseChoice)
                    {
                        case 1:
                            Console.Write("Enter product name: ");
                            string name = Console.ReadLine();

                            while (string.IsNullOrWhiteSpace(name))
                            {
                                Console.Write("Product name cannot be empty. Enter product name: ");
                                name = Console.ReadLine();
                            }

                            Console.Write("Enter quantity: ");
                            int quantity;
                            while (!int.TryParse(Console.ReadLine(), out quantity))
                            {
                                Console.Write("Invalid input. Please enter a valid positive number for quantity: ");
                            }

                            Console.Write("Enter price: $");
                            double price;
                            while (!double.TryParse(Console.ReadLine(), out price))
                            {
                                Console.Write("Invalid input. Please enter a valid positive number for price: $");
                            }
                            Product product = new Product(name,quantity,price);
                            _inventory.AddProduct(product);
                            break;
                        case 2:
                            _inventory.ViewProducts();
                            break;
                        case 3:
                            Console.WriteLine("ENTER THE NAME YOU WANT TO FIND");
                            string findname = Console.ReadLine();
                            while (string.IsNullOrEmpty(findname))
                            {
                                Console.WriteLine("PRODUCT CANNOT BE EMPTY");
                                findname = Console.ReadLine();

                            }
                            _inventory.SearchProduct(findname);
                            break;
                        case 4:
                            Console.Write("Enter product name to update: ");
                            string nameToUpdate = Console.ReadLine();

                            while (string.IsNullOrEmpty(nameToUpdate))
                            {
                                Console.Write("Product name cannot be empty. Enter product name: ");
                                nameToUpdate = Console.ReadLine();
                            }
                            Console.WriteLine("ENTER QUANTITY:");
                            int updatedquantity;
                            while(!int.TryParse(Console.ReadLine(),out updatedquantity))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid positive number for quantity: ");
                            }
                                _inventory.UpdateQuantity(nameToUpdate, updatedquantity);
                            break;
                        case 5:
                            Console.WriteLine("ENTER NAME OF THE PRODUCT WANT TO REMOVE:");
                            string removename = Console.ReadLine();
                            while (string.IsNullOrEmpty(removename))
                            {
                                Console.WriteLine("Product name cannot be empty. ENTER PRODUCT NAME :");
                                removename = Console.ReadLine();
                            }
                            
                            _inventory.RemoveProduct(removename);
                            break;
                        case 6:
                            _inventory.TotalInventory();
                            break;
                        case 7:
                            Console.Write("Enter low stock threshold: ");
                            int threshold;
                            while (!int.TryParse(Console.ReadLine(), out threshold))
                            {
                                Console.Write("Invalid input. Please enter a valid positive number for quantity: ");
                            }
                            _inventory.LowStockAlert(threshold);
                            break;

                        case 8:
                            Console.WriteLine("Exiting application. Goodbye!");
                            return;

                           
                        default:
                            Console.WriteLine("Invalid choice. Please enter a number between 1 and 8.");
                            break;

                    }

                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
           



        }
    }
}
    }

