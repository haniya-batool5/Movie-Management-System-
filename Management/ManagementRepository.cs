using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_in_c_.Management
{
    internal class ManagementRepository
    {
       
        private readonly string connectionString =
         @"Server=DESKTOP-OL5NOJ9\SQLEXPRESS;Database=MovieManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public void SaveLoginAttempt(string username, bool isSuccessful)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO dbo.ManagementLoginAttempt(Username, Status) " +
                               "VALUES (@Username, @Status)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Username", username);

                cmd.Parameters.AddWithValue("@Status",
                    isSuccessful ? "Successful" : "Failed");

                con.Open();
                cmd.ExecuteNonQuery();
            }

        }
       
    }
}
