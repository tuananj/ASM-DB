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
    public partial class frmMainWarehouse : Form
    {
        public frmMainWarehouse()
        {
            InitializeComponent();
        }

        private void goodsReceiptToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGoodsReceipt receiptForm = new frmGoodsReceipt();
            receiptForm.Show();
        }

        private void productManagementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProductManagement productForm = new frmProductManagement(CurrentUser.Role);
            productForm.Show();
        }

        private void frmMainWarehouse_Load(object sender, EventArgs e)
        {

        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // 2. Proceed only if the user confirms.
            if (confirmation == DialogResult.Yes)
            {
                // 3. Clear the static session data. This is a critical security step.
                BLL.CurrentUser.Clear();

                // 4. Hide the current main form.
                this.Hide();

                // 5. Create a new instance of the login form and show it.
                frmLogin loginForm = new frmLogin();
                loginForm.Show();

                // 6. Ensure the application exits correctly when the login form is closed.
                loginForm.FormClosed += (s, args) => this.Close();
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to exit the application?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            // 2. If confirmed, terminate the application.
            if (confirmation == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
