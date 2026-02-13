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
    public partial class SupplierConfirmedOrders : Form
    {
        private int supplierId;

        private GadgetWebService.GadgetWebServiceSoapClient client = new GadgetWebService.GadgetWebServiceSoapClient();


        public SupplierConfirmedOrders(int supplierId)
        {
            InitializeComponent();
            this.supplierId = supplierId;
        }

        private void SupplierConfirmedOrders_Load(object sender, EventArgs e)
        {
            LoadConfirmedOrders();
        }
        private void LoadConfirmedOrders()
        {
            try
            {
                var confirmedOrders = client.GetConfirmedOrdersBySupplier(supplierId);
                if (confirmedOrders != null)
                {
                    dgvSupplierConfirmedOrders.DataSource = confirmedOrders;
                }
                else
                {
                    MessageBox.Show("No confirmed orders found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading confirmed orders: " + ex.Message);
            }
        }
        private void dgvSupplierConfirmedOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
