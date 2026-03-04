namespace shopQuanAo
{
    partial class StatisticsForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblOrderCount = new System.Windows.Forms.Label();
            this.lblCustomerCount = new System.Windows.Forms.Label();
            this.lblStockCount = new System.Windows.Forms.Label();
            this.chartRevenue = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvTopProducts = new System.Windows.Forms.DataGridView();
            this.dgvTopCustomers = new System.Windows.Forms.DataGridView();
            this.lblPageProducts = new System.Windows.Forms.Label();
            this.btnPrevProducts = new System.Windows.Forms.Button();
            this.btnNextProducts = new System.Windows.Forms.Button();
            this.lblPageCustomers = new System.Windows.Forms.Label();
            this.btnPrevCustomers = new System.Windows.Forms.Button();
            this.btnNextCustomers = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopCustomers)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Location = new System.Drawing.Point(133, 62);
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(265, 22);
            this.dtpStartDate.TabIndex = 0;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Location = new System.Drawing.Point(133, 98);
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(265, 22);
            this.dtpEndDate.TabIndex = 1;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(133, 135);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(265, 24);
            this.comboBox1.TabIndex = 2;
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(413, 135);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(4);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(100, 28);
            this.btnFilter.TabIndex = 3;
            this.btnFilter.Text = "Lọc";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // btnReport
            // 
            this.btnReport.Location = new System.Drawing.Point(413, 172);
            this.btnReport.Margin = new System.Windows.Forms.Padding(4);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(100, 28);
            this.btnReport.TabIndex = 4;
            this.btnReport.Text = "Xuất báo cáo";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(413, 209);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 28);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Location = new System.Drawing.Point(133, 172);
            this.lblTotalRevenue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(113, 16);
            this.lblTotalRevenue.TabIndex = 6;
            this.lblTotalRevenue.Text = "Tổng doanh thu: 0";
            // 
            // lblOrderCount
            // 
            this.lblOrderCount.AutoSize = true;
            this.lblOrderCount.Location = new System.Drawing.Point(133, 197);
            this.lblOrderCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOrderCount.Name = "lblOrderCount";
            this.lblOrderCount.Size = new System.Drawing.Size(96, 16);
            this.lblOrderCount.TabIndex = 7;
            this.lblOrderCount.Text = "Số đơn hàng: 0";
            // 
            // lblCustomerCount
            // 
            this.lblCustomerCount.AutoSize = true;
            this.lblCustomerCount.Location = new System.Drawing.Point(133, 222);
            this.lblCustomerCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCustomerCount.Name = "lblCustomerCount";
            this.lblCustomerCount.Size = new System.Drawing.Size(109, 16);
            this.lblCustomerCount.TabIndex = 8;
            this.lblCustomerCount.Text = "Số khách hàng: 0";
            // 
            // lblStockCount
            // 
            this.lblStockCount.AutoSize = true;
            this.lblStockCount.Location = new System.Drawing.Point(133, 246);
            this.lblStockCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStockCount.Name = "lblStockCount";
            this.lblStockCount.Size = new System.Drawing.Size(98, 16);
            this.lblStockCount.TabIndex = 9;
            this.lblStockCount.Text = "Tổng tồn kho: 0";
            // 
            // chartRevenue
            // 
            chartArea1.Name = "ChartArea1";
            this.chartRevenue.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartRevenue.Legends.Add(legend1);
            this.chartRevenue.Location = new System.Drawing.Point(533, 62);
            this.chartRevenue.Margin = new System.Windows.Forms.Padding(4);
            this.chartRevenue.Name = "chartRevenue";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Doanh thu";
            this.chartRevenue.Series.Add(series1);
            this.chartRevenue.Size = new System.Drawing.Size(800, 369);
            this.chartRevenue.TabIndex = 10;
            this.chartRevenue.Text = "chartRevenue";
            // 
            // dgvTopProducts
            // 
            this.dgvTopProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopProducts.Location = new System.Drawing.Point(67, 451);
            this.dgvTopProducts.Margin = new System.Windows.Forms.Padding(4);
            this.dgvTopProducts.Name = "dgvTopProducts";
            this.dgvTopProducts.RowHeadersWidth = 51;
            this.dgvTopProducts.Size = new System.Drawing.Size(542, 331);
            this.dgvTopProducts.TabIndex = 11;
            // 
            // dgvTopCustomers
            // 
            this.dgvTopCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopCustomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopCustomers.Location = new System.Drawing.Point(762, 451);
            this.dgvTopCustomers.Margin = new System.Windows.Forms.Padding(4);
            this.dgvTopCustomers.Name = "dgvTopCustomers";
            this.dgvTopCustomers.RowHeadersWidth = 51;
            this.dgvTopCustomers.Size = new System.Drawing.Size(571, 331);
            this.dgvTopCustomers.TabIndex = 15;
            // 
            // lblPageProducts
            // 
            this.lblPageProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPageProducts.AutoSize = true;
            this.lblPageProducts.Location = new System.Drawing.Point(298, 811);
            this.lblPageProducts.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageProducts.Name = "lblPageProducts";
            this.lblPageProducts.Size = new System.Drawing.Size(64, 16);
            this.lblPageProducts.TabIndex = 13;
            this.lblPageProducts.Text = "Trang 1/1";
            // 
            // btnPrevProducts
            // 
            this.btnPrevProducts.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnPrevProducts.Location = new System.Drawing.Point(67, 805);
            this.btnPrevProducts.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevProducts.Name = "btnPrevProducts";
            this.btnPrevProducts.Size = new System.Drawing.Size(100, 28);
            this.btnPrevProducts.TabIndex = 12;
            this.btnPrevProducts.Text = "Trước";
            this.btnPrevProducts.UseVisualStyleBackColor = true;
            this.btnPrevProducts.Click += new System.EventHandler(this.btnPrevProducts_Click);
            // 
            // btnNextProducts
            // 
            this.btnNextProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextProducts.Location = new System.Drawing.Point(509, 805);
            this.btnNextProducts.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextProducts.Name = "btnNextProducts";
            this.btnNextProducts.Size = new System.Drawing.Size(100, 28);
            this.btnNextProducts.TabIndex = 14;
            this.btnNextProducts.Text = "Sau";
            this.btnNextProducts.UseVisualStyleBackColor = true;
            this.btnNextProducts.Click += new System.EventHandler(this.btnNextProducts_Click);
            // 
            // lblPageCustomers
            // 
            this.lblPageCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPageCustomers.AutoSize = true;
            this.lblPageCustomers.Location = new System.Drawing.Point(1020, 811);
            this.lblPageCustomers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageCustomers.Name = "lblPageCustomers";
            this.lblPageCustomers.Size = new System.Drawing.Size(64, 16);
            this.lblPageCustomers.TabIndex = 17;
            this.lblPageCustomers.Text = "Trang 1/1";
            // 
            // btnPrevCustomers
            // 
            this.btnPrevCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrevCustomers.Location = new System.Drawing.Point(762, 805);
            this.btnPrevCustomers.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevCustomers.Name = "btnPrevCustomers";
            this.btnPrevCustomers.Size = new System.Drawing.Size(100, 28);
            this.btnPrevCustomers.TabIndex = 16;
            this.btnPrevCustomers.Text = "Trước";
            this.btnPrevCustomers.UseVisualStyleBackColor = true;
            this.btnPrevCustomers.Click += new System.EventHandler(this.btnPrevCustomers_Click);
            // 
            // btnNextCustomers
            // 
            this.btnNextCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextCustomers.Location = new System.Drawing.Point(1233, 805);
            this.btnNextCustomers.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextCustomers.Name = "btnNextCustomers";
            this.btnNextCustomers.Size = new System.Drawing.Size(100, 28);
            this.btnNextCustomers.TabIndex = 18;
            this.btnNextCustomers.Text = "Sau";
            this.btnNextCustomers.UseVisualStyleBackColor = true;
            this.btnNextCustomers.Click += new System.EventHandler(this.btnNextCustomers_Click);
            // 
            // StatisticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(214)))));
            this.ClientSize = new System.Drawing.Size(1400, 923);
            this.Controls.Add(this.btnNextCustomers);
            this.Controls.Add(this.lblPageCustomers);
            this.Controls.Add(this.btnPrevCustomers);
            this.Controls.Add(this.dgvTopCustomers);
            this.Controls.Add(this.btnNextProducts);
            this.Controls.Add(this.lblPageProducts);
            this.Controls.Add(this.btnPrevProducts);
            this.Controls.Add(this.dgvTopProducts);
            this.Controls.Add(this.chartRevenue);
            this.Controls.Add(this.lblStockCount);
            this.Controls.Add(this.lblCustomerCount);
            this.Controls.Add(this.lblOrderCount);
            this.Controls.Add(this.lblTotalRevenue);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.dtpStartDate);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "StatisticsForm";
            this.Text = "QUẢN LÝ BÁO CÁO";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.StatisticsForm_FormClosed);
            this.Load += new System.EventHandler(this.StatisticsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartRevenue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopCustomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblOrderCount;
        private System.Windows.Forms.Label lblCustomerCount;
        private System.Windows.Forms.Label lblStockCount;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevenue;
        private System.Windows.Forms.DataGridView dgvTopProducts;
        private System.Windows.Forms.DataGridView dgvTopCustomers;
        private System.Windows.Forms.Label lblPageProducts;
        private System.Windows.Forms.Button btnPrevProducts;
        private System.Windows.Forms.Button btnNextProducts;
        private System.Windows.Forms.Label lblPageCustomers;
        private System.Windows.Forms.Button btnPrevCustomers;
        private System.Windows.Forms.Button btnNextCustomers;
    }
}