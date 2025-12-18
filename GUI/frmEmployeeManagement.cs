using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StoreXManagementSolution.BLL;

namespace StoreXManagementSolution.GUI
{
    public partial class frmEmployeeManagement : Form
    {
        // Create an instance of the Business Logic Layer for Employees
        private EmployeeBLL employeeBLL = new EmployeeBLL();

        public frmEmployeeManagement()
        {
            InitializeComponent();
        }

        // This event handler runs when the form is first loaded
        private void frmEmployeeManagement_Load(object sender, EventArgs e)
        {
            LoadEmployeesGrid();
        }

        /// <summary>
        /// Loads or reloads the employee data into the DataGridView.
        /// </summary>
        private void LoadEmployeesGrid()
        {
            DataTable dt = employeeBLL.LoadAllEmployees();
            dgvEmployees.DataSource = dt;

            // Optional: Customize column headers for better readability
            if (dgvEmployees.Columns["EmployeeID"] != null)
                dgvEmployees.Columns["EmployeeID"].HeaderText = "ID";
            if (dgvEmployees.Columns["EmployeeName"] != null)
                dgvEmployees.Columns["EmployeeName"].HeaderText = "Full Name";
            if (dgvEmployees.Columns["IsActive"] != null)
                dgvEmployees.Columns["IsActive"].HeaderText = "Active";
        }

        /// <summary>
        /// Populates the detail controls when a user clicks a row in the DataGridView.
        /// </summary>
        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Luôn kiểm tra e.RowIndex >= 0 để đảm bảo người dùng không click vào tiêu đề cột.
            if (e.RowIndex >= 0)
            {
                try
                {
                    // 2. Lấy dòng hiện tại mà người dùng đã click vào.
                    DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

                    // 3. Lần lượt lấy giá trị từ các ô trong dòng đó và điền vào các control bên trái.
                    // Sử dụng tên cột (ví dụ: "EmployeeID") để lấy dữ liệu. Tên này phải khớp với tên cột trong DataTable trả về từ BLL.
                    txtEmployeeID.Text = row.Cells["EmployeeID"].Value.ToString();
                    txtFullName.Text = row.Cells["EmployeeName"].Value.ToString();
                    txtPosition.Text = row.Cells["Position"].Value.ToString();
                    txtUsername.Text = row.Cells["Username"].Value.ToString();
                    cboRole.SelectedItem = row.Cells["Role"].Value.ToString();

                    // Cẩn thận khi chuyển đổi kiểu dữ liệu cho CheckBox (BIT/Boolean)
                    chkIsActive.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

                    // 4. Xóa trắng ô mật khẩu vì lý do bảo mật.
                    txtPassword.Text = "";

                    // 5. Khóa ô Username lại vì không nên cho phép sửa username của người dùng hiện có.
                    txtUsername.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    // Báo lỗi nếu có vấn đề xảy ra (ví dụ: tên cột sai, dữ liệu null...)
                    MessageBox.Show("An error occurred while selecting the employee: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #region CRUD Button Click Events

        /// <summary>
        /// Handles the Add button click. Gathers data from the UI and calls the BLL to add a new employee.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string result = employeeBLL.AddEmployee(
                txtFullName.Text,
                txtPosition.Text,
                txtUsername.Text,
                txtPassword.Text,
                cboRole.SelectedItem?.ToString() // Use null-conditional operator for safety
            );

            MessageBox.Show(result);
            LoadEmployeesGrid(); // Refresh the grid to show the new employee
            ClearForm();
        }

        /// <summary>
        /// Handles the Update button click. Gathers data and calls the BLL to update an existing employee.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Please select an employee from the list to update.", "No Employee Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result = employeeBLL.EditEmployee(
                int.Parse(txtEmployeeID.Text),
                txtFullName.Text,
                txtPosition.Text,
                cboRole.SelectedItem.ToString(),
                chkIsActive.Checked,
                txtPassword.Text // Pass the new password; BLL will handle if it's empty
            );

            MessageBox.Show(result);
            LoadEmployeesGrid(); // Refresh the grid to show updated data
            ClearForm();
        }

        /// <summary>
        /// (NEW) Handles the Delete button click. Performs a safe "soft delete" (deactivation).
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Please select an employee from the list to delete.", "No Employee Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ===================================================================
            //                  THAY ĐỔI LỜI CẢNH BÁO
            // ===================================================================
            string employeeName = txtFullName.Text;
            // The message is now much stronger to warn the user about permanent deletion.
            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to PERMANENTLY DELETE the account for '{employeeName}'?\n\nThis action cannot be undone and will remove the user from the system completely.",
                "DANGER: Confirm Permanent Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Stop); // Using a more severe icon like Stop or Error

            if (confirmation == DialogResult.Yes)
            {
                int employeeID = int.Parse(txtEmployeeID.Text);
                // The BLL method call remains the same
                string result = employeeBLL.DeleteEmployee(employeeID);

                MessageBox.Show(result);

                if (result.Contains("permanently deleted"))
                {
                    // Refresh the grid and clear the form
                    LoadEmployeesGrid();
                    ClearForm();
                }
            }
        }

        /// <summary>
        /// Handles the Clear button click. Resets the input form.
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        #endregion

        /// <summary>
        /// Clears all input controls on the form to their default state for a new entry.
        /// </summary>
        private void ClearForm()
        {
            txtEmployeeID.Text = "";
            txtFullName.Text = "";
            txtPosition.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            cboRole.SelectedIndex = -1; // Deselect any item in the combobox
            chkIsActive.Checked = true; // Default to active for new employees
            txtUsername.ReadOnly = false; // Allow editing username for new entries
        }

        /// <summary>
        /// Handles the live search functionality as the user types in the search box.
        /// </summary>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text;
            DataTable dt = employeeBLL.FindEmployees(keyword);
            dgvEmployees.DataSource = dt;
        }
    }
}
