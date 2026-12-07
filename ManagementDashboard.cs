using Project_in_c_.Customer;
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
    public partial class ManagementDasboard : Form
    {
        private readonly CustomerRepository repo = new CustomerRepository();
        private readonly CustomerService service = new CustomerService();
        private readonly MovieService movieService = new MovieService();

        public ManagementDasboard()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

            ApplyGradient();
            Loadpage();
            StyleDataGridView();
            StyleContainers();

        }
        private void StyleContainers()
        {
            // Replace panel1 / menuStrip1 with the real names from your Designer
            menuStrip1.BackColor = Color.Transparent;
            menuStrip1.RenderMode = ToolStripRenderMode.System;
        }

        private void StyleDataGridView()
        {
            dgvBookings.EnableHeadersVisualStyles = false;

            dgvBookings.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(216, 196, 243);

            dgvBookings.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            dgvBookings.DefaultCellStyle.BackColor =
                Color.FromArgb(248, 243, 255);

            dgvBookings.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(235, 225, 248);

            dgvBookings.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(190, 160, 225);

            dgvBookings.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvBookings.BackgroundColor = Color.FromArgb(235, 225, 248);
            dgvBookings.BorderStyle = BorderStyle.None;
            dgvBookings.GridColor = Color.FromArgb(190, 160, 225);
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.Dock = DockStyle.Fill;   // only if the grid is inside panel1
        }

        private void ApplyGradient()
        {
            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush =
                    new LinearGradientBrush(
                        this.ClientRectangle,
                        Color.FromArgb(248, 243, 255),
                        Color.FromArgb(216, 196, 243),
                        45F))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };

            this.Invalidate();
        }
        
        private void Loadpage()
        {
            lblName.Visible = false;
            txtSearchCustomer.Visible = false;
            btnSearch.Visible = false;
            lblRevenue.Visible = false;
            lblTotalRevenue.Visible = false;
            totalRevenue.Visible = false;
            txtDiscount.Visible = false;
            lblHeading.Visible = false;

            txtSearchCustomer.Clear();
            txtDiscount.Clear();

            dgvBookings.DataSource = null;
            dgvBookings.Rows.Clear();

        }

        private void viewAllBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Loadpage();

            List<CustomerModel> bookings = repo.GetAll();
            dgvBookings.AutoGenerateColumns = true;
            dgvBookings.DataSource = null;

            dgvBookings.DataSource = bookings;
            dgvBookings.ClearSelection();   
        }

        private void searchCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Loadpage();
            lblHeading.Visible = true;
            lblHeading.Text = "Search CUstomer";
            lblName.Visible = true;
            txtSearchCustomer.Visible = true;
            btnSearch.Visible = true;
            btnSearch.Text = "SEARCH";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (btnSearch.Text == "SEARCH")
            {
                string name = txtSearchCustomer.Text.Trim();
                CustomerModel customers = repo.GetCustomerByName(name);

                dgvBookings.DataSource = null;
                dgvBookings.DataSource = new List<CustomerModel> { customers };


                if (customers == null)
                {
                    MessageBox.Show("Customer not found!");
                }

                dgvBookings.ClearSelection();
            }
            else if (btnSearch.Text == "CANCEL")
            {
                string name = txtSearchCustomer.Text;
                if (service.CancelBooking(name))
                {
                    MessageBox.Show("BOOKING Cancel");

                }
                else
                {
                    MessageBox.Show("No data found");
                }
            }
            else if (btnSearch.Text == "CALCULATE")
            {
                string name = txtSearchCustomer.Text.Trim();

                if (!int.TryParse(txtDiscount.Text, out int discount))
                {
                    MessageBox.Show("Enter a valid discount!");
                    return;
                }
                string genre = movieService.FindGenre(name);
                if (movieService.ApplyingDiscount(name, genre, discount))
                {
                    MessageBox.Show("Discount applied to movie " + name);
                }
                else
                {
                    MessageBox.Show("Movie Not Found");
                }

            }

        }

        private void totalRevenue_Click(object sender, EventArgs e)
        {
            totalRevenue.Visible = true;
            float revenue = service.TotalRevenue();

            lblRevenue.Text = "Total Revenue: " + revenue.ToString("N2");
        }

        private void totalRevenueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Loadpage();
            lblHeading.Visible = true;
            lblHeading.Text = "Total Revenue";
            lblName.Visible = false;
            txtSearchCustomer.Visible = false;
            btnSearch.Visible = false;


            lblRevenue.Visible = true;
            lblTotalRevenue.Visible = true;
            totalRevenue.Visible = true;
        }

        private void cancelBookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Loadpage();
            lblHeading.Visible = true;
            lblHeading.Text = "Cancel Booking";
            lblName.Visible = true;
            txtSearchCustomer.Visible = true;
            btnSearch.Visible = true;
            btnSearch.Text = "CANCEL";


        }

        private void applyDiscountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Loadpage();
            lblHeading.Visible = true;
            lblHeading.Text = "Applying Discount";
            lblName.Visible = true;
            lblName.Text = "Enter Movie Name";
            txtSearchCustomer.Visible = true;
            btnSearch.Visible = true;

            lblRevenue.Text = "Enter Discount ";
            txtDiscount.Visible = true;
            lblRevenue.Visible = true;
            lblTotalRevenue.Visible = true;
            totalRevenue.Visible = false;
            btnSearch.Text = "CALCULATE";



        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void totalTicketSoldToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Loadpage();

            int[] counts = service.TicketsByAgeGroup();

            int total = counts[0] + counts[1] + counts[2];

            MessageBox.Show(
                "Total Tickets Sold: " + total +
                "\n\nChildren: " + counts[0] +
                "\nAdults: " + counts[1] +
                "\nSeniors: " + counts[2]
            );
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            LandingPage landing = new LandingPage();
            landing.Show();
        }

        private void ManagementDasboard_Load(object sender, EventArgs e)
        {
            this.Size = new Size(800, 400);
        
    }
    }

}