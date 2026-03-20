using Layered_Programming_Shop.Product;
using Shop_With_Full_Database;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Layered_Programming_Shop.Customer
{
    internal class ProductRepoDatabase

    {
        /*
         // BASIC Syntax of DB Query
          using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "";
                SqlCommand command = new SqlCommand(query, con);
                //Add Parameters in Sql Query
                //cmd.Parameters.AddWithValue("@name", customer.getName());
                //For Reading Data  from Table
                //SqlDataReader dataReader = command.ExecuteReader();
                int affectedRows = command.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            } 
        
         */

        public bool AddProduct(ProductModel product)
        {
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "INSERT INTO product (name, description, purchase_price, sales_price, discount) VALUES (@name, @description, @purchase_price, @sales_price, @discount)";
                //Place Holders ka nam jo marzi rakh lo.
                //Kyun ke variables ki value pehle placeholdrs man ati han..
                //aur phir un ki value quries man set ho jati hai placeholders ki jaga par..
                SqlCommand cmd = new SqlCommand(query, con);
                // Parameters se Jitne bi Ham ne Quries man
                // Placeholders Likhe han un ki Values set kr do..
                cmd.Parameters.AddWithValue("@name", product.GetName());
                cmd.Parameters.AddWithValue("@description", product.getDescription());
                cmd.Parameters.AddWithValue("@purchase_price", product.GetPurchasePrice());
                cmd.Parameters.AddWithValue("@sales_price", product.GetsalesPrice());
                cmd.Parameters.AddWithValue("@discount", product.getDiscount());
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }



                /*
                 con.Open();
                string query = "INSERT INTO product (name, description, purchase_price, sales_price, discount) VALUES (@name, @description, @purchase_price, @sales_price, @dicsount);";

                //Important Note: Chawal Error Dhondne se Pehle Query ka Syntax Check kiya kar

                // Place Holders ka nam jo marzi rakh lo.
                //Kyun ke variables ki value pehle placeholdrs man ati han..
                //aur phir un ki value quries man set ho jati hai placeholders ki jaga par..
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", product.GetName());
                cmd.Parameters.AddWithValue("@description", product.getDescription());
                cmd.Parameters.AddWithValue("@purchase_price", product.GetPurchasePrice());
                cmd.Parameters.AddWithValue("@sales_price", product.GetsalesPrice());
                cmd.Parameters.AddWithValue("@discount", product.getDiscount());
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
                */

            }
        }

        // 2. Update Product
        public bool UpdateProduct(int id,ProductModel product)
        {
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "UPDATE product SET name=@name, description=@description, purchase_price=@purchase_price, sales_price=@sales_price, discount=@discount WHERE id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", product.GetName());
                cmd.Parameters.AddWithValue("@description", product.getDescription());
                cmd.Parameters.AddWithValue("@purchase_price", product.GetsalesPrice());
                cmd.Parameters.AddWithValue("@sales_price", product.GetPurchasePrice());
                cmd.Parameters.AddWithValue("@discount", product.getDiscount());

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }

        // 3. View All Products
        public List<ProductModel> GetAllProducts()
        {
            List<ProductModel> list = new List<ProductModel>();
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "SELECT * FROM product";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ProductModel p = new ProductModel(
                        int.Parse(reader["id"].ToString()),
                        reader["name"].ToString(),
                        reader["description"].ToString(),
                        float.Parse(reader["purchase_price"].ToString()),
                        float.Parse(reader["sales_price"].ToString()),
                    int.Parse(reader["discount"].ToString())
                    );
                    list.Add(p);
                }
            }
            return list;
            
        }

        // 4. Delete Product
        public bool DeleteProduct(int id)
        {
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "DELETE FROM product WHERE id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        // 5. Search Product By Name
        public ProductModel SearchProductByName(string name)
        {
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "SELECT * FROM product WHERE name=@name";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", name);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                    // Chahe Datatype koi bi ho
                    //But jab Query se Data aye ga to use ToString me len ge aur Object man pass kra den ge 
                    // bas start man Initial_Datatype.parse lga den ge 
                    // Aur Initial_Datatype bi string ha to parse ni lgayen ge
                    ProductModel model = new ProductModel(
                        (int.Parse(reader["id"].ToString())),
                         (reader["name"].ToString()),
                         reader["description"].ToString(),
                         float.Parse(reader["purchase_price"].ToString()),
                         float.Parse(reader["sales_price"].ToString()),
                         float.Parse(reader["discount"].ToString())
                         /*
                         1) float  sales_Price = float.Parse(reader["sales_price"].ToString())
                         Is line ka mtlb ha ke Daytabase se string man data lo aur use 
                         float man convert kr ke use sales_Price man (as a float) store kr do.
                         2)float.Parse(reader["sales_price"].ToString())
                         Is line ka mtlb ha ke Daytabase se string man data lo aur use 
                         float man convert kr ke Constructor man se pass kr do
                          */

                         );
                    return model;
                      
                }
            }
            return null;
        }

        // 6. (Extra) Get All Products by Customer ID (if relationship exists)
        /*
        public List<ProductModel> GetProductsByCustomerId(int customerId)
        {
            List<ProductModel> list = new List<ProductModel>();
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "SELECT p.* FROM product p INNER JOIN customer_products cp ON p.id = cp.product_id WHERE cp.customer_id = @customer_id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@customer_id", customerId);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ProductModel p = new ProductModel(
                        int.Parse(reader["id"].ToString()),
                        reader["name"].ToString(),
                        reader["description"].ToString(),
                        int.Parse(reader["purchase_price"].ToString()),
                        int.Parse(reader["sales_price"].ToString())
                        );                    
                    list.Add(p);
                }
            }
            return list;
        }
        */


    }
}
