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
    public partial class ManageProducts : Form
    {
        private int supplierId;
        private GadgetWebService.GadgetWebServiceSoapClient client = new GadgetWebService.GadgetWebServiceSoapClient();


        private List<GadgetWebService.Products> allProducts;
        public ManageProducts(int supplierId)
        {
            InitializeComponent();
            this.supplierId = supplierId;
        }

        private void ManageProducts_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }
        private void LoadProducts()
        {
            var productsFromService = client.GetProductsBySupplier(supplierId);

            if (productsFromService == null)
            {
                allProducts = new List<GadgetWebService.Products>();
            }
            else
            {
                allProducts = productsFromService.ToList();
            }

            dgvProducts.DataSource = allProducts;

            
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["Stock"].Value != null && int.TryParse(row.Cells["Stock"].Value.ToString(), out int stockValue))
                {
                    if (stockValue <= 3)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightCoral; 
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }

        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;

            var row = dgvProducts.SelectedRows[0];
            txtProductName.Text = row.Cells["ProductName"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
            txtStock.Text = row.Cells["Stock"].Value.ToString();

        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStock_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtProductName.Text.Trim();
            string description = txtDescription.Text.Trim();
            bool isValidStock = int.TryParse(txtStock.Text, out int stock);

            if (string.IsNullOrWhiteSpace(name) || !isValidStock || stock < 0)
            {
                MessageBox.Show("Please enter a valid product name and stock value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int result = client.InsertProduct(supplierId, name, description, stock);
            if (result > 0)
            {
                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadProducts();
            }
            else
            {
                MessageBox.Show("Failed to add product.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;

            int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);
            string name = txtProductName.Text.Trim();
            string description = txtDescription.Text.Trim();
            bool isValidStock = int.TryParse(txtStock.Text, out int stock);

            if (string.IsNullOrWhiteSpace(name) || !isValidStock || stock < 0)
            {
                MessageBox.Show("Please enter valid product details.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int result = client.UpdateProduct(productId, name, description, stock);
            if (result > 0)
            {
                MessageBox.Show("Product updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadProducts();
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0) return;

            int productId = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["ProductID"].Value);
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                int result = client.DeleteProduct(productId);
                if (result > 0)
                {
                    MessageBox.Show("Product deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadProducts();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();

        }
        private void ClearForm()
        {
            txtProductName.Clear();
            txtDescription.Clear();
            txtStock.Clear();
            dgvProducts.ClearSelection();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim().ToLower();

            if (allProducts == null || allProducts.Count == 0)
            {
                dgvProducts.DataSource = null;
                return;
            }

            if (string.IsNullOrEmpty(filter))
            {
                dgvProducts.DataSource = allProducts;
                return;
            }

            var filteredProducts = allProducts
                .Where(p => (p.ProductName != null && p.ProductName.ToLower().Contains(filter)) ||
                            (p.Description != null && p.Description.ToLower().Contains(filter)))
                .ToList();

            dgvProducts.DataSource = filteredProducts;
        }
    }
}
