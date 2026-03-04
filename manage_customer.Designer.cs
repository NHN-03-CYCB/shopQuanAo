using System;
using System.Windows.Forms;

namespace shopQuanAo
{
    partial class manage_customer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewUsers = new System.Windows.Forms.DataGridView();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblPage = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewUsers
            // 
            this.dataGridViewUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewUsers.ColumnHeadersHeight = 29;
            this.dataGridViewUsers.Location = new System.Drawing.Point(573, 164);
            this.dataGridViewUsers.MultiSelect = false;
            this.dataGridViewUsers.Name = "dataGridViewUsers";
            this.dataGridViewUsers.ReadOnly = true;
            this.dataGridViewUsers.RowHeadersWidth = 51;
            this.dataGridViewUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewUsers.Size = new System.Drawing.Size(691, 400);
            this.dataGridViewUsers.TabIndex = 0;
            // 
            // txtFullName
            // 
            this.txtFullName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtFullName.Location = new System.Drawing.Point(153, 265);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(305, 26);
            this.txtFullName.TabIndex = 1;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtAddress.Location = new System.Drawing.Point(153, 359);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(305, 26);
            this.txtAddress.TabIndex = 2;
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] {
            "Admin",
            "Customer"});
            this.cmbRole.Location = new System.Drawing.Point(153, 453);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(305, 24);
            this.cmbRole.TabIndex = 10;
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnEdit.Location = new System.Drawing.Point(27, 507);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(108, 57);
            this.btnEdit.TabIndex = 4;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDelete.Location = new System.Drawing.Point(207, 507);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(107, 57);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnBack
            // 
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnBack.Location = new System.Drawing.Point(385, 507);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(104, 57);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "Quay lại";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(35, 268);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 8;
            this.label1.Text = "Tên:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(35, 362);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 9;
            this.label2.Text = "Địa chỉ:";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(35, 456);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 10;
            this.label3.Text = "Vai trò:";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtSearch.Location = new System.Drawing.Point(153, 205);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(305, 26);
            this.txtSearch.TabIndex = 11;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSearch.Location = new System.Drawing.Point(464, 205);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(61, 26);
            this.btnSearch.TabIndex = 12;
            this.btnSearch.Text = "Tìm";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(35, 208);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.TabIndex = 13;
            this.label4.Text = "Tìm kiếm:";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label5.Location = new System.Drawing.Point(420, 56);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(407, 39);
            this.label5.TabIndex = 14;
            this.label5.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // btnPrev
            // 
            this.btnPrev.Location = new System.Drawing.Point(573, 572);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(100, 30);
            this.btnPrev.TabIndex = 15;
            this.btnPrev.Text = "Trang trước";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(1164, 572);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(100, 30);
            this.btnNext.TabIndex = 16;
            this.btnNext.Text = "Trang sau";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lblPage
            // 
            this.lblPage.AutoSize = true;
            this.lblPage.Location = new System.Drawing.Point(900, 579);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(64, 16);
            this.lblPage.TabIndex = 17;
            this.lblPage.Text = "Trang 1/1";
            this.lblPage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPage.Click += new System.EventHandler(this.lblPage_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label6.Location = new System.Drawing.Point(35, 314);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 20);
            this.label6.TabIndex = 18;
            this.label6.Text = "SĐT:";
            // 
            // txtSDT
            // 
            this.txtSDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtSDT.Location = new System.Drawing.Point(153, 311);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(305, 26);
            this.txtSDT.TabIndex = 19;
            // 
            // manage_customer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(214)))));
            this.ClientSize = new System.Drawing.Size(1291, 763);
            this.Controls.Add(this.txtSDT);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblPage);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dataGridViewUsers);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label4);
            this.Name = "manage_customer";
            this.Text = "Quản lý khách hàng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.manage_customer_Load);
            this.SizeChanged += new System.EventHandler(this.manage_customer_SizeChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void manage_customer_SizeChanged(object sender, EventArgs e)
        {
            // Kích thước ban đầu của form
            float originalWidth = 1291f;
            float originalHeight = 763f;

            // Tỷ lệ thay đổi so với kích thước ban đầu
            float widthRatio = (float)this.ClientSize.Width / originalWidth;
            float heightRatio = (float)this.ClientSize.Height / originalHeight;

            // Cập nhật kích thước và vị trí của các thành phần
            // dataGridViewUsers
            this.dataGridViewUsers.Size = new System.Drawing.Size((int)(691 * widthRatio), (int)(400 * heightRatio));
            this.dataGridViewUsers.Location = new System.Drawing.Point((int)(573 * widthRatio), (int)(164 * heightRatio));

            // txtFullName
            this.txtFullName.Size = new System.Drawing.Size((int)(305 * widthRatio), (int)(26 * heightRatio));
            this.txtFullName.Location = new System.Drawing.Point((int)(153 * widthRatio), (int)(265 * heightRatio));

            // txtSDT
            this.txtSDT.Size = new System.Drawing.Size((int)(305 * widthRatio), (int)(26 * heightRatio));
            this.txtSDT.Location = new System.Drawing.Point((int)(153 * widthRatio), (int)(311 * heightRatio));

            // txtAddress
            this.txtAddress.Size = new System.Drawing.Size((int)(305 * widthRatio), (int)(26 * heightRatio));
            this.txtAddress.Location = new System.Drawing.Point((int)(153 * widthRatio), (int)(359 * heightRatio));

            // cmbRole
            this.cmbRole.Size = new System.Drawing.Size((int)(305 * widthRatio), (int)(26 * heightRatio));
            this.cmbRole.Location = new System.Drawing.Point((int)(153 * widthRatio), (int)(453 * heightRatio));

                       // btnEdit
            this.btnEdit.Size = new System.Drawing.Size((int)(108 * widthRatio), (int)(57 * heightRatio));
            this.btnEdit.Location = new System.Drawing.Point((int)(27 * widthRatio), (int)(507 * heightRatio));

            // btnDelete
            this.btnDelete.Size = new System.Drawing.Size((int)(107 * widthRatio), (int)(57 * heightRatio));
            this.btnDelete.Location = new System.Drawing.Point((int)(207 * widthRatio), (int)(507 * heightRatio));

            // btnBack
            this.btnBack.Size = new System.Drawing.Size((int)(104 * widthRatio), (int)(57 * heightRatio));
            this.btnBack.Location = new System.Drawing.Point((int)(385 * widthRatio), (int)(507 * heightRatio));

            // label1
            this.label1.Size = new System.Drawing.Size((int)(100 * widthRatio), (int)(23 * heightRatio));
            this.label1.Location = new System.Drawing.Point((int)(35 * widthRatio), (int)(268 * heightRatio));

            // label6
            this.label6.Size = new System.Drawing.Size((int)(100 * widthRatio), (int)(23 * heightRatio));
            this.label6.Location = new System.Drawing.Point((int)(35 * widthRatio), (int)(314 * heightRatio));

            // label2
            this.label2.Size = new System.Drawing.Size((int)(100 * widthRatio), (int)(23 * heightRatio));
            this.label2.Location = new System.Drawing.Point((int)(35 * widthRatio), (int)(362 * heightRatio));

            // label3
            this.label3.Size = new System.Drawing.Size((int)(100 * widthRatio), (int)(23 * heightRatio));
            this.label3.Location = new System.Drawing.Point((int)(35 * widthRatio), (int)(456 * heightRatio));

            // txtSearch
            this.txtSearch.Size = new System.Drawing.Size((int)(305 * widthRatio), (int)(26 * heightRatio));
            this.txtSearch.Location = new System.Drawing.Point((int)(153 * widthRatio), (int)(205 * heightRatio));

            // btnSearch
            this.btnSearch.Size = new System.Drawing.Size((int)(61 * widthRatio), (int)(26 * heightRatio));
            this.btnSearch.Location = new System.Drawing.Point((int)(464 * widthRatio), (int)(205 * heightRatio));

            // label4
            this.label4.Size = new System.Drawing.Size((int)(100 * widthRatio), (int)(23 * heightRatio));
            this.label4.Location = new System.Drawing.Point((int)(35 * widthRatio), (int)(208 * heightRatio));

            // label5
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F * Math.Min(widthRatio, heightRatio), System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label5.Location = new System.Drawing.Point((int)(420 * widthRatio), (int)(56 * heightRatio));

            // btnPrev
            this.btnPrev.Size = new System.Drawing.Size((int)(100 * widthRatio), (int)(30 * heightRatio));
            this.btnPrev.Location = new System.Drawing.Point((int)(573 * widthRatio), (int)(572 * heightRatio));

            // btnNext
            this.btnNext.Size = new System.Drawing.Size((int)(100 * widthRatio), (int)(30 * heightRatio));
            this.btnNext.Location = new System.Drawing.Point((int)(1164 * widthRatio), (int)(572 * heightRatio));

            // lblPage
            this.lblPage.Location = new System.Drawing.Point((int)(850 * widthRatio), (int)(576 * heightRatio));
        }

        private System.Windows.Forms.DataGridView dataGridViewUsers;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label4;
        private Label label5;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblPage;
        private Label label6;
        private TextBox txtSDT;
    }
}