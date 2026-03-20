
/*
using Layered_Programming_Shop.Customer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
namespace Layered_Programming_Shop.Order
{
    internal class OrderRepo
    {
        private readonly string _file = "order.txt";
        public void SaveOrder(OrderModel order)
        {
            using (StreamWriter writer = new StreamWriter(_file, true))
            {
                //Save customer details
                string customerData = $"Customer|{order.GetCustomerName()}|{order.GetContact()}|{order.GetAdress()}|";
                writer.WriteLine(customerData);
                //Save each order item
                foreach (OrderItem item in order.items_list)
                {
                    
                    string ItemsData = $"Item|{item.GetProduct_name()}|{item.GetQuantity()}|{item.GetSalePrice()}|{item.GetQuantity() * item.GetSalePrice()}|";
                     
                    writer.WriteLine(ItemsData);
                }
                
            }

        }
        //public void SaveAllOrders(List<OrderModel> orderModels)
        //{
        //    List<OrderModel> orders = GetAllOrders();
        //    foreach (var order in orderModels)
        //{
        //       SaveOrder(order);
        //    }
        //}

        public List<OrderModel> GetAllOrders()
        {
            List<OrderModel> AllordersList = new List<OrderModel>();
            if (!File.Exists(_file))
            {
                return AllordersList;
            }
           
            using (StreamReader sw = new StreamReader(_file,false)) //False: Sara Data clear kr ke Save kro All Orders 
            {
                string line = "";
                OrderModel tempOrder = null;
                while ((line = sw.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                            
                    }

                    if (line.StartsWith("Customer"))
                    {
                        string[] parts = line.Split('|');
                        string name = parts[1];
                        string contact = parts[2];
                        string adress = parts[3];
                        tempOrder = new OrderModel(name, contact, adress);
                        AllordersList.Add(tempOrder);
                    }
                    else if (line.StartsWith("Item"))
                    {
                        string[] parts = line.Split('|');
                        string product_name = parts[1];
                        int item = int.Parse(parts[2]);
                        float sale_price = float.Parse(parts[3]);                       
                        OrderItem orderItem1 = new OrderItem(product_name, item, sale_price);
                        tempOrder.ItemsList.Add(orderItem1);               
                    }
                   

                }
               
            }
            return AllordersList;
        }

       

    }
}


*/

//
/*public void DisplayAllOrders()
       {
           var orders = GetAllOrders();
           foreach (var order in orders)
           {
               Console.WriteLine(order.ToString());
               foreach (var item in order.ItemsList)
               {
                   Console.WriteLine(item.ToString());
               }
           }
       }
       */