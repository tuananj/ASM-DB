using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StoreXManagementSolution.BLL;

namespace StoreXManagementSolution.GUI
{
    public partial class frmProductManagement : Form
    {
        // Create an instance of the Business Logic Layer for Products
        ProductBLL productBLL = new ProductBLL();
        private string _userRole;


        public frmProductManagement(string userRole)
        {
            InitializeComponent();
            _userRole = userRole;
        }

        // This event handler runs when the form is first loaded
        private void frmProductManagement_Load(object sender, EventArgs e)
        {
            LoadProductsGrid();
            if (_userRole == "Sales")
            {
                // Vô hiệu hóa tất cả các control chỉnh sửa
                txtProductName.ReadOnly = true;
                numSellingPrice.Enabled = false;
                numInventoryQuantity.Enabled = false;
                txtDescription.ReadOnly = true;
                btnBrowseImage.Enabled = false;

                // Vô hiệu hóa các nút hành động
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;

                // Có thể đổi màu nền của các control bị khóa để người dùng dễ nhận biết
                txtProductName.BackColor = Color.LightGray;
                txtDescription.BackColor = Color.LightGray;

                // Đổi tiêu đề form cho rõ ràng
                this.Text = "Product Management (View Only)";
            }
            else
            {
                // Nếu là Admin hoặc vai trò khác có quyền, giữ nguyên
                this.Text = "Product Management";
            }
        }

        /// <summary>
        /// Loads or reloads the product data into the DataGridView.
        /// </summary>
        private void LoadProductsGrid()
        {
            dgvProducts.DataSource = productBLL.LoadAllProducts();

            // Improve user experience by hiding technical or large data columns
            if (dgvProducts.Columns["ProductImage"] != null)
                dgvProducts.Columns["ProductImage"].Visible = false;
            if (dgvProducts.Columns["Description"] != null)
                dgvProducts.Columns["Description"].Visible = false;
            if (dgvProducts.Columns["IsAvailable"] != null)
                dgvProducts.Columns["IsAvailable"].Visible = false; // Hide the soft delete flag

            // Customize column headers for better readability
            if (dgvProducts.Columns["ProductID"] != null) dgvProducts.Columns["ProductID"].HeaderText = "ID";
            if (dgvProducts.Columns["ProductName"] != null) dgvProducts.Columns["ProductName"].HeaderText = "Product Name";
            if (dgvProducts.Columns["SellingPrice"] != null) dgvProducts.Columns["SellingPrice"].HeaderText = "Price";
            if (dgvProducts.Columns["InventoryQuantity"] != null) dgvProducts.Columns["InventoryQuantity"].HeaderText = "Quantity";
        }

        #region Utility Methods for Image Handling

        /// <summary>
        /// Converts an Image object to a byte array for database storage.
        /// </summary>
        private byte[] ImageToByteArray(Image image)
        {
            if (image == null) return null;
            using (var ms = new MemoryStream())
            {
                // Use the image's original format to prevent quality loss
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }

        /// <summary>
        /// Converts a byte array from the database back into an Image object.
        /// </summary>
        private Image ByteArrayToImage(byte[] byteArray)
        {
            if (byteArray == null || byteArray.Length == 0) return null;
            using (var ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }

        #endregion

        /// <summary>
        /// Populates the detail controls when a user clicks a cell in the DataGridView.
        /// </summary>
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                    // Điền dữ liệu từ lưới vào các ô nhập liệu
                    txtProductID.Text = row.Cells["ProductID"].Value.ToString();
                    txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                    numSellingPrice.Value = Convert.ToDecimal(row.Cells["SellingPrice"].Value);
                    numInventoryQuantity.Value = Convert.ToInt32(row.Cells["InventoryQuantity"].Value);

                    // Xử lý trường hợp Description có thể là NULL
                    txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";

                    // Xử lý hình ảnh
                    byte[] imageBytes = row.Cells["ProductImage"].Value as byte[];
                    picProductImage.Image = ByteArrayToImage(imageBytes);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while selecting the product: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Opens a file dialog to allow the user to select an image for the product.
        /// </summary>
        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                picProductImage.Image = new Bitmap(openFile.FileName);
            }
        }

        #region CRUD Button Click Events

        /// <summary>
        /// Handles the Add button click. Gathers data from the UI and calls the BLL to add a new product.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string result = productBLL.AddProduct(
                txtProductName.Text,
                numSellingPrice.Value,
                (int)numInventoryQuantity.Value,
                txtDescription.Text,
                ImageToByteArray(picProductImage.Image)
            );

            MessageBox.Show(result);
            LoadProductsGrid(); // Refresh the grid to show the new product
            ClearForm();
        }

        /// <summary>
        /// Handles the Update button click. Gathers data and calls the BLL to update an existing product.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                MessageBox.Show("Please select a product to update.", "No Product Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = productBLL.EditProduct(
                int.Parse(txtProductID.Text),
                txtProductName.Text,
                numSellingPrice.Value,
                (int)numInventoryQuantity.Value,
                txtDescription.Text,
                ImageToByteArray(picProductImage.Image)
            );

            MessageBox.Show(result);
            LoadProductsGrid(); // Refresh the grid to show the updated data
            ClearForm();
        }

        /// <summary>
        /// (NEW) Handles the Delete button click. Performs a safe "soft delete".
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem ô ProductID có dữ liệu không. Đây là điểm mấu chốt.
            if (string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                MessageBox.Show("Please select a product from the list to delete.", "No Product Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận
            string productName = txtProductName.Text;
            DialogResult confirmation = MessageBox.Show($"Are you sure you want to delete the product '{productName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);

            if (confirmation == DialogResult.Yes)
            {
                // 3. Gọi BLL để xóa
                int productID = int.Parse(txtProductID.Text);
                string result = productBLL.DeleteProduct(productID); // Tên hàm trong BLL

                MessageBox.Show(result);

                // 4. Cập nhật giao diện nếu thành công
                if (result.Contains("successfully"))
                {
                    LoadProductsGrid();
                    ClearForm();
                }
            }
        }

        /// <summary>
        /// Handles the Clear button click. Resets the input form to its default state.
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        #endregion

        /// <summary>
        /// Clears all input controls on the form.
        /// </summary>
        private void ClearForm()
        {
            txtProductID.Text = "";
            txtProductName.Text = "";
            numSellingPrice.Value = 0;
            numInventoryQuantity.Value = 0;
            txtDescription.Text = "";
            picProductImage.Image = null;
        }

        /// <summary>
        /// Handles the live search functionality as the user types in the search box.
        /// </summary>
        private void txtSearch1_TextChanged(object sender, EventArgs e)
        {
            dgvProducts.DataSource = productBLL.FindProducts(txtSearch1.Text);
        }

    }
}
