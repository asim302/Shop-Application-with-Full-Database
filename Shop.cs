using Layered_Programming_Shop.Customer;
using Layered_Programming_Shop.Order;
using Layered_Programming_Shop.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_With_Full_Database
{
    /*
    // Week 3 Pd  and
    Week 4 Pd Contains (Almost Nothing) Done
    Week 4 Pd man Layered Shop ka pta ni konsa version pra ha (ise bad me clear kr den ge) -- (is file ko usable bnaya jaskta ha)
    Pd Week 1 is man old File handling wala Concept ha 
    -- Inheritence Lab Manual   (Inheritnece ka concept is file man ha)
    Check Program Working (is file man Filhaal Shop Management System (Without Layers) pri ha

    */
    internal class Shop
    {
        public void Start()
        {
            ProductUI user_interface = new ProductUI();
            CustomerUI customer_interface = new CustomerUI();
            OrderUI order_interface = new OrderUI();

            while (true)
            {
                int op = MainMenue();
                if (op == 1)
                {
                    user_interface.ProductDriver();
                }
                else if (op == 2)
                {
                    customer_interface.CustomerDriver();

                }
                else if (op == 3)
                {
                    //Create New Order
                    order_interface.TakeOrder();

                }
                else if (op == 4)
                {
                    //View Order History
                    order_interface.OrderDriver();
                }

                else if (op == 5)
                {

                    //Help Menue
                    ShowHelpMenu();

                }

                else if (op == 6)
                {
                    break;
                }
            }

        }

        private void ShowHelpMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("========================================");
            Console.WriteLine("                HELP MENU               ");
            Console.WriteLine("========================================");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Main Menu");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  1 - Product Management");
            Console.WriteLine("  2 - Customer Management");
            Console.WriteLine("  3 - AddinTable New Order");
            Console.WriteLine("  4 - View Order History");
            Console.WriteLine("  5 - Exit");
            Console.WriteLine("  6 - Help (this screen)");
            Console.WriteLine();



            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Product Management (choose 1)");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  Submenu options:");
            Console.WriteLine("    1 - Add Product");
            Console.WriteLine("        * Enter name, description, purchase price, sale price, discount");
            Console.WriteLine("    2 - Update Product");
            Console.WriteLine("        * Enter existing product name, then new values");
            Console.WriteLine("    3 - View All Products");
            Console.WriteLine("    4 - Delete Product");
            Console.WriteLine("    5 - Search Product By Name");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Customer Management (choose 2)");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  Submenu options:");
            Console.WriteLine("    1 - Add Customer");
            Console.WriteLine("        * Enter name, phone, age, address");
            Console.WriteLine("    2 - Update Customer");
            Console.WriteLine("        * Enter existing name, then new details");
            Console.WriteLine("    3 - Delete Customer");
            Console.WriteLine("    4 - View All Customers");
            Console.WriteLine("    5 - Search Customer By Name");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Orders (choose 3 to create, 4 to view)");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  AddinTable New Order:");
            Console.WriteLine("    * Enter customer name, contact, address");
            Console.WriteLine("    * Add one or more items: product name, quantity, sale price");
            Console.WriteLine("    * Each item is saved with quantity and sale price");
            Console.WriteLine("  View Order History:");
            Console.WriteLine("    1 - View All Orders (shows customer then items)");
            Console.WriteLine("    2 - View Order By Customer Name");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(" Choose Option 5 to Exit from the Application");
            Console.ForegroundColor = ConsoleColor.White;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Notes / Tips");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  - Numeric inputs are validated in most places; enter numbers only when requested.");
            Console.WriteLine("  - Data is stored in plain text files in the application folder:");
            Console.WriteLine("-> Customer and Producy will not be Added Again if you use the Same Name (With Upper or Lower Case Combination) ");
            Console.WriteLine("      product.txt   customers.txt   order.txt");
            Console.WriteLine("Always Enter Exact name for finding a Product,Customer or Order");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Press any key to return to the main menu...");
            Console.ForegroundColor = ConsoleColor.White;
            Console.ReadKey();
        }


        public int MainMenue()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("===========================================");
            Console.WriteLine("         Point of Sale Application         ");
            Console.WriteLine("===========================================");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("1. Product Management");
            Console.WriteLine("2. Customer Management");
            Console.WriteLine("3. Add New Order");
            Console.WriteLine("4. View Order History");
            Console.WriteLine("5. Help Menue");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("6. Exit");
            Console.WriteLine("-----------------------------------");
            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine());
            return choice;



        }


    }

}
