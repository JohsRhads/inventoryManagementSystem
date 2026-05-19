using System;
using System.Collections.Generic;
using System.Text;

namespace InventorySystem
{
    public class Product
    {

        public string Name { get; set; } = string.Empty;
        private int quantity;
        private double price;


        public int Quantity
        {
            get => quantity;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Quantity cannot be negative. Setting to 0.");
                    quantity = 0;
                }
                else
                {
                    quantity = value;
                }
            }
        }
        public double Price
        {
            get => price;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Price cannot be negative. Setting to 0.");
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }

        public Product(string name, int quantity, double price)
        {
            Name = name;
            Quantity = quantity;
            Price = price;
        }
    }
}
