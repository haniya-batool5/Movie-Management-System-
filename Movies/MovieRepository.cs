using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer;

namespace Project_in_c_.Movies
{
    internal class MovieRepository
    {
        private readonly string file="movie.txt";
        private readonly string connectionString =
        @"Server=DESKTOP-OL5NOJ9\SQLEXPRESS;Database=MovieManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public MovieRepository()
        {

        }
        public bool Create(MovieModel movie)
        {
            using(SqlConnection con=new SqlConnection(connectionString))
            {
                string query = "INSERT INTO dbo.Movie(Name,Genre,Price)" + "VALUES (@Name,@Genre,@Price)";
                SqlCommand cmd=new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name",movie.name);
                cmd.Parameters.AddWithValue("@Genre",movie.genre);
                cmd.Parameters.AddWithValue("@Price",movie.price);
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

        public bool Delete(string name,string genre)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM  dbo.Movie WHERE Name=@Name AND Genre=@Genre";
                SqlCommand cmd= new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Genre", genre);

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

        public bool Update(string oldName, string oldGenre, MovieModel movie)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "Update dbo.Movie SET NAME=@NAME,GENRE=@GENRE,PRICE=@PRICE WHERE Name=@OldName AND Genre=@OldGenre";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", movie.name);
                cmd.Parameters.AddWithValue("@Genre", movie.genre);
                cmd.Parameters.AddWithValue("@Price", movie.price);
                cmd.Parameters.AddWithValue("@OldName", oldName);
                cmd.Parameters.AddWithValue("@OldGenre", oldGenre);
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

        public List<MovieModel> GetAll()
        {
            List<MovieModel> movies= new List<MovieModel>();
            using(SqlConnection con= new SqlConnection(connectionString))
            {
                string query = "Select Name,Genre,Price FROM dbo.Movie";
                SqlCommand cmd= new SqlCommand(query, con);
                con.Open() ;
                SqlDataReader reader = cmd.ExecuteReader();
                while(reader.Read())
                {
                    string name = reader["Name"].ToString();
                    string genre = reader["Genre"].ToString();
                    float price = Convert.ToSingle(reader["Price"]);
                    MovieModel model = new MovieModel(name,genre,price);
                    movies.Add(model);
                }
                reader.Close();
            }
            return movies;
        }
        public MovieModel GetMovieByName(string name)
        {
            MovieModel movie = null;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Genre, Price FROM dbo.Movie WHERE Name=@Name";
                SqlCommand cmd=new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                con.Open() ;
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string Name = reader["Name"].ToString();
                    string genre = reader["Genre"].ToString();
                    float price = Convert.ToSingle(reader["Price"]);
                }
                reader.Close();
            }
            return movie;
        }
        public List<MovieModel> Load()
        {
            List <MovieModel> movies = new List<MovieModel>();
            using (StreamReader SR = new StreamReader(file))
            {
                string line;
                while ((line = SR.ReadLine()) != null)
                {
                    string[] part=line.Split(',');
                    MovieModel m1=new MovieModel();
                    m1.name= part[0].Trim();
                    m1.genre= part[1].Trim();
                    if (int.TryParse(part[2].Trim(), out int price))
                    {
                        m1.price = price;
                        movies.Add(m1);
                    }
                   
                }
            }
            return movies;
        }
        public void Save(List<MovieModel> movies)
        {
            using (StreamWriter SW = new StreamWriter(file, false))
                foreach (MovieModel m in movies)
                {
                    SW.WriteLine(m.name + "," + m.genre + "," + m.price);
                }
       }
    }
}
