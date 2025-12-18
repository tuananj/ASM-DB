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
    public class CustomerDAL : DBConnect
    {
        /// <summary>
        /// Finds an active customer by their phone number.
        /// </summary>
        /// <param name="phoneNumber">The phone number to search for.</param>
        /// <returns>A DataTable with the customer's info if found, otherwise an empty DataTable.</returns>
        public DataTable FindCustomerByPhone(string phoneNumber)
        {
            // Apply the 'using' pattern for safe connection management.
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // MODIFIED: Added "AND IsActive = 1" to ensure we only find active customers.
                    string sql = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers WHERE PhoneNumber = @PhoneNumber AND IsActive = 1";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
                catch (Exception)
                {
                    return null;
                }
            } // Connection is automatically closed by the 'using' block.
        }

        /// <summary>
        /// Retrieves all active customers from the database.
        /// </summary>
        /// <returns>A DataTable containing all active customers.</returns>
        public DataTable GetAllCustomers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // MODIFIED: This query now correctly filters for active customers.
                    string sql = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers WHERE IsActive = 1";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
                catch { return null; }
            }
        }

        /// <summary>
        /// Inserts a new customer into the database.
        /// </summary>
        public bool InsertCustomer(string name, string phone, string address)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO Customers (CustomerName, PhoneNumber, Address) VALUES (@Name, @Phone, @Address)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        /// <summary>
        /// Updates an existing customer's information.
        /// </summary>
        public bool UpdateCustomer(int id, string name, string phone, string address)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "UPDATE Customers SET CustomerName = @Name, PhoneNumber = @Phone, Address = @Address WHERE CustomerID = @ID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        /// <summary>
        /// Searches for active customers by a keyword in their name or phone number.
        /// </summary>
        public DataTable SearchCustomers(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // MODIFIED: Added "AND IsActive = 1" to exclude deactivated customers from search results.
                    string sql = "SELECT CustomerID, CustomerName, PhoneNumber, Address FROM Customers " +
                                 "WHERE (CustomerName LIKE @Keyword OR PhoneNumber LIKE @Keyword) AND IsActive = 1";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
                catch { return null; }
            }
        }

        /// <summary>
        /// "Soft deletes" a customer by setting their IsActive flag to 0.
        /// </summary>
        /// <param name="customerID">The ID of the customer to deactivate.</param>
        /// <returns>True if successful, otherwise false.</returns>
        public bool DeactivateCustomer(int customerID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "UPDATE Customers SET IsActive = 0 WHERE CustomerID = @CustomerID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception) { return false; }
            }
        }
    }
}
