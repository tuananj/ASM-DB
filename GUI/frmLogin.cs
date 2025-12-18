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
using StoreXManagementSolution.GUI;

namespace StoreXManagementSolution
{
    public partial class frmLogin : Form
    {
        EmployeeBLL bll = new EmployeeBLL();
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Basic input validation
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Call the BLL to process the login
            string result = bll.ProcessLogin(username, password);

            switch (result)
            {
                case "Admin":
                    MessageBox.Show($"Login successful. Welcome, {CurrentUser.EmployeeName}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmMainAdmin mainAdminForm = new frmMainAdmin();
                    mainAdminForm.Show();
                    this.Hide();
                    break;

                case "Sales":
                    MessageBox.Show($"Login successful. Welcome, {CurrentUser.EmployeeName}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmMainSales mainSalesForm = new frmMainSales(); // Assume you have created this form
                    mainSalesForm.Show();
                    this.Hide();
                    break;

                case "Warehouse":
                    MessageBox.Show($"Login successful. Welcome, {CurrentUser.EmployeeName}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmMainWarehouse mainWarehouseForm = new frmMainWarehouse(); // Assume you have created this form
                    mainWarehouseForm.Show();
                    this.Hide();
                    break;

                case "ChangePassword":
                    MessageBox.Show("This is your first login. You must change your password to continue.", "Action Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmChangePassword changePasswordForm = new frmChangePassword();
                    changePasswordForm.ShowDialog(); // Use ShowDialog to force user to complete this task
                                                     // After changing password, you might want to log them out to log in again
                    CurrentUser.Clear();
                    break;
                default:
                    // Handle other error cases
                    MessageBox.Show(result, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
