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
    public partial class ConfirmOrders : Form
    {
        private GadgetWebService.GadgetWebServiceSoapClient client = new GadgetWebService.GadgetWebServiceSoapClient();
        public ConfirmOrders()
        {
            InitializeComponent();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order to confirm.");
                return;
            }

            try
            {
                int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);
                int productId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["ProductID"].Value);
                int supplierId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["SupplierID"].Value);
                int quantity = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["Quantity"].Value);
                decimal unitPrice = Convert.ToDecimal(dgvOrders.SelectedRows[0].Cells["UnitPrice"].Value);

               
                int result = client.ConfirmOrderWeb(orderId, productId, supplierId, quantity, unitPrice);

                if (result > 0)
                {
                    MessageBox.Show("Order confirmed and saved!");
                    LoadOrders(); 
                }
                else
                {
                    MessageBox.Show("Failed to confirm order.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error confirming order: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard adminForm = new AdminDashboard();
            adminForm.Show();
            this.Hide();
        }

        private void ConfirmOrders_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var quotedOrdersWithPrice = client.GetQuotedOrdersWithUnitPrice();
                dgvOrders.AutoGenerateColumns = true;
                dgvOrders.DataSource = quotedOrdersWithPrice;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}