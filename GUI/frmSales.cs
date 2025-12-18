using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StoreXManagementSolution.BLL;

namespace StoreXManagementSolution.GUI
{
    public partial class frmSales : Form
    {
        CustomerBLL customerBLL = new CustomerBLL();
        ProductBLL productBLL = new ProductBLL();
        InvoiceBLL invoiceBLL = new InvoiceBLL();

        DataTable cart = new DataTable();
        public frmSales()
        {
            InitializeComponent();
        }

        private void frmSales_Load(object sender, EventArgs e)
        {
            cart.Columns.Add("ProductID", typeof(int));
            cart.Columns.Add("ProductName", typeof(string));
            cart.Columns.Add("Quantity", typeof(int));
            cart.Columns.Add("UnitPrice", typeof(decimal));
            cart.Columns.Add("SubTotal", typeof(decimal), "Quantity * UnitPrice"); // Computed column

            dgvCart.DataSource = cart;

            lblEmployeeName.Text = CurrentUser.EmployeeName;
        }

        private void btnFindCustomer_Click(object sender, EventArgs e)
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone)) return;

            DataTable dt = customerBLL.FindCustomer(phone);
            if (dt != null && dt.Rows.Count > 0)
            {
                txtCustomerID.Text = dt.Rows[0]["CustomerID"].ToString();
                txtCustomerName.Text = dt.Rows[0]["CustomerName"].ToString();
            }
            else
            {
                MessageBox.Show("Customer not found.");
                txtCustomerID.Text = "";
                txtCustomerName.Text = "";
            }
        }

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearchProduct.Text.Trim();
            dgvProductSearch.DataSource = productBLL.FindProducts(keyword);
        }

        
        private void UpdateTotalAmount()
        {
            decimal total = 0;
            foreach (DataRow row in cart.Rows)
            {
                total += Convert.ToDecimal(row["SubTotal"]);
            }
            txtTotalAmount.Text = total.ToString("N2"); // Format as number with 2 decimal places
        }

        private void dgvCart_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvCart.Columns["Quantity"].Index)
            {
                UpdateTotalAmount();
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow != null)
            {
                dgvCart.Rows.Remove(dgvCart.CurrentRow);
                UpdateTotalAmount();
            }
        }

        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            int customerID;
            if (!int.TryParse(txtCustomerID.Text, out customerID))
            {
                MessageBox.Show("Please select a customer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // TODO: Get real EmployeeID from login session
            int employeeID = CurrentUser.EmployeeID;
            decimal totalAmount = decimal.Parse(txtTotalAmount.Text);

            string result = invoiceBLL.CreateNewInvoice(customerID, employeeID, totalAmount, cart);

            MessageBox.Show(result);

            if (result.Contains("successfully"))
            {
                btnSaveInvoice.Enabled = false;
            }
        }

        private void btnNewInvoice_Click(object sender, EventArgs e)
        {
            cart.Clear();
            txtCustomerID.Text = "";
            txtCustomerName.Text = "";
            txtCustomerPhone.Text = "";
            txtTotalAmount.Text = "0.00";
            lblInvoiceID.Text = "NEW";
            btnSaveInvoice.Enabled = true;
        }

        private void dgvProductSearch_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            // Get data from the selected row in the product search grid
            DataGridViewRow selectedRow = dgvProductSearch.Rows[e.RowIndex];
            int productID = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);
            string productName = selectedRow.Cells["ProductName"].Value.ToString();
            decimal unitPrice = Convert.ToDecimal(selectedRow.Cells["SellingPrice"].Value);
            int stock = Convert.ToInt32(selectedRow.Cells["InventoryQuantity"].Value);

            // --- [SỬA LỖI 2] Added Validation: Check if the product is out of stock ---
            if (stock <= 0)
            {
                MessageBox.Show($"Product '{productName}' is out of stock and cannot be added.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop execution
            }

            // --- [SỬA LỖI 1] Added Declaration: Declare the 'existingRowInCart' variable ---
            // Check if the product already exists in the cart (the 'cart' DataTable)
            DataRow existingRowInCart = cart.Select($"ProductID = {productID}").FirstOrDefault();

            if (existingRowInCart != null)
            {
                // If the product is already in the cart, we increase its quantity
                int quantityInCart = (int)existingRowInCart["Quantity"];

                // --- Added Validation: Check if adding one more would exceed stock ---
                if (quantityInCart + 1 > stock)
                {
                    MessageBox.Show($"Cannot add more of '{productName}'. Quantity in cart ({quantityInCart}) has reached the available stock level ({stock}).", "Stock Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Stop execution
                }

                // If validation passes, increase the quantity
                existingRowInCart["Quantity"] = quantityInCart + 1;
            }
            else
            {
                // If the product is not in the cart, add it as a new row with quantity 1
                cart.Rows.Add(productID, productName, 1, unitPrice);
            }


            UpdateTotalAmount();
        }
    }
}
