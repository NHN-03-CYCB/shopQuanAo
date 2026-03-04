using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace shopQuanAo
{
    public partial class manage_cart : Form
    {
        private readonly clothing_shopEntities dbContext;
        private bool isExit = true;
        private int userId;
        private readonly trangchu parentForm;
        private DataTable cartItemsTable; // Lưu trữ toàn bộ giỏ hàng
        private const int PageSize = 10; // Số dòng mỗi trang
        private int currentPage = 1; // Trang hiện tại
        private int totalPages = 1; // Tổng số trang

        public manage_cart(trangchu parent)
        {
            InitializeComponent();
            dbContext = new clothing_shopEntities();
            userId = Program.CurrentUserID;
            parentForm = parent;
            this.StartPosition = FormStartPosition.CenterScreen;
            LoadCartItems();
            dataGridViewCart.CellClick += new DataGridViewCellEventHandler(dataGridViewCart_CellClick);
            dataGridViewCart.CellContentClick += new DataGridViewCellEventHandler(dataGridViewCart_CellContentClick);
        }

        private void LoadCartItems()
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

                var cart = dbContext.Carts.FirstOrDefault(c => c.UserID == userId);
                if (cart == null)
                {
                    cart = new Cart { UserID = userId, CreatedAt = DateTime.Now };
                    dbContext.Carts.Add(cart);
                    dbContext.SaveChanges();
                }

                var cartItems = (from ci in dbContext.Cart_Items
                                 join p in dbContext.Products on ci.ProductID equals p.ProductID into prodJoin
                                 from p in prodJoin.DefaultIfEmpty()
                                 where ci.CartID == cart.CartID
                                 select new
                                 {
                                     ci.CartItemID,
                                     ci.ProductID,
                                     ProductName = p != null ? p.ProductName : "Sản phẩm không tồn tại",
                                     Price = p != null ? p.Price : 0m,
                                     ci.Quantity,
                                     Total = p != null ? ci.Quantity * p.Price : 0m
                                 }).ToList();

                if (cartItems.Any())
                {
                    // Tạo DataTable để lưu trữ toàn bộ dữ liệu
                    cartItemsTable = new DataTable();
                    cartItemsTable.Columns.Add("Select", typeof(bool)); // Cột checkbox
                    cartItemsTable.Columns.Add("CartItemID", typeof(int));
                    cartItemsTable.Columns.Add("ProductID", typeof(int));
                    cartItemsTable.Columns.Add("ProductName", typeof(string));
                    cartItemsTable.Columns.Add("Price", typeof(decimal));
                    cartItemsTable.Columns.Add("Quantity", typeof(int));
                    cartItemsTable.Columns.Add("Total", typeof(decimal));

                    foreach (var item in cartItems)
                    {
                        cartItemsTable.Rows.Add(false, item.CartItemID, item.ProductID, item.ProductName, item.Price, item.Quantity, item.Total);
                    }

                    // Tính tổng số trang
                    totalPages = (int)Math.Ceiling((double)cartItemsTable.Rows.Count / PageSize);
                    currentPage = 1; // Đặt lại về trang đầu tiên

                    // Cập nhật dữ liệu hiển thị theo trang
                    UpdatePagination();

                    // Định dạng DataGridView
                    dataGridViewCart.Columns["Select"].HeaderText = "Chọn";
                    dataGridViewCart.Columns["CartItemID"].HeaderText = "Mã chi tiết";
                    dataGridViewCart.Columns["ProductID"].HeaderText = "Mã sản phẩm";
                    dataGridViewCart.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                    dataGridViewCart.Columns["Price"].HeaderText = "Giá";
                    dataGridViewCart.Columns["Price"].DefaultCellStyle.Format = "C";
                    dataGridViewCart.Columns["Quantity"].HeaderText = "Số lượng";
                    dataGridViewCart.Columns["Total"].HeaderText = "Tổng cộng";
                    dataGridViewCart.Columns["Total"].DefaultCellStyle.Format = "C";

                    // Thêm cột "Xóa" nếu chưa có
                    if (!dataGridViewCart.Columns.Contains("RemoveItem"))
                    {
                        DataGridViewButtonColumn removeColumn = new DataGridViewButtonColumn
                        {
                            Name = "RemoveItem",
                            HeaderText = "Xóa",
                            Text = "Xóa",
                            UseColumnTextForButtonValue = true
                        };
                        dataGridViewCart.Columns.Add(removeColumn);
                        dataGridViewCart.Columns["RemoveItem"].ReadOnly = true; // Cột nút "Xóa" không cần chỉnh sửa
                    }

                    // Cập nhật tổng tiền
                    UpdateTotalAmount();
                }
                else
                {
                    MessageBox.Show("Giỏ hàng của bạn đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dataGridViewCart.DataSource = null;
                    cartItemsTable = null;
                    lblPage.Text = "Trang 1/1";
                    btnPrev.Enabled = false;
                    btnNext.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải giỏ hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePagination()
        {
            if (cartItemsTable == null || cartItemsTable.Rows.Count == 0)
            {
                dataGridViewCart.DataSource = null;
                lblPage.Text = "Trang 1/1";
                btnPrev.Enabled = false;
                btnNext.Enabled = false;
                return;
            }

            // Tính chỉ số bắt đầu và kết thúc cho trang hiện tại
            int startIndex = (currentPage - 1) * PageSize;
            int endIndex = Math.Min(startIndex + PageSize, cartItemsTable.Rows.Count);

            // Tạo DataTable mới cho trang hiện tại
            DataTable pageTable = cartItemsTable.Clone();
            for (int i = startIndex; i < endIndex; i++)
            {
                pageTable.ImportRow(cartItemsTable.Rows[i]);
            }

            // Gán dữ liệu vào DataGridView
            dataGridViewCart.DataSource = null;
            dataGridViewCart.DataSource = pageTable;
            dataGridViewCart.AllowUserToAddRows = false; // Tắt dòng trống
            dataGridViewCart.ReadOnly = false; // Cho phép chỉnh sửa (để checkbox hoạt động)
            dataGridViewCart.Columns["Select"].ReadOnly = false; // Đảm bảo cột checkbox có thể chỉnh sửa
            dataGridViewCart.Columns["CartItemID"].ReadOnly = true;
            dataGridViewCart.Columns["ProductID"].ReadOnly = true;
            dataGridViewCart.Columns["ProductName"].ReadOnly = true;
            dataGridViewCart.Columns["Price"].ReadOnly = true;
            dataGridViewCart.Columns["Quantity"].ReadOnly = true;
            dataGridViewCart.Columns["Total"].ReadOnly = true;

            // Cập nhật nhãn trang và trạng thái nút
            lblPage.Text = $"Trang {currentPage}/{totalPages}";
            btnPrev.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                UpdatePagination();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                UpdatePagination();
            }
        }

        private void UpdateTotalAmount()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dataGridViewCart.Rows)
            {
                bool isSelected = Convert.ToBoolean(row.Cells["Select"].Value);
                if (isSelected)
                {
                    total += Convert.ToDecimal(row.Cells["Total"].Value);
                }
            }
            lblTotal.Text = $"Tổng tiền: {total:C}";
        }

        private void dataGridViewCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewCart.Columns["Select"].Index && e.RowIndex >= 0)
            {
                dataGridViewCart.CommitEdit(DataGridViewDataErrorContexts.Commit);
                UpdateTotalAmount();
            }
        }

        private void dataGridViewCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewCart.Columns["RemoveItem"]?.Index && e.RowIndex >= 0)
            {
                int cartItemId = Convert.ToInt32(dataGridViewCart.Rows[e.RowIndex].Cells["CartItemID"].Value);
                int productId = Convert.ToInt32(dataGridViewCart.Rows[e.RowIndex].Cells["ProductID"].Value);
                int quantity = Convert.ToInt32(dataGridViewCart.Rows[e.RowIndex].Cells["Quantity"].Value);

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa sản phẩm này khỏi giỏ hàng không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var cartItem = dbContext.Cart_Items.Find(cartItemId);
                        if (cartItem != null)
                        {
                            var product = dbContext.Products.Find(productId);
                            if (product != null)
                            {
                                product.Stock += quantity;
                            }
                            else
                            {
                                MessageBox.Show($"Sản phẩm với ID {productId} không tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                            dbContext.Cart_Items.Remove(cartItem);
                            dbContext.SaveChanges();
                            MessageBox.Show("Xóa sản phẩm khỏi giỏ hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadCartItems();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnUpdateQuantity_Click(object sender, EventArgs e)
        {
            if (dataGridViewCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để cập nhật số lượng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int newQuantity) || newQuantity <= 0)
            {
                MessageBox.Show("Số lượng phải là một số nguyên dương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int cartItemId = Convert.ToInt32(dataGridViewCart.SelectedRows[0].Cells["CartItemID"].Value);
                var cartItem = dbContext.Cart_Items.Find(cartItemId);
                if (cartItem != null)
                {
                    var product = dbContext.Products.Find(cartItem.ProductID);
                    if (product == null)
                    {
                        MessageBox.Show("Sản phẩm không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int quantityDifference = newQuantity - cartItem.Quantity;
                    if (quantityDifference > 0 && product.Stock < quantityDifference)
                    {
                        MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.Stock} trong kho!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    product.Stock -= quantityDifference;
                    cartItem.Quantity = newQuantity;
                    dbContext.SaveChanges();
                    MessageBox.Show("Cập nhật số lượng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCartItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật số lượng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            try
            {
                var cart = dbContext.Carts.FirstOrDefault(c => c.UserID == userId);
                if (cart == null || !dbContext.Cart_Items.Any(ci => ci.CartID == cart.CartID))
                {
                    MessageBox.Show("Giỏ hàng của bạn đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy danh sách sản phẩm được chọn
                var selectedItems = (from DataGridViewRow row in dataGridViewCart.Rows
                                     where Convert.ToBoolean(row.Cells["Select"].Value)
                                     select new
                                     {
                                         CartItemID = Convert.ToInt32(row.Cells["CartItemID"].Value),
                                         ProductID = Convert.ToInt32(row.Cells["ProductID"].Value),
                                         Quantity = Convert.ToInt32(row.Cells["Quantity"].Value),
                                         Price = Convert.ToDecimal(row.Cells["Price"].Value)
                                     }).ToList();

                if (!selectedItems.Any())
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một sản phẩm để đặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn đặt hàng các sản phẩm đã chọn không?",
                    "Xác nhận đặt hàng",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Kiểm tra số lượng tồn kho
                    foreach (var item in selectedItems)
                    {
                        var product = dbContext.Products.Find(item.ProductID);
                        if (product == null)
                        {
                            MessageBox.Show($"Sản phẩm với ID {item.ProductID} không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        if (product.Stock < item.Quantity)
                        {
                            MessageBox.Show($"Sản phẩm '{product.ProductName}' không đủ số lượng trong kho!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Tạo đơn hàng mới
                    decimal totalAmount = selectedItems.Sum(item => item.Quantity * item.Price);
                    var order = new Order
                    {
                        UserID = userId,
                        OrderDate = DateTime.Now,
                        TotalAmount = totalAmount,
                        OrderStatus = "Pending"
                    };
                    dbContext.Orders.Add(order);
                    dbContext.SaveChanges();

                    // Thêm các sản phẩm vào Order_Items và cập nhật số lượng tồn kho
                    foreach (var item in selectedItems)
                    {
                        var product = dbContext.Products.Find(item.ProductID);
                        var orderItem = new Order_Items
                        {
                            OrderID = order.OrderID,
                            ProductID = item.ProductID,
                            Quantity = item.Quantity,
                            PriceAtOrder = item.Price
                        };
                        dbContext.Order_Items.Add(orderItem);

                        product.Stock -= item.Quantity;

                        // Xóa sản phẩm khỏi giỏ hàng
                        var cartItem = dbContext.Cart_Items.Find(item.CartItemID);
                        if (cartItem != null)
                        {
                            dbContext.Cart_Items.Remove(cartItem);
                        }
                    }

                    dbContext.SaveChanges();
                    MessageBox.Show("Đặt hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCartItems();
                }
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nChi tiết: {ex.InnerException.Message}";
                }
                MessageBox.Show($"Lỗi khi đặt hàng: {errorMessage}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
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

        private void manage_cart_FormClosing(object sender, FormClosingEventArgs e)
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
    }
}