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
    public partial class frmMainSales : Form
    {
        public frmMainSales()
        {
            InitializeComponent();
        }

        private void customerManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomerManagement customerForm = new frmCustomerManagement();
            customerForm.Show();
        }

        private void salesInvoicingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSales salesForm = new frmSales();
            salesForm.Show();
        }

        private void frmMainSales_Load(object sender, EventArgs e)
        {
            this.Text = $"Sales Dashboard - Welcome, {CurrentUser.EmployeeName}";
        }

        private void productManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProductManagement productForm = new frmProductManagement(CurrentUser.Role);
            productForm.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Clear the current user's session data
                CurrentUser.Clear();

                // Hide the current main form
                this.Hide();

                // Create and show a new instance of the login form
                frmLogin loginForm = new frmLogin();

                // When the login form is closed, the main form (and thus the application) should also close.
                loginForm.FormClosed += (s, args) => this.Close();

                loginForm.Show();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AskForExitConfirmation();
        }

        private void frmMainSales_FormClosing(object sender, FormClosingEventArgs e)
        {
            // We only want to ask for confirmation if the user initiated the close (e.g., by clicking 'X').
            // If we initiated it (e.g., after logging out), we don't need to ask again.
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                // If the user clicks 'No', we cancel the closing event.
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    // If 'Yes', exit the entire application.
                    Application.Exit();
                }
            }
        }
        private void AskForExitConfirmation()
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
