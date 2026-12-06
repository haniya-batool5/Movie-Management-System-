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
    public partial class TicketBooking : Form
    {
       private readonly  CustomerRepository repository=new CustomerRepository();
        private readonly MovieService service = new MovieService();
        private readonly HallService HallService = new HallService();
        public TicketBooking()
        {
            InitializeComponent();
        }

        private void cmbGenre_SelectedIndexChanged(object sender, EventArgs e) //getting the per genre movies

        {
            cmbMovie.Items.Clear();

            if (cmbGenre.SelectedItem == null) return;

            string genre = cmbGenre.SelectedItem.ToString();

            List<MovieModel> movies = service.ShowMoviesByGenre(genre);
            if (movies == null) return;

            foreach (MovieModel movie in movies)
            {
                cmbMovie.Items.Add(movie.name);
            }
            if (cmbMovie.Items.Count > 0)
                cmbMovie.SelectedIndex = 0; // optional: select the first movie
        }

        
        private void TicketBooking_Load(object sender, EventArgs e)
        {
            cmbGenre.DropDownStyle = ComboBoxStyle.DropDownList; // for genre movie displaying

            List<string> genres = service.ShowGenreList();

            cmbGenre.Items.Clear();
            foreach (string g in genres)
            {
                cmbGenre.Items.Add(g);
            }

            cmbHall.DropDownStyle = ComboBoxStyle.DropDownList; // for hall displaying
            cmbHall.Items.Clear();
           
            foreach (HallModel h in HallService.GetAll())
            {
                int seats = HallService.GetSeatsLeft(h.name);
                cmbHall.Items.Add(h.name + " - " + seats + " seats");   
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

        }

        private void cmbMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMovie.SelectedItem == null) return;

            float price = service.FindPrice(cmbMovie.Text, cmbGenre.Text);

            if (price != -1)
            {
                txtPrice.Text = price.ToString();
            }
            else
            {
                txtPrice.Clear();
                MessageBox.Show("Movie not found!");
            }
            
        }
       
        private void RefreshHalls()
        {
            string selectedHall = "";

            if (cmbHall.SelectedItem != null)
                selectedHall = cmbHall.Text.Split('-')[0].Trim();

            cmbHall.Items.Clear();

            foreach (HallModel h in HallService.GetAll())
            {
                int seats = HallService.GetSeatsLeft(h.name);

                cmbHall.Items.Add(h.name + " - " + seats + " seats left");

                if (h.name == selectedHall)
                    cmbHall.SelectedIndex = cmbHall.Items.Count - 1;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
             txtName.Text=null;
            (txtAge.Text)=null;
            cmbMovie.Text=null;
            cmbGenre.Text=null;
           (txtPrice.Text)=null;
            cmbHall.Text = null; 

  
        }

        private void btnticket_Click(object sender, EventArgs e)
        {
            CustomerModel customer = new CustomerModel();

            customer.name = txtName.Text;
            customer.age = int.Parse(txtAge.Text);
            customer.moviename = cmbMovie.Text;
            customer.genre = cmbGenre.Text;
            customer.price = float.Parse(txtPrice.Text);
            customer.hall = cmbHall.Text;

            string hallname = cmbHall.Text.Split('-')[0].Trim();
            customer.hall = hallname;

            int seatsLeft = HallService.GetSeatsLeft(hallname);

            if (seatsLeft <= 0)
            {
                MessageBox.Show("No seats available!");
                return;
            }

            if (repository.Create(customer))
            {
                RefreshHalls();

                MessageBox.Show("Ticket Booked Successfully!");
            }
            else
            {
                MessageBox.Show("Booking failed!");
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            LandingPage landing = new LandingPage();
            landing.Show();
            this.Close();
        }
    }
}
