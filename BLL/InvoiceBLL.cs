using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreXManagementSolution.DAL;

namespace StoreXManagementSolution.BLL
{
    public class InvoiceBLL
    {
        InvoiceDAL dal = new InvoiceDAL();

        public string CreateNewInvoice(int customerID, int employeeID, decimal totalAmount, DataTable cart)
        {
            // Business Logic Checks
            if (customerID <= 0)
            {
                return "Please select a customer.";
            }
            if (cart == null || cart.Rows.Count == 0)
            {
                return "The cart is empty. Please add products.";
            }

            int newInvoiceID = dal.CreateInvoice(customerID, employeeID, totalAmount, cart);

            if (newInvoiceID > 0)
            {
                return $"Invoice created successfully. Invoice ID: {newInvoiceID}";
            }
            else
            {
                return "Failed to create invoice. An error occurred.";
            }
        }
    }
}
