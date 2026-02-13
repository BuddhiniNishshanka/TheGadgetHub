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
    public partial class GiveQuote : Form
    {
        private int supplierId;
        private GadgetWebService.GadgetWebServiceSoapClient client = new GadgetWebService.GadgetWebServiceSoapClient();
        public GiveQuote(int supplierId)
        {
            InitializeComponent();
            this.supplierId = supplierId;
        }

        private void GiveQuote_Load(object sender, EventArgs e)
        {
            LoadPendingOrders();
        }
        private void LoadPendingOrders()
        {
            {
                var allOrders = client.GetOrdersBySupplier(supplierId);
                var pendingOrders = allOrders.Where(o => o.Status == "Requested").ToList();

                dgvOrders.AutoGenerateColumns = true;
                dgvOrders.DataSource = pendingOrders;
            }
        }
        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtUnitPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSubmitQuote_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order to quote.");
                return;
            }

            if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out decimal unitPrice))
            {
                MessageBox.Show("Enter a valid unit price.");
                return;
            }

            int orderId = Convert.ToInt32(dgvOrders.SelectedRows[0].Cells["OrderID"].Value);

            try
            {
                int result = client.AddQuote(orderId, supplierId, unitPrice);

                if (result > 0)
                {
                    client.UpdateOrderStatus(orderId, "Quoted");
                    MessageBox.Show("Quote submitted successfully.");
                    txtUnitPrice.Clear();
                    LoadPendingOrders();
                }
                else
                {
                    MessageBox.Show("Failed to submit quote.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to submit quote: " + ex.Message);
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPendingOrders();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
