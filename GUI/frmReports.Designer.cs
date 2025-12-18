namespace StoreXManagementSolution.GUI
{
    partial class frmReports
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControlReports = new System.Windows.Forms.TabControl();
            this.tabSalesRevenue = new System.Windows.Forms.TabPage();
            this.tabProductProfit = new System.Windows.Forms.TabPage();
            this.tabImportedGoods = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.btnGenerateRevenueReport = new System.Windows.Forms.Button();
            this.dgvRevenue = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnLoadProfitReport = new System.Windows.Forms.Button();
            this.dgvProfit = new System.Windows.Forms.DataGridView();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnLoadImportedReport = new System.Windows.Forms.Button();
            this.dgvImports = new System.Windows.Forms.DataGridView();
            this.tabControlReports.SuspendLayout();
            this.tabSalesRevenue.SuspendLayout();
            this.tabProductProfit.SuspendLayout();
            this.tabImportedGoods.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProfit)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImports)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlReports
            // 
            this.tabControlReports.Controls.Add(this.tabSalesRevenue);
            this.tabControlReports.Controls.Add(this.tabProductProfit);
            this.tabControlReports.Controls.Add(this.tabImportedGoods);
            this.tabControlReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlReports.Location = new System.Drawing.Point(0, 0);
            this.tabControlReports.Name = "tabControlReports";
            this.tabControlReports.SelectedIndex = 0;
            this.tabControlReports.Size = new System.Drawing.Size(800, 450);
            this.tabControlReports.TabIndex = 0;
            // 
            // tabSalesRevenue
            // 
            this.tabSalesRevenue.Controls.Add(this.dgvRevenue);
            this.tabSalesRevenue.Controls.Add(this.panel1);
            this.tabSalesRevenue.Location = new System.Drawing.Point(4, 25);
            this.tabSalesRevenue.Name = "tabSalesRevenue";
            this.tabSalesRevenue.Padding = new System.Windows.Forms.Padding(3);
            this.tabSalesRevenue.Size = new System.Drawing.Size(792, 421);
            this.tabSalesRevenue.TabIndex = 0;
            this.tabSalesRevenue.Text = "Sales Revenue";
            this.tabSalesRevenue.UseVisualStyleBackColor = true;
            // 
            // tabProductProfit
            // 
            this.tabProductProfit.Controls.Add(this.dgvProfit);
            this.tabProductProfit.Controls.Add(this.panel2);
            this.tabProductProfit.Location = new System.Drawing.Point(4, 25);
            this.tabProductProfit.Name = "tabProductProfit";
            this.tabProductProfit.Padding = new System.Windows.Forms.Padding(3);
            this.tabProductProfit.Size = new System.Drawing.Size(792, 421);
            this.tabProductProfit.TabIndex = 1;
            this.tabProductProfit.Text = "Profit by Product";
            this.tabProductProfit.UseVisualStyleBackColor = true;
            // 
            // tabImportedGoods
            // 
            this.tabImportedGoods.Controls.Add(this.dgvImports);
            this.tabImportedGoods.Controls.Add(this.panel3);
            this.tabImportedGoods.Location = new System.Drawing.Point(4, 25);
            this.tabImportedGoods.Name = "tabImportedGoods";
            this.tabImportedGoods.Size = new System.Drawing.Size(792, 421);
            this.tabImportedGoods.TabIndex = 2;
            this.tabImportedGoods.Text = "Imported Goods";
            this.tabImportedGoods.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnGenerateRevenueReport);
            this.panel1.Controls.Add(this.dtpEndDate);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dtpStartDate);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(786, 100);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(38, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Start Date";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(164, 12);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(200, 22);
            this.dtpStartDate.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(38, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "End Date";
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(164, 58);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(200, 22);
            this.dtpEndDate.TabIndex = 3;
            // 
            // btnGenerateRevenueReport
            // 
            this.btnGenerateRevenueReport.Location = new System.Drawing.Point(489, 35);
            this.btnGenerateRevenueReport.Name = "btnGenerateRevenueReport";
            this.btnGenerateRevenueReport.Size = new System.Drawing.Size(151, 23);
            this.btnGenerateRevenueReport.TabIndex = 4;
            this.btnGenerateRevenueReport.Text = "Generate Report";
            this.btnGenerateRevenueReport.UseVisualStyleBackColor = true;
            this.btnGenerateRevenueReport.Click += new System.EventHandler(this.btnGenerateRevenueReport_Click);
            // 
            // dgvRevenue
            // 
            this.dgvRevenue.AllowUserToAddRows = false;
            this.dgvRevenue.AllowUserToDeleteRows = false;
            this.dgvRevenue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRevenue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRevenue.Location = new System.Drawing.Point(3, 103);
            this.dgvRevenue.Name = "dgvRevenue";
            this.dgvRevenue.ReadOnly = true;
            this.dgvRevenue.RowHeadersWidth = 51;
            this.dgvRevenue.RowTemplate.Height = 24;
            this.dgvRevenue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRevenue.Size = new System.Drawing.Size(786, 315);
            this.dgvRevenue.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnLoadProfitReport);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(786, 100);
            this.panel2.TabIndex = 0;
            // 
            // btnLoadProfitReport
            // 
            this.btnLoadProfitReport.Location = new System.Drawing.Point(3, 3);
            this.btnLoadProfitReport.Name = "btnLoadProfitReport";
            this.btnLoadProfitReport.Size = new System.Drawing.Size(780, 91);
            this.btnLoadProfitReport.TabIndex = 0;
            this.btnLoadProfitReport.Text = "Load Report";
            this.btnLoadProfitReport.UseVisualStyleBackColor = true;
            this.btnLoadProfitReport.Click += new System.EventHandler(this.btnLoadProfitReport_Click);
            // 
            // dgvProfit
            // 
            this.dgvProfit.AllowUserToAddRows = false;
            this.dgvProfit.AllowUserToDeleteRows = false;
            this.dgvProfit.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProfit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProfit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProfit.Location = new System.Drawing.Point(3, 103);
            this.dgvProfit.Name = "dgvProfit";
            this.dgvProfit.ReadOnly = true;
            this.dgvProfit.RowHeadersWidth = 51;
            this.dgvProfit.RowTemplate.Height = 24;
            this.dgvProfit.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProfit.Size = new System.Drawing.Size(786, 315);
            this.dgvProfit.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnLoadImportedReport);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(792, 100);
            this.panel3.TabIndex = 0;
            // 
            // btnLoadImportedReport
            // 
            this.btnLoadImportedReport.Location = new System.Drawing.Point(3, 3);
            this.btnLoadImportedReport.Name = "btnLoadImportedReport";
            this.btnLoadImportedReport.Size = new System.Drawing.Size(786, 94);
            this.btnLoadImportedReport.TabIndex = 0;
            this.btnLoadImportedReport.Text = "Load Report";
            this.btnLoadImportedReport.UseVisualStyleBackColor = true;
            this.btnLoadImportedReport.Click += new System.EventHandler(this.btnLoadImportedReport_Click);
            // 
            // dgvImports
            // 
            this.dgvImports.AllowUserToAddRows = false;
            this.dgvImports.AllowUserToDeleteRows = false;
            this.dgvImports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvImports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvImports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvImports.Location = new System.Drawing.Point(0, 100);
            this.dgvImports.Name = "dgvImports";
            this.dgvImports.RowHeadersWidth = 51;
            this.dgvImports.RowTemplate.Height = 24;
            this.dgvImports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvImports.Size = new System.Drawing.Size(792, 321);
            this.dgvImports.TabIndex = 1;
            // 
            // frmReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControlReports);
            this.Name = "frmReports";
            this.Text = "frmReports";
            this.tabControlReports.ResumeLayout(false);
            this.tabSalesRevenue.ResumeLayout(false);
            this.tabProductProfit.ResumeLayout(false);
            this.tabImportedGoods.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProfit)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvImports)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlReports;
        private System.Windows.Forms.TabPage tabSalesRevenue;
        private System.Windows.Forms.TabPage tabProductProfit;
        private System.Windows.Forms.TabPage tabImportedGoods;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnGenerateRevenueReport;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvRevenue;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnLoadProfitReport;
        private System.Windows.Forms.DataGridView dgvProfit;
        private System.Windows.Forms.DataGridView dgvImports;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnLoadImportedReport;
    }
}