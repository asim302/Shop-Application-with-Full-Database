using Layered_Programming_Shop.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_Programming_Shop.Customer
{
    internal class CustomerUI
    {

        public void CustomerDriver()
        {
            CustomerService customerService = new CustomerService();
            //CustomerModel customerModel = new CustomerModel();
            int Option = CustomerMenue();
            if (Option == 1)
            {
                CustomerModel  NewModel = Takeinput();
                string name= NewModel.getName();
                CustomerModel Existing_Model = customerService.SearchByName(name);
                if (Existing_Model != null) 
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Customer Is Already in the List ..");
                    Console.WriteLine("You Cannot add it Again..");
                    Console.ForegroundColor = ConsoleColor.White;
                    return;
                }
                customerService.AddCustomer(NewModel);
                Console.WriteLine("Customer added successfully...");
            }
            else if (Option == 2)
            {
                int id = TakeId();
                string name=Console.ReadLine();              
                CustomerModel existing = customerService.SearchByID(id);
                if (existing == null)
                {
                    Console.WriteLine("Customer not found.");
                    Console.ReadKey();
                    return;
                }
                CustomerModel UpdatedModel = Takeinput();
                customerService.UpdateCustomer(id, UpdatedModel);
                Console.WriteLine("Customer updated..");
                Console.ReadKey();
            }
            else if (Option == 3)
            {
                int id = TakeId();
                customerService.DeleteCustomer(id);
                Console.WriteLine("If customer existed, it is deleted.");
                Console.ReadKey();
            }
            else if (Option == 4)
            {
                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine("----------------------------------");
                Console.WriteLine("     ======All Customers======    ");
                Console.WriteLine("----------------------------------");
                Console.ForegroundColor = ConsoleColor.White;
                List<CustomerModel> customerModels = customerService.GetAllCustomers();
                foreach (var customer in customerModels)
                {
                    Console.WriteLine(customer.ToString_For_id());   
                }

                Console.ReadKey();
            }
            else if (Option == 5)
            {
                string Name = TakeName();

                CustomerModel Finded_Model = customerService.SearchByName(Name);
                if (Finded_Model == null)
                {

                    Console.WriteLine("Customer not found.");
                }
                else
                {
                    Console.WriteLine($"Name :{Finded_Model.getName()} Phone :{Finded_Model.getPhone()} Age: {Finded_Model.getAge()} Adress: {Finded_Model.getAdress()}");
                }
                Console.ReadKey();
                //Console.WriteLine(Finded_Model.ToString());
            }

            else if (Option == 6)
            {
                int Choice = AdvanceSearch();
                if (Choice == 1)
                {
                    string Name = TakeName();
                    CustomerModel Finded_Model = customerService.SearchByName(Name);
                    if (Finded_Model == null)
                    {
                        Console.WriteLine("Customer not found.");
                    }
                    else
                    {
                        Console.WriteLine($"Name :{Finded_Model.getName()} Phone :{Finded_Model.getPhone()} Age: {Finded_Model.getAge()} Adress: {Finded_Model.getAdress()}");
                    }
                    Console.ReadKey();
                    //Console.WriteLine(Finded_Model.ToString());
                }
                else if (Choice == 2)
                {
                    Console.WriteLine("Enter a character  : ");
                    string FirstChar = Console.ReadLine();
                    //char FirstChar = char.Parse(Console.ReadLine());
                    List<CustomerModel> cust_model = customerService.GetCustByFirstChar(FirstChar);
                    Console.WriteLine(cust_model.ToString());

                }
                else if (Choice == 3)
                {
                    Console.WriteLine("Enter Phone of the Customer: ");
                    string phone = Console.ReadLine();
                    CustomerModel M2 = customerService.GetCustBYPhone(phone);
                    Console.WriteLine(M2.ToString());

                }
                else if (Choice == 4)
                {
                    Console.WriteLine("Enter Adress of the Customer: ");
                    string Adresss = Console.ReadLine();
                    List<CustomerModel> L3 = customerService.GetCustByAdress(Adresss);
                    foreach (var customerModel in L3)
                    {

                        Console.WriteLine(customerModel.ToString());
                    }

                }
                else if (Choice == 5)
                {
                    Console.WriteLine("Enter Age of the Customer: ");
                    string Age = Console.ReadLine();
                    List<CustomerModel> L4 = customerService.GetCustByAge(Age);

                    foreach (var customerModel in L4)
                    {

                        Console.WriteLine(customerModel.ToString());
                    }


                }

            }

        }

        public string TakeName()
        {
            Console.WriteLine("Enter Name of the Customer: ");
            string name = Console.ReadLine();
            return name;
        }

        public CustomerModel Takeinput()
        {
            Console.WriteLine("Enter New Name : ");
            string name= Console.ReadLine();
            Console.WriteLine("Enter Phone: ");
            string b= Console.ReadLine();
            Console.WriteLine("Enter Age: ");
            string c=Console.ReadLine();
            Console.WriteLine("Enter Adress: ");
            string d= Console.ReadLine();
            CustomerModel model = new CustomerModel(name,b,c,d);
            return model;

        }
        public int TakeId()
        {
            Console.WriteLine("Enter Unique Id of the Customer: ");
            int n= int.Parse(Console.ReadLine());
            return n; 
        }
        public int CustomerMenue()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("=== CUSTOMER MENU ===");
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. Update Customer");
            Console.WriteLine("3. Delete Customer");
            Console.WriteLine("4. View All Customers");
            Console.WriteLine("5. Search a Customer By Name");
            Console.WriteLine("6.Advance Search");

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("___________________________");
            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine());
            Console.ForegroundColor = ConsoleColor.White;

            return choice;
        }

        public int AdvanceSearch()
        {
            Console.WriteLine("===========================");
            Console.WriteLine("    Advance Search Menue   ");
            Console.WriteLine("===========================");
            Console.WriteLine("1.Find Customer by Name");
            Console.WriteLine("2.Find Customer by First Character");
            Console.WriteLine("3.Find Customer by Phone Number");
            Console.WriteLine("4.Find Customer by Address");
            Console.WriteLine("5.Find Customer by Age");
            Console.WriteLine("6.Advance Search");
            Console.WriteLine("------------------------------");
            Console.WriteLine("Enter Your Option");
            int op = int.Parse(Console.ReadLine());
            return op;
        }

    }
}
