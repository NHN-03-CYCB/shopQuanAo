using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data.Entity;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;
using System.IO;
using System.Collections.Generic;
using System.Drawing;

namespace shopQuanAo
{
    public partial class StatisticsForm : Form
    {
        private readonly clothing_shopEntities _context;
        private readonly Form _parentForm;

        private SizeF originalFormSize;
        private Dictionary<Control, RectangleF> originalControlBounds = new Dictionary<Control, RectangleF>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();

        // Biến để quản lý phân trang
        private const int PageSize = 10; // Số dòng mỗi trang
        private int currentPageProducts = 1;
        private int totalPagesProducts = 1;
        private int currentPageCustomers = 1;
        private int totalPagesCustomers = 1;

        // Lưu trữ toàn bộ dữ liệu để phân trang
        private List<object> allTopProducts;
        private List<object> allTopCustomers;

        public StatisticsForm(Form parentForm)
        {
            InitializeComponent();
            _context = new clothing_shopEntities();
            _parentForm = parentForm;

            this.WindowState = FormWindowState.Maximized;

            originalFormSize = new SizeF(this.ClientSize.Width, this.ClientSize.Height);
            SaveOriginalControlBounds(this.Controls);

            dtpStartDate.Value = DateTime.Now.AddDays(-30);
            dtpEndDate.Value = DateTime.Now;

            comboBox1.Items.AddRange(new string[] { "Tất cả sản phẩm", "Quần", "Áo", "Váy", "Đồ Bơi", "Giày", "Dép", "Áo khoác" });
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.SelectedIndex = 0;

            // Tắt thanh cuộn dọc cho DataGridView
            dgvTopProducts.ScrollBars = ScrollBars.Horizontal;
            dgvTopCustomers.ScrollBars = ScrollBars.Horizontal;

            LoadStatistics();
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Resize += new EventHandler(StatisticsForm_Resize);
        }

        private void SaveOriginalControlBounds(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                originalControlBounds[control] = new RectangleF(
                    control.Left / originalFormSize.Width,
                    control.Top / originalFormSize.Height,
                    control.Width / originalFormSize.Width,
                    control.Height / originalFormSize.Height);

                originalFontSizes[control] = control.Font.Size;

                if (control.Controls.Count > 0)
                {
                    SaveOriginalControlBounds(control.Controls);
                }
            }
        }

        private void StatisticsForm_Resize(object sender, EventArgs e)
        {
            float scaleX = this.ClientSize.Width / originalFormSize.Width;
            float scaleY = this.ClientSize.Height / originalFormSize.Height;

            foreach (var entry in originalControlBounds)
            {
                Control control = entry.Key;
                RectangleF originalBounds = entry.Value;

                control.Left = (int)(originalBounds.Left * this.ClientSize.Width);
                control.Top = (int)(originalBounds.Top * this.ClientSize.Height);
                control.Width = (int)(originalBounds.Width * this.ClientSize.Width);
                control.Height = (int)(originalBounds.Height * this.ClientSize.Height);

                if (originalFontSizes.ContainsKey(control))
                {
                    float originalFontSize = originalFontSizes[control];
                    float newFontSize = originalFontSize * Math.Min(scaleX, scaleY);
                    newFontSize = Math.Max(newFontSize, 1f);
                    try
                    {
                        control.Font = new System.Drawing.Font(control.Font.FontFamily, newFontSize, control.Font.Style);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error resizing font for control {control.Name}: {ex.Message}");
                    }
                }
            }
        }

