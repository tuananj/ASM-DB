using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreXManagementSolution.DAL;

namespace StoreXManagementSolution.BLL
{
    public class CustomerBLL
    {
        private CustomerDAL dal = new CustomerDAL();

        /// <summary>
        /// Finds an active customer by their phone number for sales operations.
        /// </summary>
        public DataTable FindCustomer(string phone)
        {
            return dal.FindCustomerByPhone(phone);
        }

        /// <summary>
        /// Loads all active customers for the management form.
        /// </summary>
        public DataTable LoadAllCustomers()
        {
            return dal.GetAllCustomers();
        }

        /// <summary>
        /// Adds a new customer to the database.
        /// </summary>
        public string AddCustomer(string name, string phone, string address)
        {
            // Business Rule: Name and phone are mandatory.
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
            {
                return "Customer Name and Phone Number are required.";
            }

            if (dal.InsertCustomer(name, phone, address))
            {
                return "Customer added successfully.";
            }

            // This message will be shown if the INSERT fails, likely due to a duplicate phone number (UNIQUE constraint).
            return "Failed to add customer. The phone number might already exist.";
        }

        /// <summary>
        /// Updates an existing customer's details.
        /// </summary>
        public string EditCustomer(int id, string name, string phone, string address)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
            {
                return "Customer Name and Phone Number are required.";
            }

            if (dal.UpdateCustomer(id, name, phone, address))
            {
                return "Customer updated successfully.";
            }

            return "Failed to update customer.";
        }

        /// <summary>
        /// Searches for active customers based on a keyword.
        /// </summary>
        public DataTable FindCustomers(string keyword)
        {
            return dal.SearchCustomers(keyword);
        }

        /// <summary>
        /// (NEW) Deletes (soft deletes) a customer profile by marking it as inactive.
        /// </summary>
        /// <param name="customerID">The ID of the customer to delete.</param>
        /// <returns>A status message indicating success or failure.</returns>
        public string DeleteCustomer(int customerID)
        {
            // Business logic validation
            if (customerID <= 0)
            {
                return "Please select a customer to delete.";
            }

            // Call the corresponding method in the Data Access Layer
            if (dal.DeactivateCustomer(customerID))
            {
                return "Customer profile has been deactivated successfully.";
            }
            else
            {
                // This could fail if there's a database error or if the customer has related records with restrictive foreign keys.
                return "Failed to deactivate customer. They may have existing invoices or other records.";
            }
        }
    }
}
