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
    public partial class frmGoodsReceipt : Form
    {
        ProductBLL productBLL = new ProductBLL();
        GoodsReceiptBLL goodsReceiptBLL = new GoodsReceiptBLL();
        private int selectedProductID = 0;
        public frmGoodsReceipt()
        {
            InitializeComponent();
        }
        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            dgvProductSearch.DataSource = productBLL.FindProducts(txtSearchProduct.Text);
        }

        private void dgvProductSearch_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProductSearch.Rows[e.RowIndex];
                selectedProductID = Convert.ToInt32(row.Cells["ProductID"].Value);
                txtSelectedProduct.Text = row.Cells["ProductName"].Value.ToString();
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            int quantity = (int)numQuantity.Value;
            int employeeID = CurrentUser.EmployeeID; // Get ID from the logged-in user session

            string result = goodsReceiptBLL.AddGoodsReceipt(selectedProductID, employeeID, quantity);
            MessageBox.Show(result);

            // Clear the form for the next entry
            if (result.Contains("successfully"))
            {
                txtSearchProduct.Text = "";
                txtSelectedProduct.Text = "";
                numQuantity.Value = 1;
                selectedProductID = 0;
                dgvProductSearch.DataSource = null;
            }
        }
        
    }
}
