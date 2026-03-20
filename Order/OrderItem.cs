using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_Programming_Shop
{
    internal class OrderItem
    {
        private string Product_name;
        private float Quantity;
        private float Sale_price;
        //public string Product_name;
        //public float Quantity;
        //private float Sale_price;
        public OrderItem(string product_name,float quantity, float sale_price)
        {
            Product_name = product_name;
            this.Quantity = quantity;
            Sale_price = sale_price;
        }

        public string ToString_for_OrderItem()
        {
            return $"Product Name:{Product_name} Quantity{Quantity} SalePrice:{Sale_price}";
        }
        public string OrderItem_to_OneString()
        {
            string OrderItem = $"{Product_name},{Quantity},{Sale_price}";
            return OrderItem ;
        }


        public override string ToString()
        {
            return $"{Product_name}|{Quantity}|{Sale_price}";
        }
        //public override string ToString()
        //{
        //    return $"{Product_name}|{Quantity}|{Sale_price}|";
        //}
        public string GetProduct_name()
        {
            return Product_name;
        }   
        public void setProduct_name(string product_name)
        {
            Product_name = product_name;
        }
       
        public float GetQuantity()
        {
            return Quantity;
        }
        public void setQuantity(float quantity)
        {
            this.Quantity = quantity;
        }
        public void setSalePrice(float price)
        {
            Sale_price = price;
        }
        public float GetSalePrice()
        {
            return Sale_price;
        }


    }
}
