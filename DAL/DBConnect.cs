using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreXManagementSolution.DAL
{
    public class DBConnect
    {
        // Thay đổi chuỗi kết nối cho phù hợp với máy của bạn
        // Data Source: Tên Server SQL của bạn
        // Initial Catalog: Tên Database
        // Integrated Security=True: Dùng quyền Windows để đăng nhập
        protected static string connectionString = @"Data Source=LAPTOP-EH9OQ7GU\GU;Initial Catalog = StoreXManagement; Integrated Security = True";


        protected SqlConnection _conn = new SqlConnection(connectionString);
    }
}
