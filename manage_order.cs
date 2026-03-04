using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace shopQuanAo
{
    public partial class manage_order : Form
    {
        private readonly clothing_shopEntities dbContext;
        private bool isExit = true;
        private readonly trangchu parentForm; // Lưu instance của trangchu
        private DataTable ordersTable; // Lưu trữ toàn bộ đơn hàng
        private DataTable orderItemsTable; // Lưu trữ toàn bộ chi tiết đơn hàng
        private const int PageSize = 10; // Số dòng mỗi trang
        private int currentPageOrders = 1; // Trang hiện tại cho đơn hàng
        private int totalPagesOrders = 1; // Tổng số trang cho đơn hàng
        private int currentPageOrderItems = 1; // Trang hiện tại cho chi tiết đơn hàng
        private int totalPagesOrderItems = 1; // Tổng số trang cho chi tiết đơn hàng

        public manage_order(trangchu parent)
        {
            InitializeComponent();
            dbContext = new clothing_shopEntities();
            parentForm = parent; // Lưu instance của trangchu
            LoadOrders();
            InitializeOrderStatusComboBox();
            dataGridViewOrders.SelectionChanged += new EventHandler(dataGridViewOrders_SelectionChanged);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitializeOrderStatusComboBox()
        {
            cmbOrderStatus.Items.AddRange(new string[] { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" });
            cmbOrderStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadOrders(string searchKeyword = "")
        {
            try
            {
                var orders = (from o in dbContext.Orders
                              join u in dbContext.Users on o.UserID equals u.UserID into userJoin
                              from u in userJoin.DefaultIfEmpty()
                              where (string.IsNullOrEmpty(searchKeyword) ||
                                     o.UserID.ToString().Contains(searchKeyword) ||
                                     (u != null && u.Username.Contains(searchKeyword)) ||
                                     o.OrderStatus.Contains(searchKeyword))
                              select new
                              {
                                  o.OrderID,
                                  o.UserID,
                                  Username = u != null ? u.Username : "Khách vãng lai",
                                  o.OrderDate,
                                  o.TotalAmount,
                                  o.OrderStatus
                              }).ToList();

                ordersTable = new DataTable();
                ordersTable.Columns.Add("OrderID", typeof(int));
                ordersTable.Columns.Add("UserID", typeof(int));
                ordersTable.Columns.Add("Username", typeof(string));
                ordersTable.Columns.Add("OrderDate", typeof(DateTime));
                ordersTable.Columns.Add("TotalAmount", typeof(decimal));
                ordersTable.Columns.Add("OrderStatus", typeof(string));

                foreach (var order in orders)
                {
                    ordersTable.Rows.Add(order.OrderID, order.UserID, order.Username, order.OrderDate, order.TotalAmount, order.OrderStatus);
                }

                // Tính tổng số trang
                totalPagesOrders = (int)Math.Ceiling((double)ordersTable.Rows.Count / PageSize);
                currentPageOrders = 1; // Đặt lại về trang đầu tiên

                // Cập nhật dữ liệu hiển thị theo trang
                UpdateOrdersPagination();

                if (ordersTable.Rows.Count > 0)
                {
                    dataGridViewOrders.Columns["OrderID"].HeaderText = "Mã đơn hàng";
                    dataGridViewOrders.Columns["UserID"].HeaderText = "Mã khách hàng";
                    dataGridViewOrders.Columns["Username"].HeaderText = "Tên khách hàng";
                    dataGridViewOrders.Columns["OrderDate"].HeaderText = "Ngày đặt hàng";
                    dataGridViewOrders.Columns["TotalAmount"].HeaderText = "Tổng tiền";
                    dataGridViewOrders.Columns["OrderStatus"].HeaderText = "Trạng thái";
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
            if (dataGridViewOrders.SelectedRows.Count > 0)
            {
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

                    var order = dbContext.Orders.Find(orderId);
                    if (order != null)
                    {
                        cmbOrderStatus.SelectedItem = order.OrderStatus;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tải chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchKeyword = txtSearch.Text.Trim();
            LoadOrders(searchKeyword);
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để cập nhật trạng thái!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbOrderStatus.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái đơn hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dataGridViewOrders.SelectedRows[0].Cells["OrderID"].Value);
            string newStatus = cmbOrderStatus.SelectedItem.ToString();
            var order = dbContext.Orders.Find(orderId);

            if (order.OrderStatus == "Delivered" && newStatus != "Delivered")
            {
                MessageBox.Show("Không thể thay đổi trạng thái của đơn hàng đã giao!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (order.OrderStatus == "Cancelled" && newStatus != "Cancelled")
            {
                MessageBox.Show("Không thể thay đổi trạng thái của đơn hàng đã hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn cập nhật trạng thái đơn hàng này?",
                "Xác nhận cập nhật",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (order != null)
                    {
                        if (order.OrderStatus != "Cancelled" && newStatus == "Cancelled")
                        {
                            foreach (var item in order.Order_Items)
                            {
                                var product = dbContext.Products.Find(item.ProductID);
                                if (product != null)
                                {
                                    product.Stock += item.Quantity;
                                }
                            }
                        }
                        else if (order.OrderStatus == "Cancelled" && newStatus != "Cancelled")
                        {
                            foreach (var item in order.Order_Items)
                            {
                                var product = dbContext.Products.Find(item.ProductID);
                                if (product == null || product.Stock < item.Quantity)
                                {
                                    MessageBox.Show($"Sản phẩm '{product?.ProductName}' không đủ số lượng trong kho để khôi phục đơn hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                product.Stock -= item.Quantity;
                            }
                        }

                        order.OrderStatus = newStatus;
                        dbContext.SaveChanges();
                        MessageBox.Show("Cập nhật trạng thái đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật trạng thái đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dataGridViewOrders.SelectedRows[0].Cells["OrderID"].Value);
            var order = dbContext.Orders.Find(orderId);

            if (order.OrderStatus == "Delivered")
            {
                MessageBox.Show("Không thể xóa đơn hàng đã giao!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa đơn hàng này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (order != null)
                    {
                        if (order.OrderStatus != "Cancelled")
                        {
                            foreach (var item in order.Order_Items)
                            {
                                var product = dbContext.Products.Find(item.ProductID);
                                if (product != null)
                                {
                                    product.Stock += item.Quantity;
                                }
                            }
                        }

                        dbContext.Orders.Remove(order);
                        dbContext.SaveChanges();
                        MessageBox.Show("Xóa đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadOrders();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn về trang chủ không?",
                "Xác nhận quay lại",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                isExit = false;
                if (parentForm != null) // Kiểm tra parentForm không null
                {
                    parentForm.Show();
                }
                this.Close();
            }
        }

        private void manage_order_FormClosing(object sender, FormClosingEventArgs e)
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
                else
                {
                    Application.Exit();
                }
            }
        }

        private void dataGridViewOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}