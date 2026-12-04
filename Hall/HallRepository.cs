using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer;

namespace Project_in_c_.Hall
{
    internal class HallRepository
    {
      

        private readonly string connectionString =
        @"Server=DESKTOP-OL5NOJ9\SQLEXPRESS;Database=MovieManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<HallModel> GetAll()
        {
            List<HallModel> halls = new List<HallModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Capacity FROM dbo.Hall";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    HallModel h = new HallModel();

                    h.name = reader["Name"].ToString();
                    h.capacity = Convert.ToInt32(reader["Capacity"]);

                    halls.Add(h);
                }

                reader.Close();
            }

            return halls;
        }
        public bool Create(HallModel h)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO dbo.Hall (Name, Capacity) " +
                               "VALUES (@Name, @Capacity)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", h.name);
                cmd.Parameters.AddWithValue("@Capacity", h.capacity);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(string name)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM dbo.Hall WHERE Name = @Name";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", name);

                con.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
