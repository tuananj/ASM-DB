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
    public class Employee_DAL : DBConnect // We still inherit to get the connectionString  
    {
        // Method to check login credentials  
        public DataTable CheckLogin(string username)
        {
            // The 'using' block ensures the connection is always closed, even if an error occurs.  
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT EmployeeID, EmployeeName, Username, PasswordHash, Role, MustChangePassword FROM Employees WHERE Username = @Username AND IsActive = 1";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    try
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the exception or handle it as needed
                        throw new ApplicationException("An error occurred while checking login credentials.", ex);
                    }
                }
            }
        }

        // Method to get all employees  
        public DataTable GetAllEmployees()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT EmployeeID, EmployeeName, Position, Username, Role, IsActive FROM Employees";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Method to insert a new employee  
        public bool InsertEmployee(string fullName, string position, string username, string passwordHash, string role)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Employees (EmployeeName, Position, Username, PasswordHash, Role) VALUES (@FullName, @Position, @Username, @PasswordHash, @Role)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Position", position);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                cmd.Parameters.AddWithValue("@Role", role);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method to update an existing employee  
        public bool UpdateEmployee(int employeeID, string fullName, string position, string role, bool isActive, string newPasswordHash = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var sqlBuilder = new StringBuilder("UPDATE Employees SET EmployeeName = @FullName, Position = @Position, Role = @Role, IsActive = @IsActive");
                if (!string.IsNullOrEmpty(newPasswordHash))
                {
                    sqlBuilder.Append(", PasswordHash = @PasswordHash, MustChangePassword = 0");
                }
                sqlBuilder.Append(" WHERE EmployeeID = @EmployeeID");

                SqlCommand cmd = new SqlCommand(sqlBuilder.ToString(), conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Position", position);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@IsActive", isActive);

                if (!string.IsNullOrEmpty(newPasswordHash))
                {
                    cmd.Parameters.AddWithValue("@PasswordHash", newPasswordHash);
                }
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Method to search for employees  
        public DataTable SearchEmployees(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "SELECT EmployeeID, EmployeeName, Position, Username, Role, " +
                    "IsActive FROM Employees WHERE EmployeeName LIKE @Keyword OR Username LIKE @Keyword OR Role LIKE @Keyword";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Method to change a password  
        public bool ChangePassword(int employeeID, string newPasswordHash)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sql = "UPDATE Employees SET PasswordHash = @PasswordHash, MustChangePassword = 0 WHERE EmployeeID = @EmployeeID";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                cmd.Parameters.AddWithValue("@PasswordHash", newPasswordHash);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool DeactivateEmployee(int employeeID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "UPDATE Employees SET IsActive = 0 WHERE EmployeeID = @EmployeeID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }
        public bool HardDeleteEmployee(int employeeID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // Using the DELETE statement to permanently remove the record
                    string sql = "DELETE FROM Employees WHERE EmployeeID = @EmployeeID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                    // ExecuteNonQuery returns the number of rows affected.
                    // If it's greater than 0, the deletion was successful.
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (SqlException ex)
                {
                    // This catch block is important to handle foreign key constraint violations.
                    // If the employee has created invoices, the database will prevent deletion.
                    // The error number 547 is for foreign key constraint violations.
                    if (ex.Number == 547)
                    {
                        // We can throw a custom, more user-friendly exception here,
                        // or just let the BLL handle the false return.
                        Console.WriteLine("Cannot delete employee because they have existing records (e.g., invoices).");
                    }
                    return false;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }
    }
}