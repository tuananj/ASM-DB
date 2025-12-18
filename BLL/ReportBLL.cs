using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreXManagementSolution.DAL;

namespace StoreXManagementSolution.BLL
{
    public class ReportBLL
    {
        ReportDAL dal = new ReportDAL();

        public DataTable GenerateSalesRevenueReport(DateTime startDate, DateTime endDate)
        {
            // Ensure the end date includes the entire day
            return dal.GetSalesRevenue(startDate, endDate.AddDays(1).AddTicks(-1));
        }

        public DataTable GenerateProfitByProductReport()
        {
            return dal.GetProfitByProduct();
        }

        public DataTable GenerateImportedProductsReport()
        {
            return dal.GetImportedProductQuantities();
        }
    }
}
