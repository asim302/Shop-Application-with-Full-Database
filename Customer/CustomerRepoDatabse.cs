using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Mail;
// Database Libraries to Handle DB Functions
using System.Data.SqlClient;
using System.Collections.Specialized;
using Shop_With_Full_Database;
using Layered_Programming_Shop.Product;

namespace Layered_Programming_Shop.Customer
{
    internal class CustomerRepoDatabse
    {
        /*
        Global Variables = 
        Private Variables = sometimes Start With Underscore
        Private readonly Variables = Always Start With Underscore
         Local Variables = Always Start With Uppercase Letter
        Class Names: Always Start With Capital
        //____________________________________
        */
        //SqlConnection con = new SqlConnection();
        public bool AddinTable(CustomerModel customer)
        {

            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {

                con.Open();

                string query = "INSERT INTO customer (name, phone, age, adress) VALUES (@name, @phone, @age, @adress)";

                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@name", customer.getName());
                command.Parameters.AddWithValue("@phone", customer.getPhone());
                command.Parameters.AddWithValue("@age", customer.getAge());
                command.Parameters.AddWithValue("@adress", customer.getAdress());

                int rows = command.ExecuteNonQuery();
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
        public bool Update(int id,CustomerModel customer)
        {

            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "UPDATE customer SET name=@name, phone=@phone, age=@age, adress=@adress WHERE id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", customer.getName());
                cmd.Parameters.AddWithValue("@phone", customer.getPhone());
                cmd.Parameters.AddWithValue("@age", customer.getAge());
                cmd.Parameters.AddWithValue("@adress", customer.getAdress());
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

        //public bool View(CustomerModel customer)
        //{
        //    return true;

        //}

        public CustomerModel GetByName(string name)
        {
            CustomerModel model = null;
            using (SqlConnection connection = new SqlConnection(Util.DBConnection()))
            {
                connection.Open();
                string query = "SELECT * FROM customer WHERE name = @name";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", name);
                // Ab ham Product Model ka Object bna kar us man Query run kra den ge
                // Take Query ka output jo Ek row ya record hogi object man ajaye 

                SqlDataReader sqlDataReader = command.ExecuteReader();
                if (sqlDataReader.Read())
                {
                    /*
                      string n=sqlDataReader.GetString(1);
                    string phone=sqlDataReader.GetString(2);
                    string age=sqlDataReader.GetString(3);
                    string adress=sqlDataReader.GetString(4);
                     */
                    // sqlDataReader data ko thek data man convert nhi krta (isliye Exact data man khud convert kr lia kro)
                    string a = sqlDataReader["name"].ToString();
                    string b = sqlDataReader["phone"].ToString();
                    string c = sqlDataReader["age"].ToString();
                    string d = sqlDataReader["adress"].ToString();
                    //int age_in_int = Convert.ToInt32(sqlDataReader["age"]);


                    /*
                    int age_in_int= Convert.ToInt32(sqlDataReader["age"]);
                    Is ka mtlb ha ke ham sql se data leke kisi bi datatype man convert kr skte han..
                     */

                    model = new CustomerModel(a, b, c, d);

                }
                return model;
            }
        }
        public CustomerModel GetByID(int id)
        {
            CustomerModel model = null;
            using (SqlConnection connection = new SqlConnection(Util.DBConnection()))
            {
                connection.Open();
                string query = "SELECT * FROM customer WHERE id = @id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);
               
                SqlDataReader sqlDataReader = command.ExecuteReader();
                if (sqlDataReader.Read())
                {
                    
                    string a = sqlDataReader["name"].ToString();
                    string b = sqlDataReader["phone"].ToString();
                    string c = sqlDataReader["age"].ToString();
                    string d = sqlDataReader["adress"].ToString();
                    //int age_in_int = Convert.ToInt32(sqlDataReader["age"]);


                    /*
                    int age_in_int= Convert.ToInt32(sqlDataReader["age"]);
                    Is ka mtlb ha ke ham sql se data leke kisi bi datatype man convert kr skte han..
                     */

                    model = new CustomerModel(a, b, c, d);

                }
                return model;
            }
        }
        public List<CustomerModel> GetAll()
        {
            List<CustomerModel> allcustomerModels = new List<CustomerModel>();

            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                //DB Connection ko Open kro
                con.Open();
                //Close Using Keyword Automatically kr de ga
                string query = " select * from Customer";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                //Database sa 
                while (reader.Read()) // Ye database se Ek row Read kr ke reader man store kr le ga aur tab tab read krta rhe ga jab tak ise agli row null nhi mile gi 
                 //jab ise agli row null mile gi tab ye break hojaye ga
                 
                {

                    int id = int.Parse(reader["id"].ToString());
                    string name = Convert.ToString(reader["name"]);
                    /* Name Variable man se Reader ki Row se Name uthao aur use is Variable man rakh do
                     (String man Convert kr ke)
                    */
                    string phone = Convert.ToString(reader["phone"]);
                    string age = Convert.ToString(reader["age"]);
                    string adress = Convert.ToString(reader["adress"]);
                    CustomerModel customer = new CustomerModel(id,name, phone, age, adress);
                    allcustomerModels.Add(customer);

                }
                return allcustomerModels;

            }
        }
        public bool DeleteCustomer(int id)
        {
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "delete from customer where id = @id ";
                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("@id", id);
                //Add Parameters in Sql Query
                //cmd.Parameters.AddWithValue("@name", customer.getName());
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
        }



    }



}
