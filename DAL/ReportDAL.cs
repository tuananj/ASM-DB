using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreXManagementSolution.DAL
{
    public class ReportDAL : DBConnect
    {
        // Report 1: Get sales revenue over a specified period
        public DataTable GetSalesRevenue(DateTime startDate, DateTime endDate)
        {
            try
            {
                _conn.Open();
                // We group by the date part of InvoiceDate to aggregate sales per day
                string sql = @"
                SELECT 
                    CAST(InvoiceDate AS DATE) AS SalesDate, 
                    SUM(TotalAmount) AS DailyRevenue
                FROM 
                    Invoices
                WHERE 
                    InvoiceDate BETWEEN @StartDate AND @EndDate
                GROUP BY 
                    CAST(InvoiceDate AS DATE)
                ORDER BY 
                    SalesDate ASC";

                SqlCommand cmd = new SqlCommand(sql, _conn);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                _conn.Close();
            }
        }

        // Report 2: Get profit by product
        public DataTable GetProfitByProduct()
        {
            try
            {
                _conn.Open();
                // This query joins InvoiceDetails and Products to calculate profit for each product
                string sql = @"
                SELECT 
                    p.ProductName,
                    SUM(id.Quantity) AS TotalSoldQuantity,
                    SUM(id.Quantity * (id.UnitPrice - p.CostPrice)) AS TotalProfit
                FROM 
                    InvoiceDetails id
                JOIN 
                    Products p ON id.ProductID = p.ProductID
                GROUP BY 
                    p.ProductName
                ORDER BY
                    TotalProfit DESC";

                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                _conn.Close();
            }
        }

        // Report 3: Get imported product quantities
        public DataTable GetImportedProductQuantities()
        {
            try
            {
                _conn.Open();
                string sql = @"
                SELECT
                    p.ProductName,
                    SUM(gr.Quantity) AS TotalImportedQuantity
                FROM
                    GoodsReceipts gr
                JOIN
                    Products p ON gr.ProductID = p.ProductID
                GROUP BY
                    p.ProductName
                ORDER BY
                    p.ProductName";

                SqlDataAdapter da = new SqlDataAdapter(sql, _conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                _conn.Close();
            }
        }
    }

}
