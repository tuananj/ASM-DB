using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreXManagementSolution.DAL;

namespace StoreXManagementSolution.BLL
{
    public class ProductBLL
    {
        ProductDAL dal = new ProductDAL();

        public DataTable LoadAllProducts()
        {
            return dal.GetAllProducts();
        }

        public string AddProduct(string name, decimal price, int quantity, string description, byte[] image)
        {
            // Business logic: Name and price are required
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Product Name cannot be empty.";
            }
            if (price < 0)
            {
                return "Selling Price cannot be negative.";
            }

            if (dal.InsertProduct(name, price, quantity, description, image))
            {
                return "Product added successfully.";
            }
            else
            {
                return "Failed to add product.";
            }
        }

        public string EditProduct(int id, string name, decimal price, int quantity, string description, byte[] image)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "Product Name cannot be empty.";
            }
            if (price < 0)
            {
                return "Selling Price cannot be negative.";
            }

            if (dal.UpdateProduct(id, name, price, quantity, description, image))
            {
                return "Product updated successfully.";
            }
            else
            {
                return "Failed to update product.";
            }
        }

        public DataTable FindProducts(string keyword)
        {
            // If the search string is empty, return all products; otherwise, perform a search.
            return string.IsNullOrWhiteSpace(keyword) ? dal.GetAllProducts() : dal.SearchProducts(keyword);
        }

        /// <summary>
        /// Deletes (soft deletes) a product by marking it as unavailable.
        /// This is the single, correct method for deleting a product.
        /// </summary>
        /// <param name="productID">The ID of the product to delete.</param>
        /// <returns>A status message indicating success or failure.</returns>
        public string DeleteProduct(int productID)
        {
            // Business logic validation
            if (productID <= 0)
            {
                return "Invalid Product ID. Please select a product to delete.";
            }

            // Call the corresponding method in the Data Access Layer
            // We have named the DAL method "DeactivateProduct" which is more descriptive.
            if (dal.DeactivateProduct(productID))
            {
                return "Product removed successfully.";
            }
            else
            {
                // This message can inform the user about potential integrity issues (e.g., product is in an open order)
                return "Failed to remove product. It may be associated with existing records.";
            }
        }
    }
}
