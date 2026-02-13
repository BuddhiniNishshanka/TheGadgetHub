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
    public partial class SupplierOrdersList : Form
    {
        private int supplierId;
        private GadgetWebService.FixItWebServiceSoapClient client = new GadgetWebService.FixItWebServiceSoapClient();

        public SupplierOrdersList(int supplierId)
        {
            InitializeComponent();
            this.supplierId = supplierId;
        }

        private void SupplierOrdersList_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }
        private void LoadOrders()
        {
            try
            {
                var allOrders = client.GetOrdersBySupplier(supplierId); 
                var pendingOrders = allOrders.Where(o => o.Status == "Requested").ToList(); 
                dgvOrders.DataSource = pendingOrders; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load orders: " + ex.Message);
            }
        }
        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
