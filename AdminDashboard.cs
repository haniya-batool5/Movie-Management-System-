using Project_in_c_.Customer;
using Project_in_c_.Hall;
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
using System.Xml.Linq;

namespace Project_in_c_
{
    public partial class AdminDashboard : Form
    {
        private readonly MovieService movieService = new MovieService();
        private readonly CustomerRepository customerRepository = new CustomerRepository();
        private readonly HallService hall=new HallService();
        public AdminDashboard()
        {
            InitializeComponent();
            HideMovieControls();
            LoadDashboard();
        }
        private void LoadDashboard()
        {
            
            int movies = movieService.ShowAllMovies().Count;
            lblMovieCount.Text = movies.ToString();

           
            var bookings = customerRepository.GetAll();

            
            lblCustomerCount.Text = bookings.Count.ToString();

            
            float revenue = 0;

            foreach (var booking in bookings)
            {
                revenue += booking.price;
            }

            lblRevenueCount.Text = "Rs. " + revenue.ToString();
        }

        private void lblBookingCount_Click(object sender, EventArgs e)
        {

        }



        private void addMovieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideMovieControls();
            lblHeading.Text = "ADD MOVIE";
            lblMovieName.Text = "Enter Name";
            lblGenre.Text= "Enter Genre";
            lblPrice.Text = "Enter Price";
            btnSAVE.Text = "SAVE";
            lblMovieName.Visible = true;
            txtMovieName.Visible = true;

            lblGenre.Visible = true;
            txtGenre.Visible = true;

            lblPrice.Visible = true;
            txtPrice.Visible = true;
            btnSAVE.Visible = true;

        }

        private void deleteMovieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideMovieControls();
            lblHeading.Text = "DELETE MOVIE";
            lblMovieName.Text = "Enter Name";
            lblGenre.Text = "Enter Genre";
            btnSAVE.Text = "DELETE";

            lblMovieName.Visible = true;
            txtMovieName.Visible = true;

            lblGenre.Visible = true;
            txtGenre.Visible = true;

            lblPrice.Visible = false;
            txtPrice.Visible = false;
            btnSAVE.Visible = true;

        }

        private void updateMovieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideMovieControls();
            lblHeading.Text = "UPDATE MOVIE";
            lblMovieName.Text = "Enter Name";
            lblGenre.Text = "Enter New Name";
            lblPrice.Text = "Enter Price";
            btnSAVE.Text = "UPDATE";
            lblMovieName.Visible = true;
            txtMovieName.Visible = true;

            lblGenre.Visible = true;
            txtGenre.Visible = true;

            lblPrice.Visible = true;
            txtPrice.Visible = true;
            btnSAVE.Visible = true;


        }

        private void btnSAVE_Click(object sender, EventArgs e)
        {
            if (btnSAVE.Text == "SAVE")
            {
                string name = txtMovieName.Text;
                string genre = txtGenre.Text;
                if (!float.TryParse(txtPrice.Text, out float price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }
                MovieModel movie = new MovieModel(name, genre, price);
                string res = movieService.AddMovie(movie);
                if (res == "")
                {
                    MessageBox.Show("Movie Added Successfully");
                    LoadDashboard();
                    txtMovieName.Clear();
                    txtGenre.Clear();
                    txtPrice.Clear();
                }
                else
                {
                    MessageBox.Show(res);
                    txtMovieName.Clear();
                    txtGenre.Clear();
                    txtPrice.Clear();
                }
            }
            else if (btnSAVE.Text == "DELETE")
            {
                string movie = txtMovieName.Text;
                string genre = txtGenre.Text;

                if (movieService.DeleteMovie(movie, genre))
                {
                    MessageBox.Show("Movie deleted successfully");

                    LoadDashboard();
                    txtMovieName.Clear();
                    txtGenre.Clear();
                }
                else
                {
                    MessageBox.Show("Movie not found");
                    txtMovieName.Clear();
                    txtGenre.Clear();
                }
            }
            else if (btnSAVE.Text == "UPDATE")
            {
                string oldname = txtMovieName.Text;
                string newname = txtGenre.Text;
                string genre = movieService.FindGenre(oldname);
                if (!int.TryParse(txtPrice.Text, out int price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }
                if (movieService.UpdateMovie(oldname, newname, price, genre))
                {
                    MessageBox.Show("Movie UPDATED Successfully");
                    LoadDashboard();
                    txtMovieName.Clear();
                    txtGenre.Clear();
                    txtPrice.Clear();
                }
                else
                {
                    MessageBox.Show("Movie not found");
                    txtMovieName.Clear();
                    txtGenre.Clear();
                    txtPrice.Clear();
                }

            }
            else if (btnSAVE.Text == "ADD HALL")
            {
                string name = txtMovieName.Text;

                if (!int.TryParse(txtGenre.Text, out int capacity))
                {
                    MessageBox.Show("Enter a valid capacity.");
                    return;
                }

               string res= hall.AddHall(name, capacity);
                if(res == "")
                {
                    MessageBox.Show("Hall Added Successfully");
                    LoadDashboard();
                    txtMovieName.Clear();
                    txtGenre.Clear();
                }
                else
                {
                    MessageBox.Show(res);
                }

            }
            else if(btnSAVE.Text =="DELETE HALL")
            {
                string name = txtMovieName.Text;
                string res = hall.DeleteHall(name);
                if (res == "")
                {
                    MessageBox.Show("Hall Deleted Successfully");
                    LoadDashboard();
                    txtMovieName.Clear();
                }
                else
                {
                    MessageBox.Show(res);
                }
            }

        }

        private void HideMovieControls()
        {
            lblMovieName.Visible = false;
            txtMovieName.Visible = false;

            lblGenre.Visible = false;
            txtGenre.Visible = false;

            lblPrice.Visible = false;
            txtPrice.Visible = false;

            btnSAVE.Visible = false;
        }

        private void addHallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HideMovieControls();

            lblHeading.Text = "ADD HALL";

            lblMovieName.Text = "Enter Hall Name";
            lblGenre.Text = "Enter Hall Capacity";

            lblMovieName.Visible = true;
            txtMovieName.Visible = true;

            lblGenre.Visible = true;
            txtGenre.Visible = true;

            lblPrice.Visible = false;
            txtPrice.Visible = false;

            btnSAVE.Text = "ADD HALL";
            btnSAVE.Visible = true;
        }

        private void deleteHallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lblHeading.Text = "Delete HALL";

            lblMovieName.Text = "Enter Hall Name";
            btnSAVE.Text = "DELETE HALL";
            btnSAVE.Visible = true;

            lblMovieName.Visible = true;
            txtMovieName.Visible = true;

            lblPrice.Visible = false;
            txtPrice.Visible = false;

            lblGenre.Visible = false;
            txtGenre.Visible = false;
        }

        private void loginHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            LandingPage landing = new LandingPage();
            landing.Show();
        }
    }
}
