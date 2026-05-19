using System;

namespace InventorySystem
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            Inventory inventory = new Inventory();
            ShowMenu menu = new ShowMenu(inventory);
            menu.Show();
        }
    }
}