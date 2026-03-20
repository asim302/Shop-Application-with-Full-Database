using Layered_Programming_Shop.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_Programming_Shop.Customer
{
    internal class CustomerModel
    {
        private int id;
        private string name;
        private string phone;
        private string age;
        private string adress;

        public CustomerModel() { }

        // Table man Data ham is Costructor se dalen ge (Without id)
        public CustomerModel(string name, string phone, string age, string adress)
        {
            this.name = name;
            this.phone = phone;
            this.age = age;
            this.adress = adress;
        }
        // Ye Table se ID Nikalne ke liye use hoga
        public CustomerModel(int id, string name, string phone, string age, string adress)
        {
            this.id = id;
            this.name = name;
            this.phone = phone;
            this.age = age;
            this.adress = adress;
        }

        public int getId() 
        { return id; }
        public void setId(int id)
        {
            this.id = id;
        }

        public string getName()
        {

            return this.name;

        }
        public void setName(string Name)
        {
            Name = name;
        }

        public string getPhone()
        {
            return this.phone;
        }
        public void setPhone(string phone)
        {
            this.phone = phone;
        }
        public string getAge()
        {
            return this.age;
        }
        public void setAge(string age)
        {
            this.age = age;
        }
        public string getAdress()
        {
            return this.adress;
        }
        public void setAdress(string adress)
        {
            this.adress = adress;
        }
        public override string ToString()
        {
            return $"{name},{phone},{age},{adress}";
        }
        public string ToString_For_id()
        {
            return $"ID: {id}|Name: {name}|PHone: {phone}|Age: {age}|Adress: {adress}|";
        }
        //public override string ToString()
        //{
        //    return $"{name},{phone},{age},{adress}";
        //}
    }
}
