namespace shopQuanAo
{
    partial class manage_order
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.btnPrevOrders = new System.Windows.Forms.Button();
            this.btnNextOrders = new System.Windows.Forms.Button();
            this.lblPageOrders = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridViewOrderItems = new System.Windows.Forms.DataGridView();
            this.btnPrevOrderItems = new System.Windows.Forms.Button();
            this.btnNextOrderItems = new System.Windows.Forms.Button();
            this.lblPageOrderItems = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbOrderStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrderItems)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tìm kiếm:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(133, 25);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(265, 22);
            this.txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(427, 25);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(133, 28);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // dataGridViewOrders
            // 
            this.dataGridViewOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrders.Location = new System.Drawing.Point(27, 74);
            this.dataGridViewOrders.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.ReadOnly = true;
            this.dataGridViewOrders.RowHeadersWidth = 51;
            this.dataGridViewOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOrders.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal; // Chỉ cho phép cuộn ngang
            this.dataGridViewOrders.Size = new System.Drawing.Size(800, 246);
            this.dataGridViewOrders.TabIndex = 3;
            this.dataGridViewOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewOrders_CellContentClick);
            // 
            // btnPrevOrders
            // 
            this.btnPrevOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrevOrders.Location = new System.Drawing.Point(27, 324);
            this.btnPrevOrders.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevOrders.Name = "btnPrevOrders";
            this.btnPrevOrders.Size = new System.Drawing.Size(133, 28);
            this.btnPrevOrders.TabIndex = 11;
            this.btnPrevOrders.Text = "Trang trước";
            this.btnPrevOrders.UseVisualStyleBackColor = true;
            this.btnPrevOrders.Click += new System.EventHandler(this.btnPrevOrders_Click);
            // 
            // btnNextOrders
            // 
            this.btnNextOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextOrders.Location = new System.Drawing.Point(694, 324);
            this.btnNextOrders.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextOrders.Name = "btnNextOrders";
            this.btnNextOrders.Size = new System.Drawing.Size(133, 28);
            this.btnNextOrders.TabIndex = 12;
            this.btnNextOrders.Text = "Trang sau";
            this.btnNextOrders.UseVisualStyleBackColor = true;
            this.btnNextOrders.Click += new System.EventHandler(this.btnNextOrders_Click);
            // 
            // lblPageOrders
            // 
            this.lblPageOrders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPageOrders.AutoSize = true;
            this.lblPageOrders.Location = new System.Drawing.Point(384, 328);
            this.lblPageOrders.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageOrders.Name = "lblPageOrders";
            this.lblPageOrders.Size = new System.Drawing.Size(59, 16);
            this.lblPageOrders.TabIndex = 13;
            this.lblPageOrders.Text = "Trang 1/1";
            this.lblPageOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 365);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(108, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Chi tiết đơn hàng:";
            // 
            // dataGridViewOrderItems
            // 
            this.dataGridViewOrderItems.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewOrderItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOrderItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrderItems.Location = new System.Drawing.Point(27, 402);
            this.dataGridViewOrderItems.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewOrderItems.Name = "dataGridViewOrderItems";
            this.dataGridViewOrderItems.ReadOnly = true;
            this.dataGridViewOrderItems.RowHeadersWidth = 51;
            this.dataGridViewOrderItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOrderItems.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal; // Chỉ cho phép cuộn ngang
            this.dataGridViewOrderItems.Size = new System.Drawing.Size(800, 185);
            this.dataGridViewOrderItems.TabIndex = 5;
            // 
            // btnPrevOrderItems
            // 
            this.btnPrevOrderItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrevOrderItems.Location = new System.Drawing.Point(27, 592);
            this.btnPrevOrderItems.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevOrderItems.Name = "btnPrevOrderItems";
            this.btnPrevOrderItems.Size = new System.Drawing.Size(133, 28);
            this.btnPrevOrderItems.TabIndex = 14;
            this.btnPrevOrderItems.Text = "Trang trước";
            this.btnPrevOrderItems.UseVisualStyleBackColor = true;
            this.btnPrevOrderItems.Click += new System.EventHandler(this.btnPrevOrderItems_Click);
            // 
            // btnNextOrderItems
            // 
            this.btnNextOrderItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextOrderItems.Location = new System.Drawing.Point(694, 592);
            this.btnNextOrderItems.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextOrderItems.Name = "btnNextOrderItems";
            this.btnNextOrderItems.Size = new System.Drawing.Size(133, 28);
            this.btnNextOrderItems.TabIndex = 15;
            this.btnNextOrderItems.Text = "Trang sau";
            this.btnNextOrderItems.UseVisualStyleBackColor = true;
            this.btnNextOrderItems.Click += new System.EventHandler(this.btnNextOrderItems_Click);
            // 
            // lblPageOrderItems
            // 
            this.lblPageOrderItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPageOrderItems.AutoSize = true;
            this.lblPageOrderItems.Location = new System.Drawing.Point(384, 596);
            this.lblPageOrderItems.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageOrderItems.Name = "lblPageOrderItems";
            this.lblPageOrderItems.Size = new System.Drawing.Size(59, 16);
            this.lblPageOrderItems.TabIndex = 16;
            this.lblPageOrderItems.Text = "Trang 1/1";
            this.lblPageOrderItems.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 632);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Trạng thái:";
            // 
            // cmbOrderStatus
            // 
            this.cmbOrderStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbOrderStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrderStatus.FormattingEnabled = true;
            this.cmbOrderStatus.Location = new System.Drawing.Point(133, 632);
            this.cmbOrderStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cmbOrderStatus.Name = "cmbOrderStatus";
            this.cmbOrderStatus.Size = new System.Drawing.Size(199, 24);
            this.cmbOrderStatus.TabIndex = 7;
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUpdateStatus.Location = new System.Drawing.Point(360, 632);
            this.btnUpdateStatus.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(200, 28);
            this.btnUpdateStatus.TabIndex = 8;
            this.btnUpdateStatus.Text = "Cập nhật trạng thái";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.Location = new System.Drawing.Point(573, 632);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(133, 28);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Xóa đơn hàng";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnBack
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.Location = new System.Drawing.Point(720, 632); // Đặt y = 632 để thẳng hàng với btnUpdateStatus và btnDelete
            this.btnBack.Margin = new System.Windows.Forms.Padding(4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(133, 28);
            this.btnBack.TabIndex = 10;
            this.btnBack.Text = "Quay lại";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // manage_order
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(214)))));
            this.ClientSize = new System.Drawing.Size(853, 665);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdateStatus);
            this.Controls.Add(this.cmbOrderStatus);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblPageOrderItems);
            this.Controls.Add(this.btnNextOrderItems);
            this.Controls.Add(this.btnPrevOrderItems);
            this.Controls.Add(this.dataGridViewOrderItems);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblPageOrders);
            this.Controls.Add(this.btnNextOrders);
            this.Controls.Add(this.btnPrevOrders);
            this.Controls.Add(this.dataGridViewOrders);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "manage_order";
            this.Text = "Quản lý đơn hàng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.manage_order_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrderItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.Button btnPrevOrders;
        private System.Windows.Forms.Button btnNextOrders;
        private System.Windows.Forms.Label lblPageOrders;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridViewOrderItems;
        private System.Windows.Forms.Button btnPrevOrderItems;
        private System.Windows.Forms.Button btnNextOrderItems;
        private System.Windows.Forms.Label lblPageOrderItems;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbOrderStatus;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnBack;
    }
}