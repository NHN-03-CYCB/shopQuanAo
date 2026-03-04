using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shopQuanAo
{
    public partial class createAccount : Form
    {
        bool isThoat = true;
        public createAccount()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void createAccount_Load(object sender, EventArgs e)
        {
            // Đặt con trỏ vào ô txtUser khi form được tải
            txtUser.Focus();
        }

        private void createBtn_Click(object sender, EventArgs e) // Đổi từ resBtn_Click thành createBtn_Click
        {
            // Lấy thông tin từ các TextBox
            string username = txtUser.Text.Trim(); // Tên đăng nhập
            string password = txtPass.Text.Trim(); // Mật khẩu
            string confirmPassword = txtCofirmPass.Text.Trim(); // Xác nhận mật khẩu
            string fullName = txtName.Text.Trim(); // Họ tên
            string address = txtAddress.Text.Trim(); // Địa chỉ
            string phone = txtSDT.Text.Trim();


            // Kiểm tra thông tin nhập vào
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc (Tên đăng nhập, Mật khẩu, Xác nhận mật khẩu, Họ tên)!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mật khẩu và xác nhận mật khẩu có khớp không
            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu và Xác nhận mật khẩu không khớp!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kết nối với cơ sở dữ liệu và kiểm tra xem tên đăng nhập đã tồn tại chưa
            using (var context = new clothing_shopEntities())
            {
                var existingUser = context.Users.FirstOrDefault(u => u.Username == username);
                if (existingUser != null)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại! Vui lòng chọn tên khác.",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Tạo tài khoản mới
                var newUser = new User
                {
                    Username = username,
                    Password = password,
                    FullName = fullName,
                    Role = "Customer", // Mặc định là user, bạn có thể thay đổi nếu cần
                    Address = address,
                    Phone = phone
                };

                // Thêm vào cơ sở dữ liệu
                context.Users.Add(newUser);
                context.SaveChanges();

                // Thông báo thành công
                MessageBox.Show("Tạo tài khoản thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Quay lại form đăng nhập
                isThoat = false;
                login loginForm = new login();
                loginForm.Show();
                this.Close();
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            // Quay lại form đăng nhập
            isThoat = false;
            login loginForm = new login();
            loginForm.Show();
            this.Close();
        }

        private void createAccount_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(isThoat)
                Application.Exit();
        }
    }
}