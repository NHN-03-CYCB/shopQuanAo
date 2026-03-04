using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace shopQuanAo
{
    public partial class my_orders : Form
    {
        private readonly clothing_shopEntities dbContext;
        private int userId;
        private bool isExit = true;
        private readonly trangchu parentForm;
        private DataTable ordersTable; // Lưu trữ toàn bộ đơn hàng
        private DataTable orderItemsTable; // Lưu trữ toàn bộ chi tiết đơn hàng
        private const int PageSize = 10; // Số dòng mỗi trang
        private int currentPageOrders = 1; // Trang hiện tại cho đơn hàng
        private int totalPagesOrders = 1; // Tổng số trang cho đơn hàng
        private int currentPageOrderItems = 1; // Trang hiện tại cho chi tiết đơn hàng
        private int totalPagesOrderItems = 1; // Tổng số trang cho chi tiết đơn hàng

        public my_orders(trangchu parent)
        {
            InitializeComponent();
            dbContext = new clothing_shopEntities();
            userId = Program.CurrentUserID;
            parentForm = parent;
            this.StartPosition = FormStartPosition.CenterScreen;
            LoadOrders();
            dataGridViewOrders.SelectionChanged += new EventHandler(dataGridViewOrders_SelectionChanged);
            dataGridViewOrders.CellClick += new DataGridViewCellEventHandler(dataGridViewOrders_CellClick);
            dataGridViewOrders.CellFormatting += new DataGridViewCellFormattingEventHandler(dataGridViewOrders_CellFormatting);
        }

        private void LoadOrders()
        {
            try
            {
                if (userId <= 0)
                {
                    MessageBox.Show("Không thể xác định người dùng! Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    login loginForm = new login();
                    loginForm.Show();
                    isExit = false;
                    this.Close();
                    return;
                }

                var orders = (from o in dbContext.Orders
                              where o.UserID == userId
                              select new
                              {
                                  o.OrderID,
                                  o.OrderDate,
                                  o.TotalAmount,
                                  o.OrderStatus
                              }).ToList();

                ordersTable = new DataTable();
                ordersTable.Columns.Add("OrderID", typeof(int));
                ordersTable.Columns.Add("OrderDate", typeof(DateTime));
                ordersTable.Columns.Add("TotalAmount", typeof(decimal));
                ordersTable.Columns.Add("OrderStatus", typeof(string));

                foreach (var order in orders)
                {
                    ordersTable.Rows.Add(order.OrderID, order.OrderDate, order.TotalAmount, order.OrderStatus);
                }

                // Tính tổng số trang
                totalPagesOrders = (int)Math.Ceiling((double)ordersTable.Rows.Count / PageSize);
                currentPageOrders = 1; // Đặt lại về trang đầu tiên

                // Cập nhật dữ liệu hiển thị theo trang
                UpdateOrdersPagination();

                if (ordersTable.Rows.Count > 0)
                {
                    dataGridViewOrders.Columns["OrderID"].HeaderText = "Mã đơn hàng";
                    dataGridViewOrders.Columns["OrderDate"].HeaderText = "Ngày đặt hàng";
                    dataGridViewOrders.Columns["TotalAmount"].HeaderText = "Tổng tiền";
                    dataGridViewOrders.Columns["OrderStatus"].HeaderText = "Trạng thái";
                }

                if (!dataGridViewOrders.Columns.Contains("CancelOrder"))
                {
                    DataGridViewButtonColumn cancelColumn = new DataGridViewButtonColumn
                    {
                        Name = "CancelOrder",
                        HeaderText = "Hủy đơn hàng",
                        Text = "Hủy",
                        UseColumnTextForButtonValue = true
                    };
                    dataGridViewOrders.Columns.Add(cancelColumn);
                }

                if (!dataGridViewOrders.Columns.Contains("Reorder"))
                {
                    DataGridViewButtonColumn reorderColumn = new DataGridViewButtonColumn
                    {
                        Name = "Reorder",
                        HeaderText = "Đặt lại",
                        Text = "Đặt lại",
                        UseColumnTextForButtonValue = true
                    };
                    dataGridViewOrders.Columns.Add(reorderColumn);
                }

                dataGridViewOrderItems.DataSource = null;
                orderItemsTable = null;
                UpdateOrderItemsPagination();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrdersPagination()
        {
            if (ordersTable == null || ordersTable.Rows.Count == 0)
            {
                dataGridViewOrders.DataSource = null;
                lblPageOrders.Text = "Trang 1/1";
                btnPrevOrders.Enabled = false;
                btnNextOrders.Enabled = false;
                return;
            }

            // Tính chỉ số bắt đầu và kết thúc cho trang hiện tại
            int startIndex = (currentPageOrders - 1) * PageSize;
            int endIndex = Math.Min(startIndex + PageSize, ordersTable.Rows.Count);

            // Tạo DataTable mới cho trang hiện tại
            DataTable pageTable = ordersTable.Clone();
            for (int i = startIndex; i < endIndex; i++)
            {
                pageTable.ImportRow(ordersTable.Rows[i]);
            }

            // Gán dữ liệu vào DataGridView
            dataGridViewOrders.DataSource = null;
            dataGridViewOrders.DataSource = pageTable;
            dataGridViewOrders.AllowUserToAddRows = false; // Tắt dòng trống

            // Cập nhật nhãn trang và trạng thái nút
            lblPageOrders.Text = $"Trang {currentPageOrders}/{totalPagesOrders}";
            btnPrevOrders.Enabled = currentPageOrders > 1;
            btnNextOrders.Enabled = currentPageOrders < totalPagesOrders;
        }

        private void btnPrevOrders_Click(object sender, EventArgs e)
        {
            if (currentPageOrders > 1)
            {
                currentPageOrders--;
                UpdateOrdersPagination();
            }
        }

        private void btnNextOrders_Click(object sender, EventArgs e)
        {
            if (currentPageOrders < totalPagesOrders)
            {
                currentPageOrders++;
                UpdateOrdersPagination();
            }
        }

        private void dataGridViewOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewOrders.Rows.Count == 0 || dataGridViewOrders.SelectedRows.Count == 0)
            {
                dataGridViewOrderItems.DataSource = null;
                orderItemsTable = null;
                UpdateOrderItemsPagination();
                return;
            }

            int orderId = Convert.ToInt32(dataGridViewOrders.SelectedRows[0].Cells["OrderID"].Value);
            try
            {
                var orderItems = (from oi in dbContext.Order_Items
                                  join p in dbContext.Products on oi.ProductID equals p.ProductID into prodJoin
                                  from p in prodJoin.DefaultIfEmpty()
                                  where oi.OrderID == orderId
                                  select new
                                  {
                                      oi.OrderItemID,
                                      oi.ProductID,
                                      ProductName = p != null ? p.ProductName : "Sản phẩm không tồn tại",
                                      oi.Quantity,
                                      oi.PriceAtOrder
                                  }).ToList();

                orderItemsTable = new DataTable();
                orderItemsTable.Columns.Add("OrderItemID", typeof(int));
                orderItemsTable.Columns.Add("ProductID", typeof(int));
                orderItemsTable.Columns.Add("ProductName", typeof(string));
                orderItemsTable.Columns.Add("Quantity", typeof(int));
                orderItemsTable.Columns.Add("PriceAtOrder", typeof(decimal));

                foreach (var item in orderItems)
                {
                    orderItemsTable.Rows.Add(item.OrderItemID, item.ProductID, item.ProductName, item.Quantity, item.PriceAtOrder);
                }

                // Tính tổng số trang
                totalPagesOrderItems = (int)Math.Ceiling((double)orderItemsTable.Rows.Count / PageSize);
                currentPageOrderItems = 1; // Đặt lại về trang đầu tiên

                // Cập nhật dữ liệu hiển thị theo trang
                UpdateOrderItemsPagination();

                if (orderItemsTable.Rows.Count > 0)
                {
                    dataGridViewOrderItems.Columns["OrderItemID"].HeaderText = "Mã chi tiết";
                    dataGridViewOrderItems.Columns["ProductID"].HeaderText = "Mã sản phẩm";
                    dataGridViewOrderItems.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                    dataGridViewOrderItems.Columns["Quantity"].HeaderText = "Số lượng";
                    dataGridViewOrderItems.Columns["PriceAtOrder"].HeaderText = "Giá tại thời điểm đặt";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrderItemsPagination()
        {
            if (orderItemsTable == null || orderItemsTable.Rows.Count == 0)
            {
                dataGridViewOrderItems.DataSource = null;
                lblPageOrderItems.Text = "Trang 1/1";
                btnPrevOrderItems.Enabled = false;
                btnNextOrderItems.Enabled = false;
                return;
            }

            // Tính chỉ số bắt đầu và kết thúc cho trang hiện tại
            int startIndex = (currentPageOrderItems - 1) * PageSize;
            int endIndex = Math.Min(startIndex + PageSize, orderItemsTable.Rows.Count);

            // Tạo DataTable mới cho trang hiện tại
            DataTable pageTable = orderItemsTable.Clone();
            for (int i = startIndex; i < endIndex; i++)
            {
                pageTable.ImportRow(orderItemsTable.Rows[i]);
            }

            // Gán dữ liệu vào DataGridView
            dataGridViewOrderItems.DataSource = null;
            dataGridViewOrderItems.DataSource = pageTable;
            dataGridViewOrderItems.AllowUserToAddRows = false; // Tắt dòng trống

            // Cập nhật nhãn trang và trạng thái nút
            lblPageOrderItems.Text = $"Trang {currentPageOrderItems}/{totalPagesOrderItems}";
            btnPrevOrderItems.Enabled = currentPageOrderItems > 1;
            btnNextOrderItems.Enabled = currentPageOrderItems < totalPagesOrderItems;
        }

        private void btnPrevOrderItems_Click(object sender, EventArgs e)
        {
            if (currentPageOrderItems > 1)
            {
                currentPageOrderItems--;
                UpdateOrderItemsPagination();
            }
        }

        private void btnNextOrderItems_Click(object sender, EventArgs e)
        {
            if (currentPageOrderItems < totalPagesOrderItems)
            {
                currentPageOrderItems++;
                UpdateOrderItemsPagination();
            }
        }

        private void dataGridViewOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewOrders.Rows[e.RowIndex];
                string orderStatus = row.Cells["OrderStatus"].Value?.ToString();

                // Chỉ hiển thị nút "Hủy" cho đơn hàng "Pending"
                if (e.ColumnIndex == dataGridViewOrders.Columns["CancelOrder"]?.Index)
                {
                    if (orderStatus != "Pending")
                    {
                        e.Value = "";
                    }
                }

                // Chỉ hiển thị nút "Đặt lại" cho đơn hàng "Delivered"
                if (e.ColumnIndex == dataGridViewOrders.Columns["Reorder"]?.Index)
                {
                    if (orderStatus != "Delivered")
                    {
                        e.Value = "";
                        e.FormattingApplied = true;
                    }
                    else
                    {
                        e.Value = "Đặt lại";
                        e.FormattingApplied = true;
                    }
                }
            }
        }

        private void dataGridViewOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Xử lý nút "Hủy đơn hàng"
            if (e.ColumnIndex == dataGridViewOrders.Columns["CancelOrder"]?.Index)
            {
                int orderId;
                try
                {
                    orderId = Convert.ToInt32(dataGridViewOrders.Rows[e.RowIndex].Cells["OrderID"].Value);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lấy OrderID: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var order = dbContext.Orders.Find(orderId);
                if (order == null)
                {
                    MessageBox.Show("Đơn hàng không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (order.OrderStatus != "Pending")
                {
                    MessageBox.Show("Chỉ có thể hủy đơn hàng ở trạng thái 'Pending'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn hủy đơn hàng này không?",
                    "Xác nhận hủy đơn hàng",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var orderItems = dbContext.Order_Items.Where(oi => oi.OrderID == orderId).ToList();
                        foreach (var item in orderItems)
                        {
                            var product = dbContext.Products.Find(item.ProductID);
                            if (product != null)
                            {
                                product.Stock += item.Quantity;
                            }
                            else
                            {
                                MessageBox.Show($"Sản phẩm với ID {item.ProductID} không tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }

                        order.OrderStatus = "Cancelled";
                        dbContext.SaveChanges();

                        MessageBox.Show("Đã hủy đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi hủy đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            // Xử lý nút "Đặt lại"
            if (e.ColumnIndex == dataGridViewOrders.Columns["Reorder"]?.Index)
            {
                int orderId = Convert.ToInt32(dataGridViewOrders.Rows[e.RowIndex].Cells["OrderID"].Value);
                var order = dbContext.Orders.Find(orderId);
                if (order == null)
                {
                    MessageBox.Show("Đơn hàng không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (order.OrderStatus != "Delivered")
                {
                    MessageBox.Show("Chỉ có thể đặt lại đơn hàng ở trạng thái 'Delivered'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var orderItems = dbContext.Order_Items.Where(oi => oi.OrderID == orderId).ToList();
                if (!orderItems.Any())
                {
                    MessageBox.Show("Đơn hàng không có sản phẩm để đặt lại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn đặt lại đơn hàng này không? Đơn hàng mới sẽ có trạng thái 'Pending'.",
                    "Xác nhận đặt lại",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Kiểm tra số lượng tồn kho
                        foreach (var item in orderItems)
                        {
                            var product = dbContext.Products.Find(item.ProductID);
                            if (product == null)
                            {
                                MessageBox.Show($"Sản phẩm với ID {item.ProductID} không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            if (product.Stock < item.Quantity)
                            {
                                MessageBox.Show($"Sản phẩm '{product.ProductName}' không đủ số lượng trong kho để đặt lại đơn hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Tạo đơn hàng mới
                        var newOrder = new Order
                        {
                            UserID = userId,
                            OrderDate = DateTime.Now,
                            TotalAmount = orderItems.Sum(oi => oi.Quantity * oi.PriceAtOrder),
                            OrderStatus = "Pending"
                        };
                        dbContext.Orders.Add(newOrder);
                        dbContext.SaveChanges();

                        // Thêm các mục vào đơn hàng mới
                        foreach (var item in orderItems)
                        {
                            var newOrderItem = new Order_Items
                            {
                                OrderID = newOrder.OrderID,
                                ProductID = item.ProductID,
                                Quantity = item.Quantity,
                                PriceAtOrder = item.PriceAtOrder
                            };
                            dbContext.Order_Items.Add(newOrderItem);

                            // Giảm số lượng tồn kho
                            var product = dbContext.Products.Find(item.ProductID);
                            if (product != null)
                            {
                                product.Stock -= item.Quantity;
                            }
                        }

                        dbContext.SaveChanges();

                        MessageBox.Show("Đã đặt lại đơn hàng thành công! Đơn hàng mới có trạng thái 'Pending'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi đặt lại đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void my_orders_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isExit)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lblPageOrderItems_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Bạn có chắc chắn muốn quay lại trang chủ không?",
               "Xác nhận quay lại",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                isExit = false;
                parentForm.Show();
                this.Close();
            }
        }
    }
}