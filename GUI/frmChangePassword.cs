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
    public partial class frmChangePassword : Form
    {
        EmployeeBLL employeeBLL = new EmployeeBLL();
        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            if (CurrentUser.Role != null)
            {
                txtUsername.Text = CurrentUser.EmployeeName; // Or CurrentUser.Username if you add it
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Call BLL to process the password change
            string result = employeeBLL.UpdatePassword(CurrentUser.EmployeeID, newPassword, confirmPassword);

            MessageBox.Show(result);

            // If successful, close this form
            if (result.Contains("successfully"))
            {
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
