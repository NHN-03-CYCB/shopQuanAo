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
    public partial class trangchu : Form
    {
        private SizeF originalFormSize; // Kích thước ban đầu của form
        private Dictionary<Control, RectangleF> originalControlBounds = new Dictionary<Control, RectangleF>(); // Lưu vị trí và kích thước ban đầu
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>(); // Lưu font size ban đầu

        public trangchu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // Lưu kích thước ban đầu của form và các điều khiển
            this.Load += (s, e) =>
            {
                if (this.ClientSize.Width > 0 && this.ClientSize.Height > 0)
                {
                    originalFormSize = new SizeF(this.ClientSize.Width, this.ClientSize.Height);
                }
                else
                {
                    originalFormSize = new SizeF(1281, 777); // Kích thước mặc định từ Designer
                }
                SaveOriginalControlBounds(this.Controls);
                LoadProductChildForms(); // Tải danh sách sản phẩm khi form khởi tạo
                AdjustControls(); // Gọi thủ công để điều chỉnh ngay khi tải
            };

            // Đăng ký sự kiện Resize
            this.Resize += new EventHandler(trangchu_Resize);
        }

        private void SaveOriginalControlBounds(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                originalControlBounds[control] = new RectangleF(
                    control.Left,
                    control.Top,
                    control.Width,
                    control.Height);

                originalFontSizes[control] = control.Font.Size;

                if (control.Controls.Count > 0)
                {
                    SaveOriginalControlBounds(control.Controls);
                }
            }
        }

        private void trangchu_Resize(object sender, EventArgs e)
        {
            AdjustControls();
        }

        private void AdjustControls()
        {
            if (originalFormSize.Width == 0 || originalFormSize.Height == 0) return;

            float scaleX = this.ClientSize.Width / originalFormSize.Width;
            float scaleY = this.ClientSize.Height / originalFormSize.Height;
            float scaleFactor = Math.Min(scaleX, scaleY); // Giữ tỷ lệ đồng đều

            const int minMargin = 20; // Khoảng cách lề tối thiểu
            const int spacing = 10; // Khoảng cách giữa các thành phần

            foreach (var entry in originalControlBounds)
            {
                Control control = entry.Key;
                RectangleF originalBounds = entry.Value;

                // Điều chỉnh vị trí
                int newLeft = (int)(originalBounds.Left * scaleX);
                int newTop = (int)(originalBounds.Top * scaleY);
                newLeft = Math.Max(minMargin, newLeft); // Đảm bảo không sát lề trái
                newTop = Math.Max(minMargin, newTop);   // Đảm bảo không sát lề trên

                // Điều chỉnh kích thước
                int newWidth = (int)(originalBounds.Width * scaleX);
                int newHeight = (int)(originalBounds.Height * scaleY);

                if (control == label1) // "CHÀO MỪNG BẠN ĐẾN VỚI FIVEP SHOP"
                {
                    newLeft = (this.ClientSize.Width - newWidth) / 2; // Căn giữa tiêu đề
                }
                else if (control == splitContainer1)
                {
                    newWidth = this.ClientSize.Width - 2 * minMargin;
                    newHeight = this.ClientSize.Height - menuStrip1.Height - 2 * minMargin;
                    newLeft = minMargin;
                    newTop = menuStrip1.Height + minMargin;

                    // Điều chỉnh SplitterDistance để giữ tỷ lệ giữa Panel1 và Panel2
                    int newSplitterDistance = (int)(100 * scaleY); // 100 là SplitterDistance ban đầu
                    splitContainer1.SplitterDistance = Math.Max(newSplitterDistance, 50); // Đảm bảo không quá nhỏ
                }
                else if (control == panelContainer1)
                {
                    // PanelContainer1 sẽ tự động điều chỉnh theo SplitContainer1 do DockStyle.Fill
                    continue;
                }
                else if (control == panelContainer2)
                {
                    // PanelContainer2 sẽ tự động điều chỉnh theo SplitContainer1 do DockStyle.Fill
                    continue;
                }

                // Áp dụng vị trí và kích thước
                control.Left = newLeft;
                control.Top = newTop;
                control.Width = newWidth;
                control.Height = newHeight;

                // Điều chỉnh font size
                if (originalFontSizes.ContainsKey(control))
                {
                    float originalFontSize = originalFontSizes[control];
                    float newFontSize = originalFontSize * scaleFactor;
                    newFontSize = Math.Max(newFontSize, 8f); // Font không quá nhỏ
                    newFontSize = Math.Min(newFontSize, 14f); // Font không quá lớn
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

            // Tải lại danh sách sản phẩm để căn chỉnh lại
            LoadProductChildForms();
        }

        private void trangchu_Load(object sender, EventArgs e)
        {
            // Đặt form ở trạng thái toàn màn hình khi tải
            this.WindowState = FormWindowState.Maximized;
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn đăng xuất khỏi hệ thống?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                login f = new login();
                f.Show();
                this.Hide();
            }
        }

        private void trangchu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void OpenFormInPanel(Form form, Panel panel)
        {
            panel.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panel.Controls.Add(form);
            form.Show();
        }

        public void LoadProductChildForms()
        {
            panelContainer2.Controls.Clear();
            using (var db = new clothing_shopEntities())
            {
                var products = db.Products.ToList();

                int panelWidth = panelContainer2.ClientSize.Width; // Sử dụng ClientSize để lấy chiều rộng thực tế
                int panelHeight = panelContainer2.ClientSize.Height;

                // Tính toán kích thước khung sản phẩm dựa trên tỷ lệ
                float scaleX = panelWidth / originalFormSize.Width;
                float scaleY = panelHeight / originalFormSize.Height;
                float scaleFactor = Math.Min(scaleX, scaleY);

                int frameWidth = (int)(320 * scaleFactor); // Kích thước ban đầu là 300
                int frameHeight = (int)(240 * scaleFactor); // Kích thước ban đầu là 210
                int spacing = (int)(10 * scaleFactor); // Khoảng cách ban đầu là 10

                // Đảm bảo kích thước tối thiểu cho khung sản phẩm
                frameWidth = Math.Max(frameWidth, 200);
                frameHeight = Math.Max(frameHeight, 150);
                spacing = Math.Max(spacing, 25);

                // Tính số cột tối đa dựa trên chiều rộng hiện tại của panelContainer2
                int maxColumns = (panelWidth - 2 * spacing) / (frameWidth + spacing);
                if (maxColumns < 1) maxColumns = 1; // Đảm bảo ít nhất 1 cột

                // Tính toán lại khoảng cách để căn giữa các sản phẩm
                int totalProductWidth = maxColumns * frameWidth + (maxColumns - 1) * spacing;
                int startX = (panelWidth - totalProductWidth) / 2; // Căn giữa theo chiều ngang
                if (startX < spacing) startX = spacing; // Đảm bảo không âm

                int xOffset = startX;
                int yOffset = spacing; // Bắt đầu từ phía trên với một chút khoảng cách
                int columnCount = 0;

                foreach (var product in products)
                {
                    Panel framePanel = new Panel
                    {
                        Size = new System.Drawing.Size(frameWidth, frameHeight),
                        Location = new System.Drawing.Point(xOffset, yOffset),
                        BorderStyle = BorderStyle.FixedSingle
                    };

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

                    columnCount++;
                    if (columnCount >= maxColumns)
                    {
                        columnCount = 0;
                        xOffset = startX; // Reset về vị trí bắt đầu căn giữa
                        yOffset += frameHeight + spacing;
                    }
                    else
                    {
                        xOffset += frameWidth + spacing;
                    }
                }

                // Đảm bảo panelContainer2 có thể cuộn nếu nội dung vượt quá kích thước
                panelContainer2.AutoScrollMinSize = new Size(panelWidth, yOffset + frameHeight + spacing);
            }
        }

        private void ProductChild_Click(object sender, EventArgs e)
        {
            var selectedForm = sender as product_child;
            if (selectedForm != null && selectedForm.Tag != null)
            {
                int productId = (int)selectedForm.Tag;
                MessageBox.Show($"Bạn đã chọn sản phẩm có ID: {productId}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void traCứuĐơnHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var dbContext = new clothing_shopEntities())
            {
                int userId = Program.CurrentUserID;
                if (userId <= 0)
                {
                    MessageBox.Show("Không thể xác định người dùng! Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    login loginForm = new login();
                    loginForm.Show();
                    return;
                }

                var orderCount = dbContext.Orders.Count(o => o.UserID == userId);
                if (orderCount == 0)
                {
                    MessageBox.Show("Bạn chưa có đơn hàng nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            this.Hide();
            my_orders f = new my_orders(this);
            f.FormClosed += (s, args) => this.Show();
            f.Show();
        }

        private void giỏHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            manage_cart f = new manage_cart(this);
            f.FormClosed += (s, args) => this.Show();
            f.Show();
        }
    }
}