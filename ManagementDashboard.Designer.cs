namespace Project_in_c_
{
    partial class ManagementDasboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.viewAllBookingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchCustomerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.totalRevenueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.totalTicketSoldToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelBookingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.applyDiscountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.lblHeading = new System.Windows.Forms.Label();
            this.txtSearchCustomer = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.totalRevenue = new System.Windows.Forms.Button();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Location = new System.Drawing.Point(0, 34);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1254, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewAllBookingToolStripMenuItem,
            this.searchCustomerToolStripMenuItem,
            this.totalRevenueToolStripMenuItem,
            this.totalTicketSoldToolStripMenuItem,
            this.cancelBookingToolStripMenuItem,
            this.applyDiscountToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1254, 34);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // viewAllBookingToolStripMenuItem
            // 
            this.viewAllBookingToolStripMenuItem.Font = new System.Drawing.Font("Stencil", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewAllBookingToolStripMenuItem.ForeColor = System.Drawing.Color.Purple;
            this.viewAllBookingToolStripMenuItem.Name = "viewAllBookingToolStripMenuItem";
            this.viewAllBookingToolStripMenuItem.Size = new System.Drawing.Size(217, 30);
            this.viewAllBookingToolStripMenuItem.Text = "View All Booking";
            this.viewAllBookingToolStripMenuItem.Click += new System.EventHandler(this.viewAllBookingToolStripMenuItem_Click);
            // 
            // searchCustomerToolStripMenuItem
            // 
            this.searchCustomerToolStripMenuItem.Font = new System.Drawing.Font("Stencil", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchCustomerToolStripMenuItem.ForeColor = System.Drawing.Color.Purple;
            this.searchCustomerToolStripMenuItem.Name = "searchCustomerToolStripMenuItem";
            this.searchCustomerToolStripMenuItem.Size = new System.Drawing.Size(223, 30);
            this.searchCustomerToolStripMenuItem.Text = "Search Customer";
            this.searchCustomerToolStripMenuItem.Click += new System.EventHandler(this.searchCustomerToolStripMenuItem_Click);
            // 
            // totalRevenueToolStripMenuItem
            // 
            this.totalRevenueToolStripMenuItem.Font = new System.Drawing.Font("Stencil", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalRevenueToolStripMenuItem.ForeColor = System.Drawing.Color.Purple;
            this.totalRevenueToolStripMenuItem.Name = "totalRevenueToolStripMenuItem";
            this.totalRevenueToolStripMenuItem.Size = new System.Drawing.Size(190, 30);
            this.totalRevenueToolStripMenuItem.Text = "Total Revenue";
            this.totalRevenueToolStripMenuItem.Click += new System.EventHandler(this.totalRevenueToolStripMenuItem_Click);
            // 
            // totalTicketSoldToolStripMenuItem
            // 
            this.totalTicketSoldToolStripMenuItem.Font = new System.Drawing.Font("Stencil", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalTicketSoldToolStripMenuItem.ForeColor = System.Drawing.Color.Purple;
            this.totalTicketSoldToolStripMenuItem.Name = "totalTicketSoldToolStripMenuItem";
            this.totalTicketSoldToolStripMenuItem.Size = new System.Drawing.Size(224, 30);
            this.totalTicketSoldToolStripMenuItem.Text = "Total Ticket Sold";
            this.totalTicketSoldToolStripMenuItem.Click += new System.EventHandler(this.totalTicketSoldToolStripMenuItem_Click);
            // 
            // cancelBookingToolStripMenuItem
            // 
            this.cancelBookingToolStripMenuItem.Font = new System.Drawing.Font("Stencil", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelBookingToolStripMenuItem.ForeColor = System.Drawing.Color.Purple;
            this.cancelBookingToolStripMenuItem.Name = "cancelBookingToolStripMenuItem";
            this.cancelBookingToolStripMenuItem.Size = new System.Drawing.Size(201, 30);
            this.cancelBookingToolStripMenuItem.Text = "Cancel Booking";
            this.cancelBookingToolStripMenuItem.Click += new System.EventHandler(this.cancelBookingToolStripMenuItem_Click);
            // 
            // applyDiscountToolStripMenuItem
            // 
            this.applyDiscountToolStripMenuItem.Font = new System.Drawing.Font("Stencil", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.applyDiscountToolStripMenuItem.ForeColor = System.Drawing.Color.Purple;
            this.applyDiscountToolStripMenuItem.Name = "applyDiscountToolStripMenuItem";
            this.applyDiscountToolStripMenuItem.Size = new System.Drawing.Size(199, 30);
            this.applyDiscountToolStripMenuItem.Text = "Apply Discount";
            this.applyDiscountToolStripMenuItem.Click += new System.EventHandler(this.applyDiscountToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Font = new System.Drawing.Font("Stencil", 8F);
            this.logoutToolStripMenuItem.ForeColor = System.Drawing.Color.Purple;
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(114, 30);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // dgvBookings
            // 
            this.dgvBookings.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(198)))), ((int)(((byte)(232)))));
            this.dgvBookings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Location = new System.Drawing.Point(0, 61);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.RowHeadersVisible = false;
            this.dgvBookings.RowHeadersWidth = 82;
            this.dgvBookings.RowTemplate.Height = 33;
            this.dgvBookings.Size = new System.Drawing.Size(1474, 298);
            this.dgvBookings.TabIndex = 2;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Stencil", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.Location = new System.Drawing.Point(592, 362);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(0, 32);
            this.lblHeading.TabIndex = 10;
            this.lblHeading.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtSearchCustomer
            // 
            this.txtSearchCustomer.Location = new System.Drawing.Point(598, 431);
            this.txtSearchCustomer.Name = "txtSearchCustomer";
            this.txtSearchCustomer.Size = new System.Drawing.Size(315, 31);
            this.txtSearchCustomer.TabIndex = 3;
            this.txtSearchCustomer.TextChanged += new System.EventHandler(this.txtSearchCustomer_TextChanged);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(327, 434);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(167, 50);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Enter Customer \r\n\r\n";
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(950, 415);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(170, 49);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblRevenue
            // 
            this.lblRevenue.AutoSize = true;
            this.lblRevenue.Location = new System.Drawing.Point(327, 475);
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.Size = new System.Drawing.Size(152, 25);
            this.lblRevenue.TabIndex = 6;
            this.lblRevenue.Text = "Total Revenue";
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Location = new System.Drawing.Point(604, 415);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(0, 25);
            this.lblTotalRevenue.TabIndex = 7;
            // 
            // totalRevenue
            // 
            this.totalRevenue.Location = new System.Drawing.Point(950, 465);
            this.totalRevenue.Name = "totalRevenue";
            this.totalRevenue.Size = new System.Drawing.Size(170, 45);
            this.totalRevenue.TabIndex = 8;
            this.totalRevenue.Text = "Click";
            this.totalRevenue.UseVisualStyleBackColor = true;
            this.totalRevenue.Click += new System.EventHandler(this.totalRevenue_Click);
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(598, 472);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(315, 31);
            this.txtDiscount.TabIndex = 9;
            // 
            // ManagementDasboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(198)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1254, 597);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.totalRevenue);
            this.Controls.Add(this.lblTotalRevenue);
            this.Controls.Add(this.lblRevenue);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtSearchCustomer);
            this.Controls.Add(this.dgvBookings);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimizeBox = false;
            this.Name = "ManagementDasboard";
            this.Text = "ManagementDasboard";
            this.Load += new System.EventHandler(this.ManagementDasboard_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem viewAllBookingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchCustomerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem totalRevenueToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem totalTicketSoldToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelBookingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem applyDiscountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.TextBox txtSearchCustomer;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Button totalRevenue;
        private System.Windows.Forms.TextBox txtDiscount;
    }
}