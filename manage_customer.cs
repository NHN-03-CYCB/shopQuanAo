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
    public partial class manage_customer : Form
    {
        private bool isExit = true; 
        private int currentPage = 1; 
        private int pageSize = 10; 
        private int totalRecords = 0; 
        private int totalPages = 0; 

        public manage_customer()
        {
            InitializeComponent();
            LoadUsers(); 
            dataGridViewUsers.SelectionChanged += new EventHandler(dataGridViewUsers_SelectionChanged);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized; 
        }

        
        private void LoadUsers(string searchKeyword = "")
        {
            using (var db = new clothing_shopEntities())
            {
                
                totalRecords = db.Users
                    .Count(u => string.IsNullOrEmpty(searchKeyword) ||
                                u.FullName.Contains(searchKeyword) ||
                                u.Address.Contains(searchKeyword) ||
                                u.Phone.Contains(searchKeyword));

                
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                
                if (currentPage < 1) currentPage = 1;
                if (currentPage > totalPages && totalPages > 0) currentPage = totalPages;

                
                var users = db.Users
                    .Where(u => string.IsNullOrEmpty(searchKeyword) ||
                                u.FullName.Contains(searchKeyword) ||
                                u.Address.Contains(searchKeyword) ||
                                u.Phone.Contains(searchKeyword))
                    .Select(u => new
                    {
                        u.UserID,
                        u.FullName,
                        u.Address,
                        u.Role,
                        u.Phone
                    })
                    .OrderBy(u => u.UserID) 
                    .Skip((currentPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                dataGridViewUsers.DataSource = users;

         
                lblPage.Text = $"Trang {currentPage}/{totalPages}";

                btnPrev.Enabled = currentPage > 1;
                btnNext.Enabled = currentPage < totalPages;
            }
        }

        private void dataGridViewUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewUsers.SelectedRows[0];
                txtFullName.Text = selectedRow.Cells["FullName"].Value?.ToString() ?? "";
                txtAddress.Text = selectedRow.Cells["Address"].Value?.ToString() ?? "";
                cmbRole.SelectedItem = selectedRow.Cells["Role"].Value?.ToString() ?? "Customer";
                txtSDT.Text = selectedRow.Cells["Phone"].Value?.ToString() ?? "";
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            string searchKeyword = txtSearch.Text.Trim();
            LoadUsers(searchKeyword);
        }

 
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một người dùng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn sửa thông tin người dùng này?",
                "Xác nhận sửa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (var db = new clothing_shopEntities())
                {
                    int userId = (int)dataGridViewUsers.SelectedRows[0].Cells["UserID"].Value;
                    var user = db.Users.Find(userId);
                    if (user != null)
                    {
                        user.FullName = txtFullName.Text;
                        user.Address = txtAddress.Text;
                        user.Role = cmbRole.SelectedItem.ToString();
                        user.Phone = txtSDT.Text;
                        db.SaveChanges();
                        MessageBox.Show("Sửa thông tin người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một người dùng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa người dùng này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (var db = new clothing_shopEntities())
                {
                    int userId = (int)dataGridViewUsers.SelectedRows[0].Cells["UserID"].Value;
                    var user = db.Users.Find(userId);
                    if (user != null)
                    {
                        db.Users.Remove(user);
                        db.SaveChanges();
                        MessageBox.Show("Xóa người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                    }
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
                Form1 f = new Form1();
                f.Show();
                this.Close();
            }
        }

        private void manage_customer_FormClosing(object sender, FormClosingEventArgs e)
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
                    isExit = false;
                    Application.Exit();
                }
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadUsers(txtSearch.Text.Trim());
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadUsers(txtSearch.Text.Trim());
            }
        }

        private void manage_customer_Load(object sender, EventArgs e)
        {
        }

        private void lblPage_Click(object sender, EventArgs e)
        {

        }
    }
}