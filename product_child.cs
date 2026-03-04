// File: product_child.cs

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace shopQuanAo
{
    public partial class product_child : Form
    {
        private int productId;

        public product_child()
        {
            InitializeComponent();
            // Đặt SizeMode cho productPic là Zoom để ảnh vừa khít khung
            productPic.SizeMode = PictureBoxSizeMode.Zoom;

            // Đặt màu chữ cho các Label (xanh đậm - DarkBlue)
            lblProductName.ForeColor = Color.DarkBlue;
            lblProductPrice.ForeColor = Color.DarkBlue;
            lblProductDes.ForeColor = Color.DarkBlue;
            lblProductCategory.ForeColor = Color.DarkBlue;
        }

        public product_child(int id, string name, decimal price, string description, string imagePath, string category) : this()
        {
            productId = id;
            lblProductName.Text = name;
            lblProductPrice.Text = price.ToString("C");
            lblProductDes.Text = description;
            lblProductCategory.Text = category;
            if (!string.IsNullOrEmpty(imagePath))
            {
                try
                {
                    productPic.Image = Image.FromFile(imagePath);
                }
                catch
                {
                    productPic.Image = null;
                }
            }
            this.Tag = productId;
        }

        private void product_child_Load(object sender, EventArgs e)
        {
        }

        private void orderBtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dbContext = new clothing_shopEntities())
                {
                    // 1. Kiểm tra người dùng đã đăng nhập chưa
                    int userId = Program.CurrentUserID;
                    if (userId <= 0)
                    {
                        MessageBox.Show("Vui lòng đăng nhập để thêm sản phẩm vào giỏ hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 2. Kiểm tra UserID có tồn tại trong bảng User không
                    var user = dbContext.Users.Find(userId);
                    if (user == null)
                    {
                        MessageBox.Show("Người dùng không tồn tại! Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // Chuyển về form đăng nhập
                        this.ParentForm?.Hide();
                        login loginForm = new login();
                        loginForm.Show();
                        return;
                    }

                    // 3. Kiểm tra sản phẩm có tồn tại không
                    var product = dbContext.Products.Find(productId);
                    if (product == null)
                    {
                        MessageBox.Show("Sản phẩm không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 4. Kiểm tra số lượng tồn kho
                    if (product.Stock <= 0)
                    {
                        MessageBox.Show("Sản phẩm đã hết hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 5. Kiểm tra hoặc tạo giỏ hàng cho người dùng
                    var cart = dbContext.Carts.FirstOrDefault(c => c.UserID == userId);
                    if (cart == null)
                    {
                        cart = new Cart
                        {
                            UserID = userId,
                            CreatedAt = DateTime.Now // Gán giá trị cho CreatedAt
                        };
                        dbContext.Carts.Add(cart);
                        dbContext.SaveChanges();
                    }

                    // 6. Kiểm tra xem sản phẩm đã có trong giỏ hàng chưa
                    var cartItem = dbContext.Cart_Items
                        .FirstOrDefault(ci => ci.CartID == cart.CartID && ci.ProductID == productId);

                    if (cartItem != null)
                    {
                        // Nếu sản phẩm đã có trong giỏ, tăng số lượng
                        if (product.Stock < cartItem.Quantity + 1)
                        {
                            MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.Stock} trong kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        cartItem.Quantity += 1;
                    }
                    else
                    {
                        // Nếu sản phẩm chưa có, thêm mới
                        cartItem = new Cart_Items
                        {
                            CartID = cart.CartID,
                            ProductID = productId,
                            Quantity = 1,
                            AddedAt = DateTime.Now // Gán giá trị cho AddedAt
                        };
                        dbContext.Cart_Items.Add(cartItem);
                    }

                    // 7. Lưu thay đổi
                    dbContext.SaveChanges();
                    MessageBox.Show("Đã thêm sản phẩm vào giỏ hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                // Hiển thị cả InnerException để dễ debug
                string errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nChi tiết: {ex.InnerException.Message}";
                }
                MessageBox.Show($"Lỗi khi thêm sản phẩm vào giỏ hàng: {errorMessage}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void noteBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã thêm vào danh sách yêu thích!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}