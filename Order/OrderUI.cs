using Layered_Programming_Shop.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_Programming_Shop.Order
{
    internal class OrderUI
    {
        OrderService orderService = new OrderService();
        ProductService productService = new ProductService();
        public void OrderDriver()
        {
            int op = Menue();
            if (op == 1)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine("__________________________________________");
                Console.WriteLine("    === All Orders With Products===    ");
                Console.WriteLine("__________________________________________");
                Console.ForegroundColor = ConsoleColor.White;

                orderService.DisplayAllOrders();
            }
            else if (op == 2)
            {
                string name = TakeName();
                OrderModel M1 = orderService.GetOrderByName(name);
                if (M1 == null)
                {
                    Console.WriteLine("Order not found.");
                }
                else
                {
                    Console.WriteLine(M1.ToString());
                    foreach (string item in M1.items_Array)
                    {
                        Console.WriteLine(item);
                    }
                }
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }

        }

        public void TakeOrder()
        {
            
            Console.ForegroundColor = ConsoleColor.DarkMagenta;

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("    ===All Available Products===     ");
            Console.WriteLine("-------------------------------------");
            Console.ForegroundColor = ConsoleColor.Gray;

            List<ProductModel> products = productService.GetAllData();
                foreach (ProductModel p in products)
                {
                // Prodduct Ka to string Zyada acha ha
                    Console.WriteLine(p.ToString());

                }
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("_________________________________________");
            Console.WriteLine("Enter Your Name:");
            string a = Console.ReadLine();
            Console.WriteLine("Enter Your Contact:");
            string b = Console.ReadLine();
            Console.WriteLine("Enter Your Adress:");
            string c = Console.ReadLine();
            List<OrderItem> orderItems = new List<OrderItem>();
            // Order Items ki list Bna lo.
            //Sare Order_items  ko Store krne ke liye
            while (true)
            {
                Console.WriteLine("Enter Product Name: ");
                string a2= Console.ReadLine();
                Console.WriteLine("Enter Product Quantity: ");
                float Quantity= float.Parse(Console.ReadLine());
                Console.WriteLine("Enter Product Sale Price: ");
                float c2= float.Parse(Console.ReadLine());
                float Total_Sale_Price = c2 * Quantity;
                OrderItem Orderitem= new OrderItem(a2, Quantity, Total_Sale_Price);
                // Pehle Order Item ka Object bnao with P_Name,Quantity and Price
                orderItems.Add(Orderitem);
                Console.WriteLine("__________________________________");
                Console.WriteLine("Do You Want to Add Another Product (y/n):");
                string op = Console.ReadLine();
                if(op == "y")
                {
                    continue;
                }
                else if (op == "n")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("INVALID Choice..");
                }
            }
            OrderModel M1 = new OrderModel(a, b, c,orderItems);
            // Phir Sare orderItems ko customer ke sath save kra do..
            //Is Case man Hmne Order Items ko as a orderItem object lia ha
            orderService.SaveOrderinFile(M1);
            Console.WriteLine("Order saved. Press any key to continue...");
            Console.ReadKey();
        }

           
        
        public int Menue()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("---------------------------------------");        
            Console.WriteLine("      === View Order History ===       ");
            Console.WriteLine("---------------------------------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("1.View All Orders");  
            Console.WriteLine("2.View Order By customer Name");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("_____________________________________________");
            Console.WriteLine("Enter Your Choice: ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            int choice = int.Parse(Console.ReadLine());
            return choice;

        }
        public string TakeName()
        {
            Console.WriteLine("Enter Name of the Customer: ");
            string n = Console.ReadLine();
            return n;
        }

        public void DisplayAll(List<OrderModel> ordersList)
        {
            foreach (var order in ordersList)
            {
                Console.WriteLine(order.ToString());
                foreach (var item in order.items_Array)
                {
                    Console.WriteLine(item.ToString());
                }
            }
            Console.WriteLine();
        }
    }
}
