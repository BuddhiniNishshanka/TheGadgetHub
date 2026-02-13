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
    public partial class CreateOrder : Form
    {
        private GadgetWebService.GadgetWebServiceSoapClient client = new GadgetWebService.GadgetWebServiceSoapClient();
        public CreateOrder()
        {
            InitializeComponent();
        }

        private void CreateOrder_Load(object sender, EventArgs e)
        {
            LoadSuppliers();

            if (cbSupplier.Items.Count > 0)
            {
                cbSupplier.SelectedValue = 1;
                LoadProducts(1);
            }

        }
        private void LoadSuppliers()
        {
            try
            {
                var suppliers = client.GetAllSuppliers();

               
                cbSupplier.DataSource = suppliers;
                cbSupplier.DisplayMember = "CompanyName";
                cbSupplier.ValueMember = "SupplierID";  
                cbSupplier.SelectedIndex = -1; 

                cbSupplier.SelectedIndexChanged += cbSupplier_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load suppliers: " + ex.Message);
            }
        }


        private void cbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
               
                dgvProducts.DataSource = null;

               
                var selectedSupplier = cbSupplier.SelectedItem as FixItServiceReference.Suppliers;
                if (selectedSupplier == null)
                {
                    
                    return;
                }

                int supplierId = selectedSupplier.SupplierID;

                LoadProducts(supplierId);
            }
        }
        private void LoadProducts(int supplierId)
        {
            try
            {
                var products = client.GetProductsBySupplier(supplierId);

                if (products == null || products.Count == 0)
                    {
                    MessageBox.Show("No products found for this supplier.");
                    return;
                }

                dgvProducts.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cbSupplier.SelectedIndex == -1 || dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select both a supplier and a product.");
                return;
            }

            int supplierId = (int)((FixItServiceReference.Suppliers)cbSupplier.SelectedItem).SupplierID;
            int productId = (int)dgvProducts.SelectedRows[0].Cells["ProductID"].Value;

            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            
            int stockAvailable = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["Stock"].Value);

            if (quantity > stockAvailable)
            {
                MessageBox.Show($"Not enough stock available. Only {stockAvailable} unit(s) in stock.", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FixItServiceReference.Orders newOrder = new FixItServiceReference.Orders
            {
                ProductID = productId,
                SupplierID = supplierId,
                Quantity = quantity,
                Status = "Requested"
            };

            try
            {
                int result = client.PlaceOrder(productId, supplierId, quantity, "Requested");

                if (result > 0)
                {
                    MessageBox.Show("Order created successfully.");
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Failed to create order.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            cbSupplier.SelectedIndex = -1;
            dgvProducts.DataSource = null;
            txtQuantity.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboard adminDashboard = new AdminDashboard();
            adminDashboard.Show();
            this.Hide();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
