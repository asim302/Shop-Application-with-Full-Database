using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_Programming_Shop.Order
{
    internal class OrderModel
    {  
        private int id;
        private string CustomerName;
        private string Contact;
        private string Adress;
        public List<OrderItem> orderItems;
        public string[] items_Array; 
        
       


        public OrderModel(string customerName, string contact, string adress)
        {
            CustomerName = customerName;
            Contact = contact;
            Adress = adress;
        }
        public OrderModel(string customerName, string contact, string adress, List<OrderItem> orderItems)
        {
            CustomerName = customerName;
            Contact = contact;
            Adress = adress;
            this.orderItems = orderItems;
        }

        public OrderModel(int id, string customerName, string contact, string adress, string[] items_arry)
        {
            this.id = id;
            CustomerName = customerName;
            Contact = contact;
            Adress = adress;
            this.items_Array = items_arry;
        }
        public OrderModel( string customerName, string contact, string adress, string[] items_arry)
        {
            
            CustomerName = customerName;
            Contact = contact;
            Adress = adress;
            this.items_Array = items_arry;
        }

        public List<string> OrderItemToString(List<OrderItem> orderItems)
        {
            List<string> All_items_inString = new List<string>();
            foreach (OrderItem item in orderItems)
            {
                string OrderItem = $"{item.GetProduct_name()},{item.GetQuantity()},{item.GetSalePrice()}";
                All_items_inString.Add(OrderItem);
                // Har orderItem ko string man convert kro aur phir us pori string ko string list man dal do
            }
            return All_items_inString;
        }
        // Getters And Setters
        public int getId()
        {
            return id;
        }
        public void setId(int id)
        {
            this.id = id;
        }

        public string GetCustomerName()
        {
            return CustomerName;
        }
        public void SetCustomerName(string name)
        {
            CustomerName = name;
        }
        public string GetContact()
        {
            return Contact;
        }
        public void SetContact(string contact)
        {
            Contact = contact;
        }
        public string GetAdress()
        {
            return Adress;
        }
        public void SetAdress(string adress)
        {
            Adress = adress;
        }
        /*
        public OrderModel(string customerName, string contact, string adress, string[] items_list, List<OrderItem> orderItems)
        {
            CustomerName = customerName;
            Contact = contact;
            Adress = adress;
            this.items_list = items_list;
            this.orderItems = orderItems;
        }

        
       
      */
        public override string ToString()
        {
            return $"ID: {id}|Customer Name: {CustomerName}|Contact: {Contact}|Adress: {Adress}|";

        }
        /*
        public void AddOrder(OrderItem item)
        {
            //Pehle nam lo customer ka
            // Check customers from list agr whan customer hai to uske sare object ko fetch kr lo
            //agr cust nhi ha to naya cust bna ke us ki sari detail lo 
            // aur use orders aur customers ki list me add kr do
            ItemsList.Add(item);

        }
        */

    }




}

