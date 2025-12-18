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
    public class ProductDAL : DBConnect
    {
        /// <summary>
        /// Retrieves all available products from the database.
        /// </summary>
        /// <returns>A DataTable containing all products where IsAvailable is true.</returns>
        public DataTable GetAllProducts()
        {
            // Apply the 'using' pattern for consistent and safe connection management.
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // MODIFIED: Added "WHERE IsAvailable = 1" to only fetch active products.
                    // Also selected the IsAvailable column for potential UI logic.
                    string sql = "SELECT ProductID, ProductName, SellingPrice, CostPrice, InventoryQuantity, Description, ProductImage, IsAvailable FROM Products WHERE IsAvailable = 1";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
                catch (Exception)
                {
                    // In a real application, log the exception here.
                    return null;
                }
            } // The 'using' block automatically closes the connection, even if an error occurs.
        }

        /// <summary>
        /// Inserts a new product into the database.
        /// </summary>
        public bool InsertProduct(string name, decimal price, int quantity, string description, byte[] image)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO Products (ProductName, SellingPrice, InventoryQuantity, Description, ProductImage) VALUES (@Name, @Price, @Quantity, @Description, @Image)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Description", description);

                    SqlParameter imageParam = new SqlParameter("@Image", SqlDbType.VarBinary, -1);
                    imageParam.Value = image ?? (object)DBNull.Value; // Simplified null check
                    cmd.Parameters.Add(imageParam);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception) { return false; }
            }
        }

        /// <summary>
        /// Updates an existing product's details in the database.
        /// </summary>
        public bool UpdateProduct(int id, string name, decimal price, int quantity, string description, byte[] image)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "UPDATE Products SET ProductName = @Name, SellingPrice = @Price, InventoryQuantity = @Quantity, " +
                                 "Description = @Description, ProductImage = @Image WHERE ProductID = @ID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Description", description);

                    SqlParameter imageParam = new SqlParameter("@Image", SqlDbType.VarBinary, -1);
                    imageParam.Value = image ?? (object)DBNull.Value;
                    cmd.Parameters.Add(imageParam);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception) { return false; }
            }
        }

        /// <summary>
        /// Searches for available products based on a keyword in their name or description.
        /// </summary>
        public DataTable SearchProducts(string keyword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    // MODIFIED: Added "AND IsAvailable = 1" to filter out deleted products from search results.
                    string sql = "SELECT ProductID, ProductName, SellingPrice, CostPrice, InventoryQuantity, Description, ProductImage, IsAvailable FROM Products " +
                                 "WHERE (ProductName LIKE @Keyword OR Description LIKE @Keyword) AND IsAvailable = 1";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
                catch (Exception) { return null; }
            }
        }

        /// <summary>
        /// (REMOVED - This logic should be part of the transaction where it is used, not a separate method in DAL)
        /// The UpdateStockQuantity method was removed. The logic for updating stock during a sale or goods receipt
        /// should be performed within the transaction methods (CreateInvoice, CreateGoodsReceipt) for data integrity.
        /// </summary>

        /// <summary>
        /// "Soft deletes" a product by setting its IsAvailable flag to 0.
        /// This is the single, correct method for deleting a product.
        /// </summary>
        /// <param name="productID">The ID of the product to deactivate.</param>
        /// <returns>True if successful, otherwise false.</returns>
        public bool DeactivateProduct(int productID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string sql = "UPDATE Products SET IsAvailable = 0 WHERE ProductID = @ProductID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception) { return false; }
            }
        }
    }
}
