using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gadgethub_Client
{
    public partial class SupplierDashboard : Form
    {
        
        private GadgetWebService.Suppliers loggedSupplier;
        public SupplierDashboard(GadgetWebService.Suppliers supplier)
        {
            InitializeComponent();
            loggedSupplier = supplier;
            

        }
        private void SupplierDashboard_Load(object sender, EventArgs e)
        {
            welcomeLabel.Text = $"Welcome, {loggedSupplier.Username}!";
        }

        private void btnManageProducts_Click(object sender, EventArgs e)
        {
            ManageProducts form = new ManageProducts(loggedSupplier.SupplierID);
            form.ShowDialog();
        }
         
        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            SupplierOrdersList form = new SupplierOrdersList(loggedSupplier.SupplierID);
            form.ShowDialog();

        }

        private void btnGiveQuotes_Click(object sender, EventArgs e)
        {
            GiveQuote form = new GiveQuote(loggedSupplier.SupplierID);
            form.ShowDialog();

        }

        private void btnConfirmedOrders_Click(object sender, EventArgs e)
        {
            SupplierConfirmedOrders confirmedOrdersForm = new SupplierConfirmedOrders(loggedSupplier.SupplierID);
            confirmedOrdersForm.ShowDialog();

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1(); // Create instance of login form
            loginForm.Show();              // Show the login form
            this.Close();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void SupplierDashboard_Load_1(object sender, EventArgs e)
        {
            welcomeLabel.Text = $"Welcome, {loggedSupplier.Username}!";
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
