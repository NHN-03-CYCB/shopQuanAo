using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shopQuanAo
{
    public partial class login : Form
    {
        private bool isExitConfirmed = false; // Biến kiểm soát việc xác nhận thoát

        public login()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void login_Load(object sender, EventArgs e) // Thêm sự kiện Load
        {
            // Code xử lý khi form được tải
            // Ví dụ: Đặt con trỏ vào ô txtUser khi form mở
            txtUser.Focus();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            // Lấy thông tin từ TextBox
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra xem người dùng có nhập đủ thông tin không
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kết nối với cơ sở dữ liệu và kiểm tra thông tin đăng nhập
            using (var context = new clothing_shopEntities())
            {
                var user = context.Users
                    .FirstOrDefault(u => u.Username == username && u.Password == password);

                if (user != null)
                {
                    Program.CurrentUserID = user.UserID;
                    
                    // Đăng nhập thành công, kiểm tra vai trò (Role)
                    if (user.Role == "Admin")
                    {
                        // Nếu là Admin, điều hướng đến Form1
                        Form1 f = new Form1();
                        f.Show();
                        this.Hide();
                    }
                    else if (user.Role == "Customer")
                    {
                        // Nếu là Customer, điều hướng đến trangchu
                        trangchu f = new trangchu();
                        f.Show();
                        this.Hide();
                    }
                    else
                    {
                        // Nếu Role không hợp lệ (không phải Admin hoặc Customer)
                        MessageBox.Show("Vai trò của tài khoản không hợp lệ!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Đăng nhập thất bại
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                isExitConfirmed = true; // Đánh dấu đã xác nhận thoát
                Application.Exit();
            }
        }

        private void login_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isExitConfirmed) // Chỉ hiển thị thông báo nếu chưa xác nhận thoát
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát chương trình không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true; // Hủy việc đóng form nếu người dùng chọn "No"
                }
                else
                {
                    isExitConfirmed = true; // Đánh dấu đã xác nhận thoát
                    Application.Exit();
                }
            }
        }

        private void resgisterBtn_Click(object sender, EventArgs e)
        {
            createAccount f = new createAccount();
            f.Show();
            this.Hide();
        }
    }
}