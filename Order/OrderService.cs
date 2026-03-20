using Layered_Programming_Shop.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_Programming_Shop.Order
{
    internal class OrderService
    {
        //private readonly OrderRepo _repo;
        private readonly OrderRepoDatabse _repo;
        public OrderService()
        {
            _repo = new OrderRepoDatabse();
        }

        public List<OrderModel> GetOrdersList()
        {
            List<OrderModel> orderModels = _repo.GetAllOrders();
            // Ham ko JO List  Is Function se mile gi us man hmare paas string ki array hogi 
            // Aur Phir ham us String ki array  ko print kra len ge
            return orderModels;

        }
        public OrderModel GetOrderByName(string name)
        {
            List<OrderModel> orderModels = _repo.GetAllOrders();
            foreach (var order in orderModels)
            {
                if (order.GetCustomerName() == name)
                {
                    return order;
                }

            }
            Console.WriteLine("Your Order Not Found..");
            return null;
        }
        public void DisplayAllOrders()
        {
            List<OrderModel> orders = _repo.GetAllOrders();
            // Ham ko JO List  Is Function se mile gi us man hmare paas string ki array hogi 
            foreach (OrderModel order in orders)
            {
                Console.WriteLine(order.ToString());
                Console.WriteLine("All Ordered Products With Name, Quantity and Total_Price: ");
                Console.WriteLine("_____________________________________________________________");
                foreach (var item in order.items_Array)
                {
                    Console.WriteLine(item.ToString());
                }
                Console.WriteLine("_____________________________________________________________");
            }

        }
        public void SaveOrderinFile(OrderModel M1)
        {
            _repo.AddinTable(M1);
        }
        // For Console App
        public List<OrderModel> GetOrders_List()
        {
// Is man Hmen Ek Array man Sare Items Mil rhe han
           List<OrderModel> orders= _repo.GetAllOrders();
            return orders;
        }

        ///Write A function in order Service (Question Jis ke mje 30 mile han) 
        //The Function will Return the list of names of all the cust who got more than a three Products and commulative total Price of all the Customers  > 5000
        //Class Evaluation
        /* public List<string> GetCustNamesWithSpecificPrice()
         {
             List<OrderModel> orders = _repo.GetAllOrders();
             List<string> custNames = new List<string>();

             foreach (var order in orders)
             {
                 if(order.ItemsList.Count > 3)
                 {
                     foreach (var item in order.ItemsList)
                     {
                         if((item.GetSalePrice() * item.GetQuantity()) > 5000)
                         {
                             string name = order.GetCustomerName();
                             custNames.Add(name);
                         }
                     }
                 }
             }

             //The Lis of All Customer Names Who Bought  Greater than 3 products and Price Greater than  5000;
             return custNames;

         }
         */



    }
}
