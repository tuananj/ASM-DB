using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreXManagementSolution.DAL;

namespace StoreXManagementSolution.BLL
{
    public class EmployeeBLL
    {
        Employee_DAL dal = new Employee_DAL();

        // Corrected ProcessLogin method to fix the condition for checking account existence  
        public string ProcessLogin(string username, string password)
        {
            // 1. Check if the username exists and is active  
            DataTable dt = dal.CheckLogin(username);

            // Corrected condition: Check if no rows are returned  
            if (dt == null || dt.Rows.Count == 0)
            {
                return "Account does not exist or has been disabled.";
            }

            // 2. Hash the password provided by the user  
            string providedPasswordHash = Security.HashPassword(password);

            // 3. Get the hashed password from the database  
            string dbPasswordHash = dt.Rows[0]["PasswordHash"].ToString();

            // 4. Compare the two hashes  
            if (providedPasswordHash == dbPasswordHash)
            {
                // Login successful, set the current user session  
                CurrentUser.EmployeeID = Convert.ToInt32(dt.Rows[0]["EmployeeID"]);
                CurrentUser.EmployeeName = dt.Rows[0]["EmployeeName"].ToString();
                CurrentUser.Role = dt.Rows[0]["Role"].ToString();

                // Check if a password change is required  
                bool mustChange = (bool)dt.Rows[0]["MustChangePassword"];
                if (mustChange)
                {
                    return "ChangePassword"; // A special status indicating a password change is needed  
                }

                // Return the user's role on successful login  
                return CurrentUser.Role;
            }
            else
            {
                return "Incorrect password.";
            }
        }
        public DataTable LoadAllEmployees()
        {
            return dal.GetAllEmployees();
        }
        public string AddEmployee(string fullName, string position, string username, string password, string role)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                return "Full Name, Username, Password, and Role cannot be empty.";
            }

            // Hash the password before sending it to DAL
            string passwordHash = Security.HashPassword(password);

            if (dal.InsertEmployee(fullName, position, username, passwordHash, role))
            {
                return "Employee added successfully.";
            }
            else
            {
                // This could be due to a duplicate username or a database error
                return "Failed to add employee. The username might already exist.";
            }
        }
        public string EditEmployee(int employeeID, string fullName, string position, string role, bool isActive, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(role))
            {
                return "Full Name and Role cannot be empty.";
            }

            string newPasswordHash = null;
            // Only hash the password if a new one is provided
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                newPasswordHash = Security.HashPassword(newPassword);
            }

            if (dal.UpdateEmployee(employeeID, fullName, position, role, isActive, newPasswordHash))
            {
                return "Employee updated successfully.";
            }
            else
            {
                return "Failed to update employee.";
            }
        }
        public DataTable FindEmployees(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                // If the search box is empty, load all employees
                return dal.GetAllEmployees();
            }
            return dal.SearchEmployees(keyword);
        }
        public string UpdatePassword(int employeeID, string newPassword, string confirmPassword)
        {
            // Business logic validation
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return "New password cannot be empty.";
            }
            if (newPassword.Length < 6)
            {
                return "Password must be at least 6 characters long.";
            }
            if (newPassword != confirmPassword)
            {
                return "Passwords do not match.";
            }

            // Hash the new password
            string newPasswordHash = Security.HashPassword(newPassword);

            if (dal.ChangePassword(employeeID, newPasswordHash))
            {
                return "Password changed successfully. Please login again.";
            }
            else
            {
                return "Failed to change password. An error occurred.";
            }
        }
        //public string DeleteEmployee(int employeeID)
        //{
        //    // Business rule: Prevent a user from deleting their own account.
        //    if (employeeID == CurrentUser.EmployeeID)
        //    {
        //        return "Error: You cannot delete your own active account.";
        //    }

        //    if (dal.DeactivateEmployee(employeeID)) // dal là instance của EmployeeDAL
        //    {
        //        return "Employee account deactivated successfully.";
        //    }
        //    else
        //    {
        //        return "Failed to deactivate employee account.";
        //    }
        //}
        public string DeleteEmployee(int employeeID)
        {
            // Business rule: Prevent a user from deleting their own account.
            if (employeeID == CurrentUser.EmployeeID)
            {
                return "Error: You cannot delete your own active account.";
            }

            // Call the Data Access Layer to perform the hard delete
            if (dal.HardDeleteEmployee(employeeID))
            {
                return "Employee account has been permanently deleted.";
            }
            else
            {
                // This message will appear if the delete fails for any reason,
                // including foreign key constraints.
                return "Failed to delete employee. This may be because the employee is associated with existing invoices or other records.";
            }
        }
    }
}
