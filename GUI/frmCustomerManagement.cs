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
    public partial class frmCustomerManagement : Form
    {
        // Create an instance of the Business Logic Layer for Customers
        private CustomerBLL customerBLL = new CustomerBLL();

        public frmCustomerManagement()
        {
            InitializeComponent();
        }

        // This event handler runs when the form is first loaded
        private void frmCustomerManagement_Load(object sender, EventArgs e)
        {
            LoadCustomersGrid();
        }

        /// <summary>
        /// Loads or reloads the active customer data into the DataGridView.
        /// </summary>
        private void LoadCustomersGrid()
        {
            dgvCustomers.DataSource = customerBLL.LoadAllCustomers();
        }

        /// <summary>
        /// Populates the detail controls when a user clicks a row in the DataGridView.
        /// </summary>
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the click is on a valid row
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerID.Text = row.Cells["CustomerID"].Value.ToString();
                txtCustomerName.Text = row.Cells["CustomerName"].Value.ToString();
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
            }
        }

        #region CRUD Button Click Events

        /// <summary>
        /// Handles the Add New button click to create a new customer.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string result = customerBLL.AddCustomer(txtCustomerName.Text, txtPhoneNumber.Text, txtAddress.Text);
            MessageBox.Show(result);
            LoadCustomersGrid(); // Refresh the grid to show the new customer
        }

        /// <summary>
        /// Handles the Update button click to modify an existing customer's details.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please select a customer to update.", "No Customer Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = customerBLL.EditCustomer(int.Parse(txtCustomerID.Text), txtCustomerName.Text, txtPhoneNumber.Text, txtAddress.Text);
            MessageBox.Show(result);
            LoadCustomersGrid(); // Refresh the grid to show the updated data
        }

        /// <summary>
        /// (NEW) Handles the Delete button click to deactivate a customer's profile.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 1. Validate that a customer is selected.
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please select a customer from the list to delete.", "No Customer Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Confirm the action with the user.
            string customerName = txtCustomerName.Text;
            DialogResult confirmation = MessageBox.Show($"Are you sure you want to deactivate the profile for '{customerName}'?", "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

            if (confirmation == DialogResult.Yes)
            {
                // 3. Call the Business Logic Layer to perform the deactivation.
                int customerID = int.Parse(txtCustomerID.Text);
                string result = customerBLL.DeleteCustomer(customerID);

                MessageBox.Show(result);

                // 4. If successful, refresh the UI.
                if (result.Contains("successfully"))
                {
                    LoadCustomersGrid(); // The deactivated customer will disappear from the grid.
                    ClearFields();
                }
            }
        }

        /// <summary>
        /// Handles the Clear Fields button click to reset the form.
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        #endregion

        /// <summary>
        /// Clears all input controls on the form.
        /// </summary>
        private void ClearFields()
        {
            txtCustomerID.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
        }

        /// <summary>
        /// Handles the live search functionality as the user types.
        /// </summary>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvCustomers.DataSource = customerBLL.FindCustomers(txtSearch.Text);
        }
    }
}
