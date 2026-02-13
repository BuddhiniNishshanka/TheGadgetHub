using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Gadgethub_Client
{
    public partial class Form1 : Form
    {
        private GadgetWebService.GadgetWebServiceSoapClient client = new GadgetWebService.GadgetWebServiceSoapClient();
        public Form1()
        {
            InitializeComponent();
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void passwordTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void regSupplierBtn_Click(object sender, EventArgs e)
        {
            SupplierRegistration registrationForm = new SupplierRegistration();
            registrationForm.Show();

        }

        private void loginBtn_Click(object sender, EventArgs e)


        {
            string email = emailTxt.Text.Trim();
            string password = passwordTxt.Text.Trim();

            // Admin hardcoded login
            if (email == "A" && password == "1")
            {
                MessageBox.Show("Admin login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AdminDashboard adminDashboard = new AdminDashboard();
                adminDashboard.Show();
                this.Hide();
                return;
            }

          //  User hardcoded login
            if (email == "U" && password == "1")
            {
                MessageBox.Show("User login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                UserDashboard UserDashboard = new UserDashboard();
                UserDashboard.Show();
                this.Hide();
                return;
            }

            try
            {
                // Supplier login via web service
                var supplier = client.LoginSupplier(email, password);

                if (supplier != null && supplier.SupplierID > 0)
                {
                    MessageBox.Show("Distributor login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    SupplierDashboard supplierDashboard = new SupplierDashboard(supplier);
                    supplierDashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username and password. Please check your username and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while trying to log in:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void emailTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void regCustomerBtn_Click(object sender, EventArgs e)
        {
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

    
}

    



