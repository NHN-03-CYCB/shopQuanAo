using System;
using System.Linq;
using System.Windows.Forms;

namespace shopQuanAo
{
    public partial class form_manage : Form
    {
        private products_manage productManageForm;

        public form_manage()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // Đăng ký sự kiện Resize để điều chỉnh panel
            this.Resize += new EventHandler(form_manage_Resize);
            panelContainer2.Resize += new EventHandler(panelContainer2_Resize);
        }

        private void form_manage_Load(object sender, EventArgs e)
        {
            // Phóng to form_manage khi tải
            this.WindowState = FormWindowState.Maximized;

            // Nhúng products_manage vào panelContainer1 (bên trái)
            productManageForm = new products_manage();
            OpenFormInPanel(productManageForm, panelContainer1);

            // Tải danh sách product_child vào panelContainer2 (bên phải)
            LoadProductChildForms();
        }

        // Phương thức nhúng form vào panel
        private void OpenFormInPanel(Form form, Panel panel)
        {
            panel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panel.Controls.Add(form);
            form.Show();
        }

        // Tải danh sách product_child vào panelContainer2 với bố cục lưới
        public void LoadProductChildForms()
        {
            panelContainer2.Controls.Clear();
            using (var db = new clothing_shopEntities())
            {
                var products = db.Products.ToList();
                int panelWidth = panelContainer2.ClientSize.Width;
                int panelHeight = panelContainer2.ClientSize.Height;

                // Tính toán kích thước và số cột dựa trên chiều rộng của panelContainer2
                int baseWidth = 300; // Kích thước ban đầu của framePanel
                int baseHeight = 210;
                int columns = Math.Max(1, panelWidth / (baseWidth + 10)); // Số cột, đảm bảo ít nhất 1 cột
                int frameWidth = (panelWidth - (columns + 1) * 10) / columns; // Điều chỉnh chiều rộng framePanel
                int frameHeight = (int)(baseHeight * ((float)frameWidth / baseWidth)); // Điều chỉnh chiều cao theo tỷ lệ

                int xOffset = 10;
                int yOffset = 10;
                int currentColumn = 0;

                foreach (var product in products)
                {
                    Panel framePanel = new Panel
                    {
                        Size = new System.Drawing.Size(frameWidth, frameHeight),
                        Location = new System.Drawing.Point(xOffset, yOffset),
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    // Truyền thêm tham số category vào constructor của product_child
                    var productChild = new product_child(product.ProductID, product.ProductName, product.Price, product.Description, product.imgAddress, product.ProductCatagory)
                    {
                        TopLevel = false,
                        FormBorderStyle = FormBorderStyle.None,
                        Dock = DockStyle.Fill // Đảm bảo product_child lấp đầy framePanel
                    };

                    productChild.Tag = product.ProductID;
                    productChild.Click += ProductChild_Click;

                    framePanel.Controls.Add(productChild);
                    productChild.Show();

                    panelContainer2.Controls.Add(framePanel);

                    currentColumn++;
                    if (currentColumn >= columns)
                    {
                        currentColumn = 0;
                        xOffset = 10;
                        yOffset += frameHeight + 10;
                    }
                    else
                    {
                        xOffset += frameWidth + 10;
                    }
                }
            }
        }

        // Xử lý khi panelContainer2 thay đổi kích thước
        private void panelContainer2_Resize(object sender, EventArgs e)
        {
            LoadProductChildForms(); // Tái sắp xếp các product_child
        }

        // Xử lý khi form_manage thay đổi kích thước
        private void form_manage_Resize(object sender, EventArgs e)
        {
            // Điều chỉnh chiều rộng của panelContainer1 chiếm 70% chiều rộng của form
            int newWidth = (int)(this.ClientSize.Width * 0.7);
            panelContainer1.Width = newWidth;
            panelContainer1.Height = this.ClientSize.Height - 24; // Trừ đi khoảng cách lề

            // panelContainer2 sẽ tự động lấp đầy phần còn lại nhờ Dock = Fill
        }

        // Xử lý khi chọn một product_child
        private void ProductChild_Click(object sender, EventArgs e)
        {
            var selectedForm = sender as product_child;
            if (selectedForm != null && selectedForm.Tag != null)
            {
                int productId = (int)selectedForm.Tag;
                productManageForm.SelectProductById(productId);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn về trang quản lý không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    this.Hide();
                    Form1 form1 = new Form1();
                    form1.Show();
                }
            }
            base.OnFormClosing(e);
        }
    }
}