using Microsoft.SqlServer;
using Project_in_c_.Movies;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Project_in_c_.Customer
{
    internal class CustomerRepository
    {
        private readonly string connectionString =
       @"Server=DESKTOP-OL5NOJ9\SQLEXPRESS;Database=MovieManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public CustomerRepository()
        {
        }

        public bool Create(CustomerModel customer)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO dbo.Customer(Name,Age,Price,Hall,MovieName,Genre)" + "VALUES (@Name,@Age,@Price,@Hall,@MovieName,@Genre)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", customer.name);
                cmd.Parameters.AddWithValue("@Age", customer.age);
                cmd.Parameters.AddWithValue("@Price", customer.price);
                cmd.Parameters.AddWithValue("@Hall", customer.hall);
                cmd.Parameters.AddWithValue("@MovieName", customer.moviename);
                cmd.Parameters.AddWithValue("@Genre", customer.genre);
                con.Open();
                int rowsaffected = cmd.ExecuteNonQuery();
                if (rowsaffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        }

        public bool Update(CustomerModel customer)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE dbo.Customer SET " +
                "Name=@Name, Age=@Age, Price=@Price, " +
                "Hall=@Hall, MovieName=@MovieName, Genre=@Genre "
                ;
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", customer.name);
                cmd.Parameters.AddWithValue("@Age", customer.age);
                cmd.Parameters.AddWithValue("@Price", customer.price);
                cmd.Parameters.AddWithValue("@Hall", customer.hall);
                cmd.Parameters.AddWithValue("@MovieName", customer.moviename);
                cmd.Parameters.AddWithValue("@Genre", customer.genre);
                con.Open();
                int rowsaffected = cmd.ExecuteNonQuery();
                if (rowsaffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        }

        public bool Delete(CustomerModel customer)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {

                string query = "DELETE FROM  dbo.Customer WHERE Name=@Name";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", customer.name);
                con.Open();
                int rowsaffected = cmd.ExecuteNonQuery();
                if (rowsaffected > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }
        public List<CustomerModel> GetAll()
        {
            List<CustomerModel> customers = new List<CustomerModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Age, MovieName, Price, Hall, Genre FROM dbo.Customer";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string name = reader["Name"].ToString();
                    int age = Convert.ToInt32(reader["Age"]);
                    string movieName = reader["MovieName"].ToString();
                    float price = Convert.ToSingle(reader["Price"]);
                    string hall = reader["Hall"].ToString();
                    string genre = reader["Genre"].ToString();

                    CustomerModel model = new CustomerModel(
                        name, age, movieName, price, hall, genre
                    );

                    customers.Add(model);
                }

                reader.Close();
            }

            return customers;
        }

        public CustomerModel GetCustomerByName(string name)
        {
            CustomerModel customer = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Age, MovieName, Price, Hall, Genre " +
                               "FROM dbo.Customer WHERE Name=@Name";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string customerName = reader["Name"].ToString();
                    int age = Convert.ToInt32(reader["Age"]);
                    string movieName = reader["MovieName"].ToString();
                    float price = Convert.ToSingle(reader["Price"]);
                    string hall = reader["Hall"].ToString();
                    string genre = reader["Genre"].ToString();

                    customer = new CustomerModel(
                        customerName, age, movieName, price, hall, genre
                    );
                }

                reader.Close();
            }

            return customer;
        }


    }
}
