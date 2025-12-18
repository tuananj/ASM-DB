using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreXManagementSolution.BLL
{
    public static class CurrentUser
    {
        public static int EmployeeID { get; set; }
        public static string EmployeeName { get; set; }
        public static string Role { get; set; }

        // Method to clear user data on logout
        public static void Clear()
        {
            EmployeeID = 0;
            EmployeeName = null;
            Role = null;
        }
    }
}
