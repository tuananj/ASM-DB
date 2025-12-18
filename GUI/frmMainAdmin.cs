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
    public partial class frmMainAdmin : Form
    {
        public frmMainAdmin()
        {
            InitializeComponent();
        }

        private void employeeManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmployeeManagement employeeForm = new frmEmployeeManagement();
            employeeForm.Show();
        }

        private void productManagementToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmProductManagement productForm = new frmProductManagement(CurrentUser.Role);
            productForm.Show();
        }
        private void customerManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomerManagement customerForm = new frmCustomerManagement();
            customerForm.Show();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReports reportsForm = new frmReports();
            reportsForm.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // IMPORTANT: Clear the current user's session data
                CurrentUser.Clear();

                // Hide the current main form
                this.Hide();

                // Create and show a new instance of the login form
                frmLogin loginForm = new frmLogin();
                loginForm.Show();

                // When the login form is closed, the application should exit.
                // To handle this properly, add an event handler.
                loginForm.FormClosed += (s, args) => this.Close();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Ask for confirmation before exiting the entire application
            DialogResult result = MessageBox.Show("Are you sure you want to exit the application?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void goodsReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGoodsReceipt receiptForm = new frmGoodsReceipt();
            receiptForm.Show();
        }

        
    }
}