        private void StatisticsForm_Load(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void StatisticsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _parentForm.Show();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (dtpStartDate.Value > dtpEndDate.Value)
            {
                MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1); // Bao gồm cả ngày cuối
            string selectedCategory = comboBox1.SelectedItem?.ToString();

            try
            {
                // 1. Tổng doanh thu
                var ordersQuery = _context.Orders
                    .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.OrderStatus == "Delivered");

                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả sản phẩm")
                {
                    ordersQuery = ordersQuery
                        .Where(o => o.Order_Items.Any(oi => oi.Product.ProductCatagory != null && oi.Product.ProductCatagory.ToLower() == selectedCategory.ToLower()));
                }

                decimal totalRevenue = ordersQuery.Any()
                    ? ordersQuery.Sum(o => o.TotalAmount)
                    : 0m;
                lblTotalRevenue.Text = $"Tổng doanh thu: {totalRevenue:C}";

                // 2. Số lượng đơn hàng
                int orderCount = ordersQuery.Count();
                lblOrderCount.Text = $"Số đơn hàng: {orderCount}";

                // 3. Số lượng khách hàng
                var customerQuery = _context.Users
                    .Where(u => u.Role == "Customer" && u.Orders.Any(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.OrderStatus == "Delivered"));

                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả sản phẩm")
                {
                    customerQuery = customerQuery
                        .Where(u => u.Orders.Any(o => o.Order_Items.Any(oi => oi.Product.ProductCatagory != null && oi.Product.ProductCatagory.ToLower() == selectedCategory.ToLower())));
                }

                int customerCount = customerQuery.Count();
                lblCustomerCount.Text = $"Số khách hàng: {customerCount}";

                // 4. Tổng số sản phẩm tồn kho
                var productsQuery = _context.Products.AsQueryable();
                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả sản phẩm")
                {
                    productsQuery = productsQuery
                        .Where(p => p.ProductCatagory != null && p.ProductCatagory.ToLower() == selectedCategory.ToLower());
                }

                int stockCount = productsQuery.Any()
                    ? productsQuery.Sum(p => p.Stock)
                    : 0;
                lblStockCount.Text = $"Tổng tồn kho: {stockCount}";

                // 5. Biểu đồ doanh thu (chỉ cột)
                LoadRevenueChart(startDate, endDate, selectedCategory);

                // 6. Sản phẩm bán chạy (phân trang)
                LoadTopProducts(startDate, endDate, selectedCategory);

                // 7. Khách hàng tiềm năng (phân trang)
                LoadTopCustomers(startDate, endDate, selectedCategory);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải thống kê: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRevenueChart(DateTime startDate, DateTime endDate, string selectedCategory)
        {
            chartRevenue.Series.Clear();
            chartRevenue.Series.Add("Doanh thu");

            // Cố định biểu đồ là cột
            chartRevenue.Series["Doanh thu"].ChartType = SeriesChartType.Column;
            chartRevenue.Series["Doanh thu"].Color = System.Drawing.Color.Green;
            chartRevenue.Series["Doanh thu"]["PointWidth"] = "0.6";
            chartRevenue.Series["Doanh thu"].IsValueShownAsLabel = true;
            chartRevenue.Series["Doanh thu"].LabelFormat = "C";
            chartRevenue.Series["Doanh thu"].Font = new System.Drawing.Font("Microsoft Sans Serif", 8f);

            var ordersQuery = _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.OrderStatus == "Delivered");

            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả sản phẩm")
            {
                ordersQuery = ordersQuery
                    .Where(o => o.Order_Items.Any(oi => oi.Product.ProductCatagory != null && oi.Product.ProductCatagory.ToLower() == selectedCategory.ToLower()));
            }

            var dailyRevenue = ordersQuery
                .GroupBy(o => DbFunctions.TruncateTime(o.OrderDate))
                .Select(g => new { Date = g.Key, Revenue = g.Sum(o => o.TotalAmount) })
                .OrderBy(x => x.Date)
                .ToList();

            if (!dailyRevenue.Any())
            {
                for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    chartRevenue.Series["Doanh thu"].Points.AddXY(date, 0);
                }
            }
            else
            {
                foreach (var item in dailyRevenue)
                {
                    chartRevenue.Series["Doanh thu"].Points.AddXY(item.Date, item.Revenue);
                }
            }

            // Không hiển thị nhãn cho giá trị 0
            foreach (var point in chartRevenue.Series["Doanh thu"].Points)
            {
                if (point.YValues[0] == 0)
                    point.Label = "";
            }

