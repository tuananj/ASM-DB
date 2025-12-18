using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreXManagementSolution.DAL;

namespace StoreXManagementSolution.BLL
{
    public class GoodsReceiptBLL
    {
        GoodsReceiptDAL dal = new GoodsReceiptDAL();

        public string AddGoodsReceipt(int productID, int employeeID, int quantity)
        {
            if (productID <= 0)
            {
                return "Please select a product.";
            }
            if (quantity <= 0)
            {
                return "Quantity must be greater than zero.";
            }
            if (dal.CreateGoodsReceipt(productID, employeeID, quantity))
            {
                return "Goods receipt created and stock updated successfully.";
            }
            return "Failed to process the goods receipt.";
        }
    }
}
