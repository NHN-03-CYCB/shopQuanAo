namespace shopQuanAo
{
    partial class my_orders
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
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.btnPrevOrders = new System.Windows.Forms.Button();
            this.btnNextOrders = new System.Windows.Forms.Button();
            this.lblPageOrders = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewOrderItems = new System.Windows.Forms.DataGridView();
            this.btnPrevOrderItems = new System.Windows.Forms.Button();
            this.btnNextOrderItems = new System.Windows.Forms.Button();
            this.lblPageOrderItems = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrderItems)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewOrders
            // 
            this.dataGridViewOrders.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewOrders.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrders.Location = new System.Drawing.Point(27, 3);
            this.dataGridViewOrders.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.ReadOnly = true;
            this.dataGridViewOrders.RowHeadersWidth = 51;
            this.dataGridViewOrders.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.dataGridViewOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOrders.Size = new System.Drawing.Size(895, 446);
            this.dataGridViewOrders.TabIndex = 0;
            // 
            // btnPrevOrders
            // 
            this.btnPrevOrders.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnPrevOrders.Location = new System.Drawing.Point(27, 319);
            this.btnPrevOrders.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevOrders.Name = "btnPrevOrders";
            this.btnPrevOrders.Size = new System.Drawing.Size(133, 28);
            this.btnPrevOrders.TabIndex = 5;
            this.btnPrevOrders.Text = "Trang trước";
            this.btnPrevOrders.UseVisualStyleBackColor = true;
            this.btnPrevOrders.Click += new System.EventHandler(this.btnPrevOrders_Click);
            // 
            // btnNextOrders
            // 
            this.btnNextOrders.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnNextOrders.Location = new System.Drawing.Point(792, 319);
            this.btnNextOrders.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextOrders.Name = "btnNextOrders";
            this.btnNextOrders.Size = new System.Drawing.Size(133, 28);
            this.btnNextOrders.TabIndex = 6;
            this.btnNextOrders.Text = "Trang sau";
            this.btnNextOrders.UseVisualStyleBackColor = true;
            this.btnNextOrders.Click += new System.EventHandler(this.btnNextOrders_Click);
            // 
            // lblPageOrders
            // 
            this.lblPageOrders.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPageOrders.AutoSize = true;
            this.lblPageOrders.Location = new System.Drawing.Point(435, 331);
            this.lblPageOrders.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageOrders.Name = "lblPageOrders";
            this.lblPageOrders.Size = new System.Drawing.Size(64, 16);
            this.lblPageOrders.TabIndex = 7;
            this.lblPageOrders.Text = "Trang 1/1";
            this.lblPageOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 351);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Chi tiết đơn hàng:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dataGridViewOrderItems
            // 
            this.dataGridViewOrderItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewOrderItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOrderItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrderItems.Location = new System.Drawing.Point(30, 371);
            this.dataGridViewOrderItems.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridViewOrderItems.Name = "dataGridViewOrderItems";
            this.dataGridViewOrderItems.ReadOnly = true;
            this.dataGridViewOrderItems.RowHeadersWidth = 51;
            this.dataGridViewOrderItems.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.dataGridViewOrderItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewOrderItems.Size = new System.Drawing.Size(895, 386);
            this.dataGridViewOrderItems.TabIndex = 2;
            this.dataGridViewOrderItems.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewOrderItems_CellContentClick);
            // 
            // btnPrevOrderItems
            // 
            this.btnPrevOrderItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPrevOrderItems.Location = new System.Drawing.Point(30, 644);
            this.btnPrevOrderItems.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevOrderItems.Name = "btnPrevOrderItems";
            this.btnPrevOrderItems.Size = new System.Drawing.Size(133, 28);
            this.btnPrevOrderItems.TabIndex = 8;
            this.btnPrevOrderItems.Text = "Trang trước";
            this.btnPrevOrderItems.UseVisualStyleBackColor = true;
            this.btnPrevOrderItems.Click += new System.EventHandler(this.btnPrevOrderItems_Click);
            // 
            // btnNextOrderItems
            // 
            this.btnNextOrderItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextOrderItems.Location = new System.Drawing.Point(792, 644);
            this.btnNextOrderItems.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextOrderItems.Name = "btnNextOrderItems";
            this.btnNextOrderItems.Size = new System.Drawing.Size(133, 28);
            this.btnNextOrderItems.TabIndex = 9;
            this.btnNextOrderItems.Text = "Trang sau";
            this.btnNextOrderItems.UseVisualStyleBackColor = true;
            this.btnNextOrderItems.Click += new System.EventHandler(this.btnNextOrderItems_Click);
            // 
            // lblPageOrderItems
            // 
            this.lblPageOrderItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPageOrderItems.AutoSize = true;
            this.lblPageOrderItems.Location = new System.Drawing.Point(435, 650);
            this.lblPageOrderItems.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageOrderItems.Name = "lblPageOrderItems";
            this.lblPageOrderItems.Size = new System.Drawing.Size(64, 16);
            this.lblPageOrderItems.TabIndex = 10;
            this.lblPageOrderItems.Text = "Trang 1/1";
            this.lblPageOrderItems.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPageOrderItems.Click += new System.EventHandler(this.lblPageOrderItems_Click);
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.Location = new System.Drawing.Point(792, 679);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(130, 33);
            this.btnBack.TabIndex = 11;
            this.btnBack.Text = "Quay lại";
            this.btnBack.UseMnemonic = false;
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click_1);
            // 
            // my_orders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(214)))));
            this.ClientSize = new System.Drawing.Size(948, 713);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblPageOrderItems);
            this.Controls.Add(this.btnNextOrderItems);
            this.Controls.Add(this.btnPrevOrderItems);
            this.Controls.Add(this.dataGridViewOrderItems);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblPageOrders);
            this.Controls.Add(this.btnNextOrders);
            this.Controls.Add(this.btnPrevOrders);
            this.Controls.Add(this.dataGridViewOrders);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "my_orders";
            this.Text = "Đơn hàng của tôi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.my_orders_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrderItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.Button btnPrevOrders;
        private System.Windows.Forms.Button btnNextOrders;
        private System.Windows.Forms.Label lblPageOrders;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewOrderItems;
        private System.Windows.Forms.Button btnPrevOrderItems;
        private System.Windows.Forms.Button btnNextOrderItems;
        private System.Windows.Forms.Label lblPageOrderItems;
        private System.Windows.Forms.Button btnBack;
    }
}