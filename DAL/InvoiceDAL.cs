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
    public class InvoiceDAL : DBConnect
    {
        public int CreateInvoice(int customerID, int employeeID, decimal totalAmount, DataTable cart)
        {
            SqlTransaction transaction = null;
            int invoiceID = -1;

            try
            {
                _conn.Open();
                transaction = _conn.BeginTransaction();

                // Step 1: Insert into Invoices table and get the new InvoiceID
                string sqlInvoice = "INSERT INTO Invoices (CustomerID, EmployeeID, TotalAmount) VALUES (@CustomerID, @EmployeeID, @TotalAmount); SELECT SCOPE_IDENTITY();";
                SqlCommand cmdInvoice = new SqlCommand(sqlInvoice, _conn, transaction);
                cmdInvoice.Parameters.AddWithValue("@CustomerID", customerID);
                cmdInvoice.Parameters.AddWithValue("@EmployeeID", employeeID); // This will be the ID of the logged-in user
                cmdInvoice.Parameters.AddWithValue("@TotalAmount", totalAmount);

                invoiceID = Convert.ToInt32(cmdInvoice.ExecuteScalar());

                // Step 2: Loop through the cart (DataTable) and insert into InvoiceDetails
                foreach (DataRow row in cart.Rows)
                {
                    string sqlDetail = "INSERT INTO InvoiceDetails (InvoiceID, ProductID, Quantity, UnitPrice) VALUES (@InvoiceID, @ProductID, @Quantity, @UnitPrice)";
                    SqlCommand cmdDetail = new SqlCommand(sqlDetail, _conn, transaction);
                    cmdDetail.Parameters.AddWithValue("@InvoiceID", invoiceID);
                    cmdDetail.Parameters.AddWithValue("@ProductID", Convert.ToInt32(row["ProductID"]));
                    cmdDetail.Parameters.AddWithValue("@Quantity", Convert.ToInt32(row["Quantity"]));
                    cmdDetail.Parameters.AddWithValue("@UnitPrice", Convert.ToDecimal(row["UnitPrice"]));
                    cmdDetail.ExecuteNonQuery();

                    // Step 3: Update product stock
                    string sqlUpdateStock = "UPDATE Products SET InventoryQuantity = InventoryQuantity - @Quantity WHERE ProductID = @ProductID";
                    SqlCommand cmdUpdateStock = new SqlCommand(sqlUpdateStock, _conn, transaction);
                    cmdUpdateStock.Parameters.AddWithValue("@Quantity", Convert.ToInt32(row["Quantity"]));
                    cmdUpdateStock.Parameters.AddWithValue("@ProductID", Convert.ToInt32(row["ProductID"]));
                    cmdUpdateStock.ExecuteNonQuery();
                }

                // If all commands succeeded, commit the transaction
                transaction.Commit();
                return invoiceID;
            }
            catch (Exception)
            {
                // If any command fails, roll back the entire transaction
                try
                {
                    transaction?.Rollback();
                }
                catch (Exception) { /* Handle rollback error if necessary */ }
                return -1; // Return -1 to indicate failure
            }
            finally
            {
                _conn.Close();
            }
        }
    }
}
