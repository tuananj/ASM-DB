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
    public partial class frmReports : Form
    {
        ReportBLL reportBLL = new ReportBLL();
        public frmReports()
        {
            InitializeComponent();
        }

        private void btnGenerateRevenueReport_Click(object sender, EventArgs e)
        {
            DateTime startDate = dtpStartDate.Value;
            DateTime endDate = dtpEndDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("Start Date cannot be after End Date.", "Date Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvRevenue.DataSource = reportBLL.GenerateSalesRevenueReport(startDate, endDate);

            // Format headers for clarity
            if (dgvRevenue.Columns["SalesDate"] != null)
                dgvRevenue.Columns["SalesDate"].HeaderText = "Date";
            if (dgvRevenue.Columns["DailyRevenue"] != null)
            {
                dgvRevenue.Columns["DailyRevenue"].HeaderText = "Total Revenue";
                dgvRevenue.Columns["DailyRevenue"].DefaultCellStyle.Format = "N2"; // Format as number
            }
        }

        private void btnLoadProfitReport_Click(object sender, EventArgs e)
        {
            dgvProfit.DataSource = reportBLL.GenerateProfitByProductReport();

            if (dgvProfit.Columns["ProductName"] != null)
                dgvProfit.Columns["ProductName"].HeaderText = "Product Name";
            if (dgvProfit.Columns["TotalSoldQuantity"] != null)
                dgvProfit.Columns["TotalSoldQuantity"].HeaderText = "Quantity Sold";
            if (dgvProfit.Columns["TotalProfit"] != null)
            {
                dgvProfit.Columns["TotalProfit"].HeaderText = "Total Profit";
                dgvProfit.Columns["TotalProfit"].DefaultCellStyle.Format = "N2";
            }
        }

        private void btnLoadImportedReport_Click(object sender, EventArgs e)
        {
            dgvImports.DataSource = reportBLL.GenerateImportedProductsReport();

            if (dgvImports.Columns["ProductName"] != null)
                dgvImports.Columns["ProductName"].HeaderText = "Product Name";
            if (dgvImports.Columns["TotalImportedQuantity"] != null)
                dgvImports.Columns["TotalImportedQuantity"].HeaderText = "Total Quantity Imported";
        }
    }
}
