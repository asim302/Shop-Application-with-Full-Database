using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Mail;
using Layered_Programming_Shop.Order;
using System.Data.SqlClient;
using Shop_With_Full_Database;

namespace Layered_Programming_Shop.Customer
{
    internal class OrderRepoDatabse
    {
        public void AddinTable(OrderModel model)
        {
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "insert into orders (customer_name,contact,adress,order_items) values (@customer_name,@contact,@adress,@items_Array)";
                SqlCommand cmd = new SqlCommand(query, con);
                //Add Parameters in Sql Query
                cmd.Parameters.AddWithValue("@customer_name", model.GetCustomerName());
                cmd.Parameters.AddWithValue("@contact", model.GetContact());
                cmd.Parameters.AddWithValue("@adress", model.GetAdress());
                List<string> AllItems_in_One_String= model.OrderItemToString(model.orderItems);
                /*
                 Sare orderItems ke Objects ko se pehle line by line hi line
                ek string ki list man convert kr do
                OUTPUT: P1_Name,Quantity,Sale_Price
                
               */
                string joinedItems = string.Join(",", AllItems_in_One_String);
                /*
                 Then Convert list to single string
                 Phir String List se Ek JoinedItems string man convert kr do
                OUTPUT: (P1_Name),(Quantity),(Sale_Price),(P2_Name),(Quantity),(Sale_Price)
                //Jitne bi Items han ise trah ek line man save ho jayen ge
                 */
                cmd.Parameters.AddWithValue("@items_Array", string.Join(",", joinedItems));
                // Aur Akhir man is Sari Ek line ko items_Array wale Column man rakh do.

                /*Alternative
               cmd.Parameters.AddWithValue("@items_list", model.OrderItemToString(model.orderItems));
                */
                //For Reading Data from Table
                //SqlDataReader dataReader = command.ExecuteReader();
                int affectedRows = cmd.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("order is Added..");
                }
                else
                {
                    Console.WriteLine("order is not Added!!");
                }

            }
        }
        public bool UpdateFromTable(int id, OrderModel order)
        {
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "update orders set customer_name= @customer_name ,contact= @contact, adress = @adress  where id = @id ";
                SqlCommand command = new SqlCommand(query, con);
                //Add Parameters in Sql Query
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@customer_name", order.GetCustomerName());
                command.Parameters.AddWithValue("@contact", order.GetContact());
                command.Parameters.AddWithValue("@adress", order.GetAdress());
                //For Reading Data  from Table
                //SqlDataReader dataReader = command.ExecuteReader();
                int affectedRows = command.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("order Is Updated Sucessfully..");
                    return true;
                }
                else
                {
                    Console.WriteLine("order Is not Updated ..");
                    return false;
                }

            }
        }
        public bool DeleteFromTable(int id)
        {
            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "delete from orders where id= @id";
                SqlCommand command = new SqlCommand(query, con);
                command.Parameters.AddWithValue("id", id);
                int affectedRows = command.ExecuteNonQuery();
                if (affectedRows > 0)
                {
                    Console.WriteLine("order Is Deleted Sucessfully..");

                    return true;
                }
                else
                {
                    Console.WriteLine("Sorry! order Is not Deleted..");

                    return false;
                }
            }

        }
        public List<OrderModel> GetAllOrders()
        {
            // Ham ko JO List  Is Function se mile gi us man hmare paas string ki array hogi 
            List<OrderModel> orderModels = new List<OrderModel>();


            using (SqlConnection con = new SqlConnection(Util.DBConnection()))
            {
                con.Open();
                string query = "select * from orders";
                SqlCommand command = new SqlCommand(query, con);
                //Add Parameters in Sql Query
                //cmd.Parameters.AddWithValue("@name", customer.getName());
                SqlDataReader dataReader = command.ExecuteReader();
                while (dataReader.Read())  // dataReader har ek row ko read kre ga
                // Aur har row read kr ke True Return deta ha
                // aur jab use agli row null mile to wo false return kre ga aur loop break hojaye ga
                {

                    int id = int.Parse(dataReader["id"].ToString());
                    //string id2 = int.Parse((dataReader["id"]));
                    string c_name = dataReader["customer_name"].ToString();
                    string c_contact = dataReader["contact"].ToString();
                    string adress = dataReader["adress"].ToString();
                    string items_list = dataReader["order_items"].ToString();
                    string[] Allitems = items_list.Split(',');
                    // Ham DB ko data Ek string man den ge 
                    //But us se sare orders ka Data Ek string[] ki ARRAY man nikalen ge
                    OrderModel orderModel = new OrderModel(id,c_name, c_contact, adress, Allitems);
                    orderModels.Add(orderModel);
                }

            }

            return orderModels;
        }


    }
}

