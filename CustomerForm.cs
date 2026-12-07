using Project_in_c_.Movies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_in_c_
{
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
            this.ActiveControl = null;
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(200, 170, 235),
                Color.FromArgb(140, 100, 200),
                90f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
                =new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Action");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213,196,234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {

        }

        private void btnScienceFiction_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
               = new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Science Fiction");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }

        }

        private void btnHorror_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
               = new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Horror");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }

        }

        private void btnThriller_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
               = new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Thriller");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }
        }

        private void btnAnimation_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
               = new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Animation");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }
        }

        private void btnComedy_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
                  = new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Comedy");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }
        }

        private void btnCrime_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
               = new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Crime");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }
        }

        private void btnFantasy_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
              = new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Fantasy");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 150;
                lbl.Height = 100;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }
        }

        private void btnHistorical_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
              = new MovieService();
            List<MovieModel> movies = service.ShowMoviesByGenre("Historical");
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }
        }

        private void btnnone_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            flpMovies.Visible = true;
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            flpMovies.Controls.Clear();
            MovieService service
              = new MovieService();
            List<MovieModel> movies = service.ShowAllMovies();
            foreach (MovieModel movie in movies)
            {
                Label lbl = new Label();

                lbl.Text = movie.name + "\nPrice: " + movie.price;
                lbl.Width = 130;
                lbl.Height = 70;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Margin = new Padding(10);

                lbl.BackColor = Color.FromArgb(213, 196, 234);
                lbl.ForeColor = Color.Purple;
                lbl.Font = new Font("Stencil", 10, FontStyle.Regular);

                flpMovies.Controls.Add(lbl);
            }
        }


        private void btnbooking_Click(object sender, EventArgs e)
        {
            TicketBooking ticket = new TicketBooking();
            ticket.Show();
            this.Hide();
        }
    }
}
