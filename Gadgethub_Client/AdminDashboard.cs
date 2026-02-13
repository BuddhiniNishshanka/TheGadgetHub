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
    public partial class AdminDashboard : Form
    {
        private GadgetWebService.Suppliers loggedSupplier;
        public AdminDashboard()
        {
            InitializeComponent();

        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {

            CreateOrder createOrderForm = new CreateOrder(); 
            createOrderForm.Show();
            this.Hide(); 
        }
        
        private void btnConfirmOrders_Click(object sender, EventArgs e)
        {
            ConfirmOrders createOrderForm = new ConfirmOrders(); 
            createOrderForm.Show();
            this.Hide(); 
        }
       
        private void btnViewConfirmedOrders_Click(object sender, EventArgs e)
        {
            AdminConfirmedOrders createOrderForm = new AdminConfirmedOrders();
            createOrderForm.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1(); // Create instance of login form
            loginForm.Show();              // Show the login form
            this.Close();

        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Requestbtn_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            SupplierRegistration registrationForm = new SupplierRegistration();
            registrationForm.Show();
        }
    }
}