            chartRevenue.ChartAreas[0].AxisX.LabelStyle.Format = "dd/MM/yyyy";
            chartRevenue.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Days;
            chartRevenue.ChartAreas[0].AxisX.Interval = 1;
        }

        private void LoadTopProducts(DateTime startDate, DateTime endDate, string selectedCategory)
        {
            var orderItemsQuery = _context.Order_Items
                .Join(_context.Orders,
                    oi => oi.OrderID,
                    o => o.OrderID,
                    (oi, o) => new { OrderItem = oi, Order = o })
                .Where(x => x.Order.OrderDate >= startDate && x.Order.OrderDate <= endDate && x.Order.OrderStatus == "Delivered");

            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả sản phẩm")
            {
                orderItemsQuery = orderItemsQuery
                    .Where(x => x.OrderItem.Product.ProductCatagory != null && x.OrderItem.Product.ProductCatagory.ToLower() == selectedCategory.ToLower());
            }

            allTopProducts = orderItemsQuery
                .GroupBy(x => x.OrderItem.Product)
                .Select(g => new
                {
                    ProductName = g.Key.ProductName,
                    Category = g.Key.ProductCatagory,
                    Price = g.Key.Price,
                    TotalSold = g.Sum(x => x.OrderItem.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .ToList<object>();

            if (allTopProducts.Any())
            {
                totalPagesProducts = (int)Math.Ceiling((double)allTopProducts.Count / PageSize);
                currentPageProducts = 1;
                UpdateProductsPagination();

                dgvTopProducts.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                dgvTopProducts.Columns["Category"].HeaderText = "Danh mục";
                dgvTopProducts.Columns["Price"].HeaderText = "Giá bán";
                dgvTopProducts.Columns["TotalSold"].HeaderText = "Số lượng bán";
            }
            else
            {
                allTopProducts = new[] { new { ProductName = "Không có dữ liệu", Category = "", Price = 0m, TotalSold = 0 } }.Cast<object>().ToList();
                totalPagesProducts = 1;
                currentPageProducts = 1;
                UpdateProductsPagination();

                dgvTopProducts.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                dgvTopProducts.Columns["Category"].HeaderText = "Danh mục";
                dgvTopProducts.Columns["Price"].HeaderText = "Giá bán";
                dgvTopProducts.Columns["TotalSold"].HeaderText = "Số lượng bán";
            }
        }

        private void LoadTopCustomers(DateTime startDate, DateTime endDate, string selectedCategory)
        {
            var ordersQuery = _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.OrderStatus == "Delivered" && o.User != null);

            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả sản phẩm")
            {
                ordersQuery = ordersQuery
                    .Where(o => o.Order_Items.Any(oi => oi.Product.ProductCatagory != null && oi.Product.ProductCatagory.ToLower() == selectedCategory.ToLower()));
            }

            allTopCustomers = ordersQuery
                .ToList()
                .GroupBy(o => o.User)
                .Select(g => new
                {
                    Username = g.Key?.Username ?? "Khách vãng lai",
                    OrderCount = g.Count(),
                    TotalSpent = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(x => x.TotalSpent)
                .ToList<object>();

            if (allTopCustomers.Any())
            {
                totalPagesCustomers = (int)Math.Ceiling((double)allTopCustomers.Count / PageSize);
                currentPageCustomers = 1;
                UpdateCustomersPagination();

                dgvTopCustomers.Columns["Username"].HeaderText = "Tên khách hàng";
                dgvTopCustomers.Columns["OrderCount"].HeaderText = "Số đơn hàng";
                dgvTopCustomers.Columns["TotalSpent"].HeaderText = "Tổng chi tiêu";
            }
            else
            {
                allTopCustomers = new[] { new { Username = "Không có dữ liệu", OrderCount = 0, TotalSpent = 0m } }.Cast<object>().ToList();
                totalPagesCustomers = 1;
                currentPageCustomers = 1;
                UpdateCustomersPagination();

                dgvTopCustomers.Columns["Username"].HeaderText = "Tên khách hàng";
                dgvTopCustomers.Columns["OrderCount"].HeaderText = "Số đơn hàng";
                dgvTopCustomers.Columns["TotalSpent"].HeaderText = "Tổng chi tiêu";
            }
        }

        private void UpdateProductsPagination()
        {
            // Tính chỉ số bắt đầu và kết thúc cho trang hiện tại
            int startIndex = (currentPageProducts - 1) * PageSize;
            int endIndex = Math.Min(startIndex + PageSize, allTopProducts.Count);

            // Lấy dữ liệu cho trang hiện tại
            var pageData = allTopProducts.Skip(startIndex).Take(endIndex - startIndex).ToList();

            // Gán dữ liệu vào DataGridView
            dgvTopProducts.DataSource = null;
            dgvTopProducts.DataSource = pageData;

            // Cập nhật nhãn trang và trạng thái nút
            lblPageProducts.Text = $"Trang {currentPageProducts}/{totalPagesProducts}";
            btnPrevProducts.Enabled = currentPageProducts > 1;
            btnNextProducts.Enabled = currentPageProducts < totalPagesProducts;
        }

        private void UpdateCustomersPagination()
        {
            // Tính chỉ số bắt đầu và kết thúc cho trang hiện tại
            int startIndex = (currentPageCustomers - 1) * PageSize;
            int endIndex = Math.Min(startIndex + PageSize, allTopCustomers.Count);

            // Lấy dữ liệu cho trang hiện tại
            var pageData = allTopCustomers.Skip(startIndex).Take(endIndex - startIndex).ToList();

            // Gán dữ liệu vào DataGridView
            dgvTopCustomers.DataSource = null;
            dgvTopCustomers.DataSource = pageData;

            // Cập nhật nhãn trang và trạng thái nút
            lblPageCustomers.Text = $"Trang {currentPageCustomers}/{totalPagesCustomers}";
            btnPrevCustomers.Enabled = currentPageCustomers > 1;
            btnNextCustomers.Enabled = currentPageCustomers < totalPagesCustomers;
        }

        private void btnPrevProducts_Click(object sender, EventArgs e)
        {
            if (currentPageProducts > 1)
            {
                currentPageProducts--;
                UpdateProductsPagination();
            }
        }

        private void btnNextProducts_Click(object sender, EventArgs e)
        {
            if (currentPageProducts < totalPagesProducts)
            {
                currentPageProducts++;
                UpdateProductsPagination();
            }
        }

        private void btnPrevCustomers_Click(object sender, EventArgs e)
        {
            if (currentPageCustomers > 1)
            {
                currentPageCustomers--;
                UpdateCustomersPagination();
            }
        }

        private void btnNextCustomers_Click(object sender, EventArgs e)
        {
            if (currentPageCustomers < totalPagesCustomers)
            {
                currentPageCustomers++;
                UpdateCustomersPagination();
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            using (Form formatForm = new Form { Size = new System.Drawing.Size(300, 150), Text = "Chọn định dạng xuất báo cáo", StartPosition = FormStartPosition.CenterParent })
            {
                Button btnPdf = new Button { Text = "Xuất PDF", Location = new System.Drawing.Point(50, 50), Size = new System.Drawing.Size(80, 30) };
                Button btnExcel = new Button { Text = "Xuất Excel", Location = new System.Drawing.Point(150, 50), Size = new System.Drawing.Size(80, 30) };

                btnPdf.Click += (s, ev) => { formatForm.Tag = "PDF"; formatForm.Close(); };
                btnExcel.Click += (s, ev) => { formatForm.Tag = "Excel"; formatForm.Close(); };

                formatForm.Controls.Add(btnPdf);
                formatForm.Controls.Add(btnExcel);
                formatForm.ShowDialog(this);

                string selectedFormat = formatForm.Tag?.ToString();
                if (string.IsNullOrEmpty(selectedFormat)) return;

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = selectedFormat == "PDF" ? "PDF files (*.pdf)|*.pdf" : "Excel files (*.xlsx)|*.xlsx",
                    Title = "Lưu báo cáo",
                    FileName = $"BaoCao_ThongKe_{DateTime.Now:yyyyMMdd_HHmmss}"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    if (selectedFormat == "PDF")
                    {
                        ExportToPdf(saveFileDialog.FileName);
                    }
                    else if (selectedFormat == "Excel")
                    {
                        ExportToExcel(saveFileDialog.FileName);
                    }
                    MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private System.Collections.Generic.List<object> GetDailyRevenue(DateTime startDate, DateTime endDate, string selectedCategory)
        {
            var ordersQuery = _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.OrderStatus == "Delivered");

            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả sản phẩm")
            {
                ordersQuery = ordersQuery
                    .Where(o => o.Order_Items.Any(oi => oi.Product.ProductCatagory != null && oi.Product.ProductCatagory.ToLower() == selectedCategory.ToLower()));
            }

            var dailyRevenue = ordersQuery
                .GroupBy(o => DbFunctions.TruncateTime(o.OrderDate))
                .Select(g => new { Date = g.Key, Revenue = g.Sum(o => o.TotalAmount) })
                .OrderBy(x => x.Date)
                .ToList();

            return dailyRevenue.Cast<object>().ToList();
        }

        private System.Collections.Generic.List<object> GetOrderStatusStats(DateTime startDate, DateTime endDate, string selectedCategory)
        {
            var ordersQuery = _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate);

            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "Tất cả sản phẩm")
            {
                ordersQuery = ordersQuery
                    .Where(o => o.Order_Items.Any(oi => oi.Product.ProductCatagory != null && oi.Product.ProductCatagory.ToLower() == selectedCategory.ToLower()));
            }

            var orderStatusStats = ordersQuery
                .GroupBy(o => o.OrderStatus)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            return orderStatusStats.Cast<object>().ToList();
        }

        private System.Collections.Generic.List<object> GetStockByCategory()
        {
            var stockByCategory = _context.Products
                .GroupBy(p => p.ProductCatagory)
                .Select(g => new { Category = g.Key, TotalStock = g.Sum(p => p.Stock) })
                .OrderByDescending(x => x.TotalStock)
                .ToList();

            return stockByCategory.Cast<object>().ToList();
        }

        private System.Collections.Generic.List<object> GetRevenueByCategory(DateTime startDate, DateTime endDate)
        {
            var revenueByCategory = _context.Order_Items
                .Join(_context.Orders,
                    oi => oi.OrderID,
                    o => o.OrderID,
                    (oi, o) => new { OrderItem = oi, Order = o })
                .Where(x => x.Order.OrderDate >= startDate && x.Order.OrderDate <= endDate && x.Order.OrderStatus == "Delivered")
                .GroupBy(x => x.OrderItem.Product.ProductCatagory)
                .Select(g => new { Category = g.Key, TotalRevenue = g.Sum(x => x.OrderItem.Quantity * x.OrderItem.PriceAtOrder) })
                .OrderByDescending(x => x.TotalRevenue)
                .ToList();

            return revenueByCategory.Cast<object>().ToList();
        }

        private void ExportToPdf(string filePath)
        {
            DateTime startDate = dtpStartDate.Value;
            DateTime endDate = dtpEndDate.Value;
            string selectedCategory = comboBox1.SelectedItem?.ToString();

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                Document document = new Document(new iTextSharp.text.Rectangle(595, 842)); // Kích thước A4: 595 x 842 điểm
                PdfWriter.GetInstance(document, fs);
                document.Open();

                string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "ARIAL.TTF");
                if (!File.Exists(fontPath))
                {
                    fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "TIMES.TTF");
                }

                BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font titleFont = new iTextSharp.text.Font(baseFont, 16, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font normalFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.NORMAL);

                document.Add(new Paragraph("BÁO CÁO THỐNG KÊ", titleFont) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph($"Từ {startDate:dd/MM/yyyy} đến {endDate:dd/MM/yyyy}", normalFont) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph($"Loại sản phẩm: {(selectedCategory ?? "Tất cả")}", normalFont) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph(" "));

                document.Add(new Paragraph(lblTotalRevenue.Text, normalFont));
                document.Add(new Paragraph(lblOrderCount.Text, normalFont));
                document.Add(new Paragraph(lblCustomerCount.Text, normalFont));
                document.Add(new Paragraph(lblStockCount.Text, normalFont));
                document.Add(new Paragraph(" "));

                document.Add(new Paragraph("Sản phẩm bán chạy:", normalFont));
                PdfPTable productTable = new PdfPTable(2) { WidthPercentage = 100 };
                productTable.AddCell(new PdfPCell(new Phrase("Tên sản phẩm", normalFont)));
                productTable.AddCell(new PdfPCell(new Phrase("Số lượng bán", normalFont)));
                foreach (DataGridViewRow row in dgvTopProducts.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        productTable.AddCell(new PdfPCell(new Phrase(row.Cells["ProductName"].Value.ToString(), normalFont)));
                        productTable.AddCell(new PdfPCell(new Phrase(row.Cells["TotalSold"].Value.ToString(), normalFont)));
                    }
                }
                document.Add(productTable);
                document.Add(new Paragraph(" "));

                document.Add(new Paragraph("Khách hàng tiềm năng:", normalFont));
                PdfPTable customerTable = new PdfPTable(2) { WidthPercentage = 100 };
                customerTable.AddCell(new PdfPCell(new Phrase("Tên khách hàng", normalFont)));
                customerTable.AddCell(new PdfPCell(new Phrase("Tổng chi tiêu", normalFont)));
                foreach (DataGridViewRow row in dgvTopCustomers.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        customerTable.AddCell(new PdfPCell(new Phrase(row.Cells["Username"].Value.ToString(), normalFont)));
                        customerTable.AddCell(new PdfPCell(new Phrase(((decimal)row.Cells["TotalSpent"].Value).ToString("C"), normalFont)));
                    }
                }
                document.Add(customerTable);

                document.Close();
            }
        }

        private void ExportToExcel(string filePath)
        {
            DateTime startDate = dtpStartDate.Value;
            DateTime endDate = dtpEndDate.Value;
            string selectedCategory = comboBox1.SelectedItem?.ToString();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Báo cáo thống kê");

                worksheet.Cell(1, 1).Value = "BÁO CÁO THỐNG KÊ";
                worksheet.Range("A1:B1").Merge().Style.Font.SetBold().Font.FontSize = 16;
                worksheet.Cell(2, 1).Value = $"Từ {startDate:dd/MM/yyyy} đến {endDate:dd/MM/yyyy}";
                worksheet.Range("A2:B2").Merge();
                worksheet.Cell(3, 1).Value = $"Loại sản phẩm: {(selectedCategory ?? "Tất cả")}";
                worksheet.Range("A3:B3").Merge();

                worksheet.Cell(5, 1).Value = lblTotalRevenue.Text;
                worksheet.Cell(6, 1).Value = lblOrderCount.Text;
                worksheet.Cell(7, 1).Value = lblCustomerCount.Text;
                worksheet.Cell(8, 1).Value = lblStockCount.Text;

                worksheet.Cell(10, 1).Value = "Sản phẩm bán chạy:";
                worksheet.Cell(11, 1).Value = "Tên sản phẩm";
                worksheet.Cell(11, 2).Value = "Số lượng bán";
                int row = 12;
                foreach (DataGridViewRow dataRow in dgvTopProducts.Rows)
                {
                    if (dataRow.Cells[0].Value != null)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.Cells["ProductName"].Value.ToString();
                        worksheet.Cell(row, 2).Value = (int)dataRow.Cells["TotalSold"].Value;
                        row++;
                    }
                }

                worksheet.Cell(row + 1, 1).Value = "Khách hàng tiềm năng:";
                worksheet.Cell(row + 2, 1).Value = "Tên khách hàng";
                worksheet.Cell(row + 2, 2).Value = "Tổng chi tiêu";
                row += 3;
                foreach (DataGridViewRow dataRow in dgvTopCustomers.Rows)
                {
                    if (dataRow.Cells[0].Value != null)
                    {
                        worksheet.Cell(row, 1).Value = dataRow.Cells["Username"].Value.ToString();
                        worksheet.Cell(row, 2).Value = (decimal)dataRow.Cells["TotalSpent"].Value;
                        worksheet.Cell(row, 2).Style.NumberFormat.Format = "#,##0.00";
                        row++;
                    }
                }

                worksheet.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn về trang chủ không?",
                "Xác nhận quay lại",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Form1 f = new Form1();
                f.Show();
                this.Close(); // Đóng form thống kê thay vì ẩn
            }
        }
    }
}