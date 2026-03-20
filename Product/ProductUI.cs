using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Layered_Programming_Shop.Product
{
    internal class ProductUI
    {
        public void ProductDriver()
        {
            ProductService service = new ProductService();
            int op = ProductMenue();
            if (op == 1)
            {
                ProductModel productModel = TakeInput();
                service.AddProduct(productModel);

                /*
                string name = productModel.GetName();
                ProductModel M2= service.SearchbyName(name);
                bool find = false;
                if(M2 != null)
                {

                    find= true;

                }
                if (find == true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("This Product Is Already in the List ..");
                    Console.WriteLine("You Cannot add it Again..");
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (find == false)
                {
                    service.AddProduct(productModel);
                    Console.ReadKey();
                    return;
                }

                */
            }
            else if (op == 2)
            {
                int id = TakeID();
                Console.WriteLine("Now Press Enter Please..");
                Console.ReadKey();
                Console.WriteLine("Now Enter new name of Product:  ");
                string a = Console.ReadLine();
                Console.WriteLine("Enter new description of Product:  ");
                string b = Console.ReadLine();
                Console.WriteLine("Enter new Purchase Price of Product:  ");
                float c = float.Parse(Console.ReadLine());
                Console.WriteLine("Enter new Sales Price of Product:  ");
                float d = float.Parse(Console.ReadLine());
                Console.WriteLine("Enter new Discount of Product:  ");
                float e = float.Parse(Console.ReadLine());
                ProductModel UpdatedModel = new ProductModel(a, b, c, d, e);

                service.UPDATEProduct(id, UpdatedModel);
                Console.WriteLine("Product Updated Successfully..");
                /*
                 Console.WriteLine("Enter Product name You want to Update: ");
                string name= Console.ReadLine();
                ProductModel ExistingModel = service.SearchbyName(name);
                if (ExistingModel == null)
                {
                    Console.WriteLine("Product not found.");
                    Console.ReadKey();
                    return;
                }
                 */
            }
            else if (op == 3)
            {

                List<ProductModel> products = service.GetAllData();
                if (products.Count == 0)
                {
                    Console.WriteLine("No products found.");
                }
                else
                {
                    foreach (ProductModel p in products)
                    {
                        Console.WriteLine(p.ToString());
                    }
                }
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("Enter Any Key to Continue..");
                Console.ReadKey();
            }
            else if (op == 4)
            {
                Console.WriteLine("Enter Product ID : ");
                int id = int.Parse(Console.ReadLine());
                service.DELETEProduct(id);
                Console.WriteLine("If product existed, it is deleted.");
                Console.ReadKey();
            }
            else if (op == 5)
            {
                Console.WriteLine("Enter Product name: ");
                string name = Console.ReadLine();
                ProductModel M1 = service.SearchbyName(name);
                if (M1 == null)
                {
                    Console.WriteLine("Product not found.");
                }
                else
                {
                    Console.WriteLine(M1.ToString());
                }

            }
            // Advance Menue UI
            else if (op == 6)
            {
                int Choice = AdvanceSearch();
                if (Choice == 1)
                {
                    Console.WriteLine("Enter Product name: ");
                    string name = Console.ReadLine();
                    ProductModel M1 = service.SearchbyName(name);
                    if (M1 == null)
                    {
                        Console.WriteLine("Product not found.");
                    }
                    else
                    {
                        Console.WriteLine(M1.ToString());
                    }
                }
                else if (Choice == 2)
                {
                    Console.WriteLine("Enter the Product Sales Price: ");
                    float price = float.Parse(Console.ReadLine());
                    List<ProductModel> products = service.SearchByPrice(price);


                }
                else if (Choice == 3)
                {
                    Console.WriteLine("Enter the 1st Value of Range: ");
                    float first = float.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the 2nd Value of Range: ");
                    float second = float.Parse(Console.ReadLine());
                    List<ProductModel> products = service.SearchByPriceRange(first, second);
                    foreach (var product in products)
                    {
                        Console.WriteLine(product.ToString());

                    }
                }
                else if (Choice == 4)
                {
                    Console.WriteLine("Enter Price Difference Between the Sale Price and Purchase Price: ");
                    float diff = float.Parse(Console.ReadLine());
                    List<ProductModel> products = service.SearchByPriceDifferrence(diff);
                    foreach (var product in products)
                    {
                        Console.WriteLine(product.ToString());
                    }

                }
                else if (Choice == 5)
                {
                    Console.WriteLine("Enter Your Substring: ");
                    string a1 = Console.ReadLine();
                    List<ProductModel> products = service.SearchBySubstring(a1);
                    foreach (var product in products)
                    {
                        Console.WriteLine(product.ToString());

                    }

                }
            }


            else
            {
                Console.WriteLine("Invalid Choice..");
            }
        }

        public ProductModel TakeInput()
        {
            Console.Write("Enter name of Product: ");
            string name = Console.ReadLine();
            Console.Write("Enter description of  Product: ");
            string description = Console.ReadLine();
            Console.Write("Enter Purchase Price: ");
            var purchase = float.Parse(Console.ReadLine());
            Console.Write("Enter Sale Price: ");
            float sale = float.Parse(Console.ReadLine());
            Console.Write("Enter Discount (%): ");
            float discount = float.Parse(Console.ReadLine());
            ProductModel P1 = new ProductModel(name, description, purchase, sale, discount);
            return P1;
            //productModels.Add(P1); 
        }

        public int TakeID()
        {
            Console.WriteLine("Enter The id Of the Student: ");
            int id1 = int.Parse(Console.ReadLine());
            return id1;
        }
        public int ProductMenue()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("         === PRODUCT MENU ===        ");
            Console.WriteLine("-------------------------------------");

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Update Product");
            Console.WriteLine("3. View All Products");
            Console.WriteLine("4. Delete Product");
            Console.WriteLine("5. Search Product By name");
            Console.WriteLine("6.Advance Search");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("-----------------------");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Enter your choice: ");

            int choice = int.Parse(Console.ReadLine());
            return choice;
        }




        public int AdvanceSearch()
        {
            Console.WriteLine("===========================");
            Console.WriteLine("    Advance Search Menue   ");
            Console.WriteLine("===========================");
            Console.WriteLine("1.Search Product by Name");
            Console.WriteLine("2.Search All Products by Price ");
            Console.WriteLine("3.Find Products Between a Given Price Range");
            Console.WriteLine("4.Find Products by Price Difference");
            Console.WriteLine("5.Find Products by Substring");
            Console.WriteLine("------------------------------");
            Console.WriteLine("Enter Your Option");
            int op = int.Parse(Console.ReadLine());
            return op;
        }




    }
}
