using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace shopQuanAo
{
    public partial class products_manage : Form
    {
        private clothing_shopEntities db = new clothing_shopEntities();
        private string selectedImagePath = string.Empty;

        private SizeF originalFormSize; // Kích thước ban đầu của form
        private Dictionary<Control, RectangleF> originalControlBounds = new Dictionary<Control, RectangleF>(); // Lưu vị trí và kích thước ban đầu
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>(); // Lưu font size ban đầu

        public products_manage()
        {
            InitializeComponent();
            txtProductStock.KeyPress += new KeyPressEventHandler(txtProductStock_KeyPress);
            txtProductPrice.KeyPress += new KeyPressEventHandler(txtProductPrice_KeyPress);

            // Thiết lập ProductCategory (ComboBox)
            ProductCategory.Items.AddRange(new string[] { "Quần", "Áo", "Váy", "Đồ Bơi", "Giày", "Dép", "Áo khoác" });
            ProductCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // Lưu kích thước ban đầu của form và các điều khiển
            this.Load += (s, e) =>
            {
                if (this.ClientSize.Width > 0 && this.ClientSize.Height > 0)
                {
                    originalFormSize = new SizeF(this.ClientSize.Width, this.ClientSize.Height);
                }
                else
                {
                    originalFormSize = new SizeF(677, 740); // Kích thước mặc định từ Designer
                }
                SaveOriginalControlBounds(this.Controls);
                AdjustControls(); // Gọi thủ công để điều chỉnh ngay khi tải
            };

            // Đăng ký sự kiện Resize
            this.Resize += new EventHandler(products_manage_Resize);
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

        private void products_manage_Resize(object sender, EventArgs e)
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

                // Đặc biệt điều chỉnh cho từng loại control
                if (control == label1) // "QUẢN LÝ SẢN PHẨM"
                {
                    newLeft = (this.ClientSize.Width - newWidth) / 2; // Căn giữa tiêu đề
                }
                else if (control is TextBox || control is ComboBox)
                {
                    newWidth = (int)(originalBounds.Width * scaleX);
                    newHeight = (int)(originalBounds.Height * scaleY);
                    newWidth = Math.Min(newWidth, this.ClientSize.Width - newLeft - minMargin);
                    newHeight = Math.Max(newHeight, 20);

                    // Dịch các thành phần xuống dưới một chút (thêm khoảng cách so với tiêu đề)
                    if (control == txtProductName)
                    {
                        newTop = (int)((originalBounds.Top + 20) * scaleY); // Dịch xuống 20px so với vị trí ban đầu
                    }
                    else if (control == txtProductDes)
                    {
                        newTop = (int)((originalBounds.Top + 20) * scaleY);
                    }
                    else if (control == txtProductPrice)
                    {
                        newTop = (int)((originalBounds.Top + 20) * scaleY);
                    }
                    else if (control == txtProductStock)
                    {
                        newTop = (int)((originalBounds.Top + 20) * scaleY);
                    }
                    else if (control == ProductCategory)
                    {
                        newTop = (int)((originalBounds.Top + 20) * scaleY);
                    }
                }
                else if (control == productPic) // PictureBox
                {
                    newLeft = this.ClientSize.Width - newWidth - minMargin; // Đặt PictureBox sát lề phải
                    newTop = (int)((originalBounds.Top + 20) * scaleY); // Dịch xuống cùng với các TextBox
                    newWidth = (int)(originalBounds.Width * scaleX);
                    newHeight = (int)(originalBounds.Height * scaleY);

                    // Thu nhỏ chiều cao của productPic để không chồng lấn với txtProductImg
                    newHeight = Math.Min(newHeight, ProductCategory.Top - newTop - spacing); // Đảm bảo không kéo dài xuống quá ProductCategory
                }
                else if (control == txtProductImg) // Nút "Chọn ảnh"
                {
                    newLeft = ProductCategory.Left + ProductCategory.Width + spacing; // Đặt ngay sau ProductCategory
                    newTop = ProductCategory.Top; // Cùng hàng với ProductCategory
                    newWidth = (int)(originalBounds.Width * scaleX);
                    newHeight = (int)(originalBounds.Height * scaleY);
                }
                else if (control == dataGridView1) // DataGridView
                {
                    newLeft = minMargin;
                    newTop = (int)((originalBounds.Top + 20) * scaleY); // Dịch xuống cùng với các thành phần khác
                    newWidth = this.ClientSize.Width - 2 * minMargin;
                    newHeight = this.ClientSize.Height - newTop - 150 - minMargin; // Để lại không gian cho các nút bên dưới
                    newHeight = Math.Max(newHeight, 100);
                }
                else if (control is Button) // Các nút
                {
                    newWidth = (int)(originalBounds.Width * scaleX);
                    newHeight = (int)(originalBounds.Height * scaleY);
                    newHeight = Math.Max(newHeight, 30);

                    // Căn chỉnh các nút theo hàng, đảm bảo khoảng cách đều
                    int buttonSpacing = spacing + 20; // Khoảng cách giữa các nút (30px)
                    int totalButtonWidth = 5 * newWidth + 4 * buttonSpacing; // 5 nút: Thêm, Sửa, Xóa, Đơn hàng, Trang chủ
                    int startX = (this.ClientSize.Width - totalButtonWidth) / 2; // Căn giữa, bỏ -20 để khoảng cách đều

                    if (control == addBtn)
                    {
                        newLeft = startX;
                        newTop = this.ClientSize.Height - 120;
                    }
                    else if (control == updateBtn)
                    {
                        newLeft = startX + newWidth + buttonSpacing;
                        newTop = this.ClientSize.Height - 120;
                    }
                    else if (control == delBtn)
                    {
                        newLeft = startX + 2 * (newWidth + buttonSpacing);
                        newTop = this.ClientSize.Height - 120;
                    }
                    else if (control == orderBtn)
                    {
                        newLeft = startX + 3 * (newWidth + buttonSpacing);
                        newTop = this.ClientSize.Height - 120;
                    }
                    else if (control == homeBtn)
                    {
                        newLeft = startX + 4 * (newWidth + buttonSpacing);
                        newTop = this.ClientSize.Height - 120;
                    }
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

            // Điều chỉnh lại vị trí các label để căn chỉnh thẳng hàng với các TextBox/ComboBox
            label2.Left = minMargin; // "Tên sản phẩm"
            label2.Top = txtProductName.Top; // Cùng đường cơ sở với TextBox
            txtProductName.Left = label2.Left + label2.Width + spacing;

            label3.Left = minMargin; // "Mô tả"
            label3.Top = txtProductDes.Top;
            txtProductDes.Left = label3.Left + label3.Width + spacing;

            label5.Left = minMargin; // "Giá"
            label5.Top = txtProductPrice.Top;
            txtProductPrice.Left = label5.Left + label5.Width + spacing;

            label8.Left = txtProductPrice.Left + txtProductPrice.Width + spacing; // "Tồn kho"
            label8.Top = txtProductStock.Top;
            txtProductStock.Left = label8.Left + label8.Width + spacing;

            label4.Left = minMargin; // "Loại sản phẩm"
            label4.Top = ProductCategory.Top;
            ProductCategory.Left = label4.Left + label4.Width + spacing;
        }

        private void products_manage_Load(object sender, EventArgs e)
        {
            LoadProducts();
            productPic.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void LoadProducts()
        {
            dataGridView1.DataSource = db.Products.ToList();
            dataGridView1.Columns["ProductID"].HeaderText = "Mã sản phẩm";
            dataGridView1.Columns["ProductName"].HeaderText = "Tên sản phẩm";
            dataGridView1.Columns["Price"].HeaderText = "Giá";
            dataGridView1.Columns["Stock"].HeaderText = "Tồn kho";
            dataGridView1.Columns["Description"].HeaderText = "Mô tả";
            dataGridView1.Columns["imgAddress"].HeaderText = "Đường dẫn ảnh";
            dataGridView1.Columns["ProductCatagory"].HeaderText = "Danh mục sản phẩm";
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (ProductCategory.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn danh mục sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = new Product
                {
                    ProductName = txtProductName.Text,
                    Description = txtProductDes.Text,
                    Price = decimal.Parse(txtProductPrice.Text),
                    Stock = int.Parse(txtProductStock.Text),
                    imgAddress = selectedImagePath,
                    ProductCatagory = ProductCategory.SelectedItem.ToString()
                };
                db.Products.Add(product);
                db.SaveChanges();
                LoadProducts();
                ClearInputs();
                ((form_manage)this.ParentForm).LoadProductChildForms();
                MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn sửa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (ProductCategory.SelectedItem == null)
                        {
                            MessageBox.Show("Vui lòng chọn danh mục sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int id = (int)dataGridView1.SelectedRows[0].Cells["ProductID"].Value;
                        var product = db.Products.Find(id);
                        if (product != null)
                        {
                            product.ProductName = txtProductName.Text;
                            product.Description = txtProductDes.Text;
                            product.Price = decimal.Parse(txtProductPrice.Text);
                            product.Stock = int.Parse(txtProductStock.Text);
                            if (!string.IsNullOrEmpty(selectedImagePath))
                            {
                                product.imgAddress = selectedImagePath;
                            }
                            product.ProductCatagory = ProductCategory.SelectedItem.ToString();
                            db.SaveChanges();
                            LoadProducts();
                            ClearInputs();
                            ((form_manage)this.ParentForm).LoadProductChildForms();
                            MessageBox.Show("Sửa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi sửa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void delBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = (int)dataGridView1.SelectedRows[0].Cells["ProductID"].Value;
                        var product = db.Products.Find(id);
                        if (product != null)
                        {
                            db.Products.Remove(product);
                            db.SaveChanges();
                            LoadProducts();
                            ClearInputs();
                            ((form_manage)this.ParentForm).LoadProductChildForms();
                            MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtProductImg_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Chọn ảnh sản phẩm"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = openFileDialog.FileName;
                productPic.Image = Image.FromFile(selectedImagePath);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                txtProductDes.Text = row.Cells["Description"].Value.ToString();
                txtProductPrice.Text = row.Cells["Price"].Value.ToString();
                txtProductStock.Text = row.Cells["Stock"].Value.ToString();
                selectedImagePath = row.Cells["imgAddress"].Value?.ToString();

                string category = row.Cells["ProductCatagory"].Value?.ToString();
                ProductCategory.SelectedItem = category;

                if (!string.IsNullOrEmpty(selectedImagePath))
                {
                    try
                    {
                        productPic.Image = Image.FromFile(selectedImagePath);
                    }
                    catch
                    {
                        productPic.Image = null;
                    }
                }
                else
                {
                    productPic.Image = null;
                }
            }
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn về trang chủ không?",
                "Xác nhận quay lại",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                //isExit = false; // Đặt isExit thành false để không kích hoạt FormClosing
                Form1 f = new Form1();
                f.Show();
                this.Hide();
            }
        }

        private void orderBtn_Click(object sender, EventArgs e)
        {
            // Để trống theo yêu cầu
        }

        private void txtProductStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtProductPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void ClearInputs()
        {
            txtProductName.Clear();
            txtProductDes.Clear();
            txtProductPrice.Clear();
            txtProductStock.Clear();
            selectedImagePath = string.Empty;
            productPic.Image = null;
            ProductCategory.SelectedIndex = -1;
        }

        public void SelectProductById(int productId)
        {
            var product = db.Products.Find(productId);
            if (product != null)
            {
                txtProductName.Text = product.ProductName;
                txtProductDes.Text = product.Description;
                txtProductPrice.Text = product.Price.ToString();
                txtProductStock.Text = product.Stock.ToString();
                selectedImagePath = product.imgAddress;
                ProductCategory.SelectedItem = product.ProductCatagory;

                if (!string.IsNullOrEmpty(selectedImagePath))
                {
                    try
                    {
                        productPic.Image = Image.FromFile(selectedImagePath);
                    }
                    catch
                    {
                        productPic.Image = null;
                    }
                }
                else
                {
                    productPic.Image = null;
                }

                dataGridView1.ClearSelection();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if ((int)row.Cells["ProductID"].Value == productId)
                    {
                        row.Selected = true;
                        dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
        }
    }
}