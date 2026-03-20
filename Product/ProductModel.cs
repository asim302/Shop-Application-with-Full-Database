using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_Programming_Shop.Product
{
    internal class ProductModel
    {
        //public string Name { get; set; }
        //public string description;
        //private float purchase_price;
        //private float sales_price;
        //private float discount;

        //Note: Private Variables are Not Accessible Outside the Class
        //We Cannot Access these Below Variables in Another Class
        //So, we will make Getter and Setter for Every Variable to access value
        private int id;
        private string name;
        private string description;
        private float purchase_price;
        private float sales_price;
        private float discount;


        public ProductModel()
        {

        }
       public  ProductModel(string Name, string Description, float purchase_price,float sales_price)
        { 
            this.name = Name;
            this.description = Description;
            this.purchase_price = purchase_price;
            this.sales_price = sales_price;

        }
       public  ProductModel(string Name, string Description, float purchase_price,float sales_price, float discount)
        { 
            this.name = Name;
            this.description = Description;
            this.purchase_price = purchase_price;
            this.sales_price = sales_price;
            this.discount = discount;
        }

       
        //Constructor For Database 
        public ProductModel(int id, string Name, string Description, float purchase_price, float sales_price,float discount)
        {
            this.id = id;
            this.name = Name;
            this.description = Description;
            this.purchase_price = purchase_price;
            this.sales_price = sales_price;
            this.discount = discount;
        }
      
        // Getters and Setters
        public int getId() 
        { 
            return id; 
        }
        
        public void setId(int id)
        {
            this.id = id;
        }
        public void SetName(string name)
        {
            this.name= name;
        }
        public string GetName()
        {
           return this.name; 
        }
        public string getDescription()
        {
            return this.description;
        }
        public void setDescription(string D)
        {
            this.description= D;
        }

        public float GetPurchasePrice() {
        return this.purchase_price;
        }
        public void SetPurchasePrice(float S_Price)
        { this.purchase_price = S_Price;
        }
     
        public float GetsalesPrice() 
        { return this.sales_price; }
        public void SetsalesPrice(float S_Price) 
        { this.sales_price = S_Price;
        }
        public float getDiscount()
        {
            return this.discount;
        }
        public void setDiscount(float Discount)
        {
            this.discount= Discount;
        }
        public string ToString_For_id()
        {
            return $"{id}|{name}|{description}|{purchase_price}| {sales_price} | {discount}";
        }
        //  To String Method for Database
        public override string ToString()
        {
            return $"ID:{id},Name:{name},Description: {description},purchase_price:{purchase_price}, purchase_price: {sales_price},Discount: {discount},";
        }
        //public override string ToString()
        //{
        //    return $",{name},{description},{purchase_price},{sales_price},{discount},";
        //}
    }
}
