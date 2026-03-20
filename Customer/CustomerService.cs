using Layered_Programming_Shop.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Layered_Programming_Shop.Customer
{
    internal class CustomerService
    {
        //private readonly CustomerRepo _repo;
        private readonly CustomerRepoDatabse _DBRepo = new CustomerRepoDatabse();
        public CustomerService()
        {
            _DBRepo = new CustomerRepoDatabse();
        }

     
        public void AddCustomer(CustomerModel model)
        {
            _DBRepo.AddinTable(model);
            //_repo.SaveCustomerToFile(model);
            //Console.WriteLine("Customer added successfully!");
        }
        public void UpdateCustomer(int id, CustomerModel model)
        {

            _DBRepo.Update(id,model);
        }
        
        public void DeleteCustomer(int id)
        {
            _DBRepo.DeleteCustomer(id);

        }
        public List<CustomerModel> GetAllCustomers()
        {
            List<CustomerModel> list = _DBRepo.GetAll();
            return list;
        }


        public CustomerModel SearchByName(string name)
        {
            // Ek Object Return kr do
             return _DBRepo.GetByName(name);
        }
        public CustomerModel SearchByID(int id)
        {
            // Ek Object Return kr do
             return _DBRepo.GetByID(id);
        }

        public CustomerModel GetCustBYPhone(string phone)
        {
            List<CustomerModel> list = _DBRepo.GetAll();
            foreach (var model in list)
            {
                if (model.getPhone() == phone)
                {
                    return model;
                }
            }
            Console.WriteLine("No Customer Has this Phone Number..");
            return null;


        }
        // Functions To Get one Customers

        public List<CustomerModel> GetCustByAdress(string adress)
        {
            List<CustomerModel> list = _DBRepo.GetAll(); 
            List<CustomerModel> SameAdressCustomers = new List<CustomerModel>();
            foreach (var model in list)
            {
                if (model.getAdress() == adress)
                {
                    SameAdressCustomers.Add(model);

                }
            }
            if (SameAdressCustomers.Count == 0)
            {
                Console.WriteLine("Sorry,No Customer Has this Adress..");
                return null;
            }
            else
            {
                return SameAdressCustomers;
            }

        }
        public List<CustomerModel> GetCustByAge(string age)
        {
            List<CustomerModel> list = _DBRepo.GetAll();
            List<CustomerModel> SameAgeCustomers = new List<CustomerModel>();
            foreach (var model in list)
            {
                if (model.getAge() == age)

                {
                    SameAgeCustomers.Add(model);
                    //return model;
                }
            }
            if (SameAgeCustomers.Count == 0)
            {
                Console.WriteLine("Sorry,No Customer Has this Age..");
                return null;
            }
            else
            {
                return SameAgeCustomers;
            }


        }
        public List<CustomerModel> GetCustByFirstChar(string MyChar)
        {
            MyChar.Trim();
            MyChar.ToLower();
            // MyChar ki pehle spaces khtm kro  aur phir use lower man convert kro 
            char firstChar = MyChar[0];
            List<CustomerModel> list = _DBRepo.GetAll();
            List<CustomerModel> SameCharCustomers = new List<CustomerModel>();

            foreach (var model in list)
            {
                string modelName = model.getName().ToLower();
                if (modelName[0] == firstChar)
                {
                    SameCharCustomers.Add(model);
                    //return model;
                }
            }
            if (SameCharCustomers.Count == 0)
            {
                Console.WriteLine("No Customer start with this Character..");
                return null;
            }
            else
            {
                return SameCharCustomers;
            }

        }




        /*
        public CustomerModel GetCustBYPhone(string phone)
        {
            List<CustomerModel> list = _repo.GetCustomersfromFile();      
            foreach (var model in list)
            {
                if (model.getPhone() == phone)
                {
                    return model;
                }
            }
            Console.WriteLine("No Customer Has this Phone Number..");
            return null;


        } 

          // Functions To Get one Customer
        public CustomerModel GetCustByAdress(string adress)
        {
            List<CustomerModel> list = _repo.GetCustomersfromFile();
            List<CustomerModel> SameAdressCustomers = new List<CustomerModel>();
            foreach (var model in list)
            {
                if (model.getAdress() == adress)
                {
                    return model;
                }
            }
            Console.WriteLine("Sorry,No Customer Has this Adress..");
            return null;
        }
        public CustomerModel GetCustByAge(string  age)
        {
            List<CustomerModel> list = _repo.GetCustomersfromFile();
            foreach (var model in list)
            {
                if (model.getAge() == age)
                {
                    return model;
                }
            }
            Console.WriteLine("No Customer Has this Age..");
            return null;

        }
        public CustomerModel GetCustByFirstChar(string MyChar)
        {
            char firstChar = MyChar[0];
            List<CustomerModel> list = _repo.GetCustomersfromFile();
            foreach (var model in list)
            {
                if (model.getName()[0] == firstChar )
                {
                    return model;
                }
            }
            Console.WriteLine("No Customer start with this Character..");
            return null;

        }
        
          // Functions To Get  Customers list

        public List<CustomerModel> GetCustByAdress(string adress)
        {
            List<CustomerModel> list = _repo.GetCustomersfromFile();
            List<CustomerModel> SameAdressCustomers = new List<CustomerModel>();
            foreach (var model in list)
            {
                if (model.getAdress() == adress)
                {
                    SameAdressCustomers.Add(model);
                    
                }
            }
            if (SameAdressCustomers.Count == 0)
            {
                Console.WriteLine("Sorry,No Customer Has this Adress..");
                return null;
            }
            else
            {
                return SameAdressCustomers;
            }
            
        }
        public List<CustomerModel> GetCustByAge(string  age)
        {
            List<CustomerModel> list = _repo.GetCustomersfromFile();
            List<CustomerModel> SameAgeCustomers = new List<CustomerModel>();
            foreach (var model in list)
            {
                if (model.getAge() == age)

                {
                    SameAgeCustomers.Add(model);
                    //return model;
                }
            }
            if (SameAgeCustomers.Count == 0)
            {
                Console.WriteLine("Sorry,No Customer Has this Age..");
                return null;
            }
            else
            {
                return SameAgeCustomers;
            }
        

        }
        public List<CustomerModel> GetCustByFirstChar(string MyChar)
        {
            MyChar.Trim();
            MyChar.ToLower();
            char firstChar = MyChar[0];
            List<CustomerModel> list = _repo.GetCustomersfromFile();
            List<CustomerModel> SameCharCustomers = new List<CustomerModel>();

            foreach (var model in list)
            {
                string modelName = model.getName().ToLower();
                if (modelName[0] == firstChar)
                {
                    SameCharCustomers.Add(model);
                    //return model;
                }
            }
            if(SameCharCustomers.Count == 0)
            {
                Console.WriteLine("No Customer start with this Character..");
                return null;
            }
            else
            {
                return SameCharCustomers;
            }

        }
         */




    }
}
