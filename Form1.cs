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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Đặt form ở trạng thái toàn màn hình khi tải
            this.WindowState = FormWindowState.Maximized;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            // Căn giữa label3 theo chiều ngang khi form thay đổi kích thước
            label3.Left = (this.ClientSize.Width - label3.Width) / 2;
        }
        private bool isLogoutConfirmed = false;
        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn đăng xuất khỏi hệ thống?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                isLogoutConfirmed = true; // Đánh dấu đã xác nhận đăng xuất
                login f = new login();
                f.Show();
                this.Close(); // Đóng form Form1
            }
            // Khi nhấn "No", không làm gì, giữ form mở
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Chỉ hiển thị hộp thoại xác nhận nếu chưa đăng xuất và form đang đóng bởi người dùng
            if (!isLogoutConfirmed && e.CloseReason == CloseReason.UserClosing)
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
                    // Đóng tất cả các form khác
                    foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
                    {
                        if (form != this)
                        {
                            form.Close();
                        }
                    }
                    Application.Exit(); // Thoát ứng dụng
                }
            }
        }

        private void quảnLýSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            form_manage f = new form_manage();
            f.Show();
        }

        private void shopBánHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            trangchu f = new trangchu();
            f.Show(this);
        }

        private void manageCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            manage_customer f = new manage_customer();
            f.Show();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            StatisticsForm f = new StatisticsForm(this); // Truyền Form1 (this) làm parentForm
            f.FormClosed += (s, args) => this.Show(); // Hiển thị lại Form1 khi StatisticsForm đóng
            f.Show();
        }

        private void ordersToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Hide();
            manage_order f = new manage_order(null); // Truyền null vì manage_order yêu cầu tham số trangchu, nhưng đây là Form1
            f.FormClosed += (s, args) => this.Show(); // Hiển thị lại Form1 khi manage_order đóng
            f.Show();
        }
    }
}