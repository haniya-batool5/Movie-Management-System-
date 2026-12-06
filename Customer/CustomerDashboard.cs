using Project_in_c_.Movies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_in_c_.Customer
{
    public partial class CustomerDashboard : Form
    {
        MovieService movieservice=new   MovieService();
        public CustomerDashboard()
        {
            InitializeComponent();
            LoadMovies();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void LoadMovies()
        {
            flpMovies.Controls.Clear();
            List<MovieModel> movies = movieservice.ShowMoviesByGenre();
            foreach(MovieModel movie in movies)
            {
              
            }
        }
    }
}
