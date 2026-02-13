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
    public partial class AdminConfirmedOrders : Form
    {
        private GadgetWebService.GadgetWebServiceSoapClient client = new GadgetWebService.GadgetWebServiceSoapClient();
        private List<GadgetWebService.ConfirmedOrders> allConfirmedOrders;

        public AdminConfirmedOrders()
        {
            InitializeComponent();
          
        }

        private void AdminConfirmedOrders_Load(object sender, EventArgs e)
        {
            LoadConfirmedOrders();
            
        }
        private void LoadConfirmedOrders()
        {
            try
            {
                allConfirmedOrders = client.GetAllConfirmedOrders().ToList();
                dgvConfirmed.DataSource = allConfirmedOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading confirmed orders: " + ex.Message);
            }
        }

private void dgvConfirmed_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            AdminDashboard adminForm = new AdminDashboard();
            adminForm.Show();
            this.Hide();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                dgvConfirmed.DataSource = allConfirmedOrders;
                return;
            }

            var filtered = allConfirmedOrders
                .Where(order =>
                    (!string.IsNullOrEmpty(order.CompanyName) && order.CompanyName.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(order.ProductName) && order.ProductName.ToLower().Contains(keyword)))
                .ToList();

            dgvConfirmed.DataSource = filtered;
        }
    }
    
}
