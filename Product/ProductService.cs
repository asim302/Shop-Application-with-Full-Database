using Layered_Programming_Shop.Customer;
using Layered_Programming_Shop.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Layered_Programming_Shop.Product
{
    internal class ProductService
    {
        //private ProductRepo _repo = new ProductRepo();
        // Alternative
        // private ProductRepo _repo;  // ProductRepo ke varible ko (_repo) ko declare kro
        private ProductRepoDatabase
            _repoDB = new ProductRepoDatabase();

        public ProductService()
        {

            _repoDB = new ProductRepoDatabase();
        }


        public ProductModel SearchbyName(string name)
        {

            ProductModel model = _repoDB.SearchProductByName(name);
            return model;
        }

        public void AddProduct(ProductModel model)
        {
            // We can add Logic here to Validate if product is Already in the list
            //Then  we will not save it in the File

            _repoDB.AddProduct(model);

            Console.WriteLine("Product added successfully!");
        }

        public void UPDATEProduct(int id, ProductModel productModel)
        {
            // ProductModel model= new ProductModel(newName,D,P_price,salePrice,discount);
            _repoDB.UpdateProduct(id, productModel);
        }


        public void DELETEProduct(int id)
        {

            _repoDB.DeleteProduct(id);

        }




        public List<ProductModel> GetAllData()
        {
            List<ProductModel> list = _repoDB.GetAllProducts();

            return list;
        }
        // For Displaying Data in grid

        // Advance Search Functions


        public List<ProductModel> SearchByPrice(float sales_price)
        {
            List<ProductModel> Product_list = _repoDB.GetAllProducts();
            List<ProductModel> L1 = new List<ProductModel>();
            foreach (ProductModel product in Product_list)
            {
                if (product.GetsalesPrice() == sales_price)
                {
                    L1.Add(product);
                }
            }
            if (L1.Count == 0)
            {
                Console.WriteLine("Sorry,No Product Has this Price..");
                return null;
            }
            else
            {
                return L1;
            }
        }
        public List<ProductModel> SearchByPriceRange(float first_Value, float last_Value)
        {
            List<ProductModel> Product_list = _repoDB.GetAllProducts();
            List<ProductModel> L1 = new List<ProductModel>();
            foreach (ProductModel product in Product_list)
            {
                float sale_Price = product.GetsalesPrice();
                if (sale_Price > first_Value && sale_Price < last_Value)
                {
                    L1.Add(product);
                }
            }
            if (L1.Count == 0)
            {
                Console.WriteLine("Sorry,No Product Has this Price Range..");
                return null;
            }
            else
            {
                return L1;
            }

        }
        public List<ProductModel> SearchByPriceDifferrence(float difference)
        {
            List<ProductModel> Product_list = _repoDB.GetAllProducts();
            List<ProductModel> L1 = new List<ProductModel>();
            foreach (ProductModel product in Product_list)
            {
                float Price_Difference = product.GetsalesPrice() - product.GetPurchasePrice();
                if (Price_Difference == difference)
                {
                    L1.Add(product);
                }
            }
            if (L1.Count == 0)
            {
                Console.WriteLine("Sorry,No Product Has this Price Difference..");
                return null;
            }
            else
            {
                return L1;
            }


        }
        public List<ProductModel> SearchBySubstring(string substring)
        {
            List<ProductModel> Product_list = _repoDB.GetAllProducts();
            List<ProductModel> L1 = new List<ProductModel>();
            foreach (ProductModel product in Product_list)
            {
                string name = product.GetName();
                if (name.Contains(substring))
                {
                    L1.Add(product);
                }
            }
            if (L1.Count == 0)
            {
                Console.WriteLine("Sorry,No Product Has this Price..");
                return null;
            }
            else
            {
                return L1;
            }

        }

        public string CaseChanger(ProductModel product)
        {
            String name = product.GetName();
            String Desp = product.getDescription();
            Console.WriteLine("Select Lower or Upper Case (l/u): ");
            string op = Console.ReadLine();
            if (op == "l")
            {
                string N1 = name.ToLower();
                string D1 = name.ToLower();
                Console.WriteLine("Lower Case");
                string a1 = $"{N1} {D1}";
                Console.WriteLine($"{a1}");
                return a1;
                /* 
                  String Other Functions:
                  .endswith()
                 Trim: Extra Spaces khtm kr deta ha
                */
            }
            else if (op == "w")
            {
                string N2 = name.ToUpper();
                string D2 = name.ToLower();
                string Trim_name = name.Trim();
                Console.WriteLine("Upper Case");
                string a2 = $"{N2} {D2} Trim_Name:{Trim_name}";
                Console.WriteLine(a2);

                return a2;

            }
            else
            {
                Console.WriteLine("Invalid Option..");
                return null;
            }

        }



    }
}
