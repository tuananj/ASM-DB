using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreXManagementSolution.DAL
{
    public class GoodsReceiptDAL : DBConnect
    {
        // Use a transaction to ensure data integrity
        public bool CreateGoodsReceipt(int productID, int employeeID, int quantity)
        {
            SqlTransaction transaction = null;
            try
            {
                _conn.Open();
                transaction = _conn.BeginTransaction();

                // Step 1: Insert into GoodsReceipts table
                string sqlReceipt = "INSERT INTO GoodsReceipts (ProductID, EmployeeID, Quantity) VALUES (@ProductID, @EmployeeID, @Quantity)";
                SqlCommand cmdReceipt = new SqlCommand(sqlReceipt, _conn, transaction);
                cmdReceipt.Parameters.AddWithValue("@ProductID", productID);
                cmdReceipt.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmdReceipt.Parameters.AddWithValue("@Quantity", quantity);
                cmdReceipt.ExecuteNonQuery();

                // Step 2: Update the inventory in the Products table
                string sqlUpdateStock = "UPDATE Products SET InventoryQuantity = InventoryQuantity + @Quantity WHERE ProductID = @ProductID";
                SqlCommand cmdUpdateStock = new SqlCommand(sqlUpdateStock, _conn, transaction);
                cmdUpdateStock.Parameters.AddWithValue("@Quantity", quantity);
                cmdUpdateStock.Parameters.AddWithValue("@ProductID", productID);
                cmdUpdateStock.ExecuteNonQuery();

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction?.Rollback();
                return false;
            }
            finally
            {
                _conn.Close();
            }
        }
    }
}
