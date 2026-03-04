namespace shopQuanAo
{
    partial class form_manage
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
            this.panelContainer1 = new System.Windows.Forms.Panel();
            this.panelContainer2 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // panelContainer1
            // 
            this.panelContainer1.Dock = System.Windows.Forms.DockStyle.Left; // Dock bên trái
            this.panelContainer1.Location = new System.Drawing.Point(40, 12);
            this.panelContainer1.Name = "panelContainer1";
            this.panelContainer1.Size = new System.Drawing.Size(715, 729);
            this.panelContainer1.TabIndex = 1;
            // 
            // panelContainer2
            // 
            this.panelContainer2.AutoScroll = true;
            this.panelContainer2.Dock = System.Windows.Forms.DockStyle.Fill; // Dock lấp đầy phần còn lại
            this.panelContainer2.Location = new System.Drawing.Point(846, 12);
            this.panelContainer2.Name = "panelContainer2";
            this.panelContainer2.Size = new System.Drawing.Size(428, 729);
            this.panelContainer2.TabIndex = 2;
            // 
            // form_manage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(214)))));
            this.ClientSize = new System.Drawing.Size(1286, 763);
            this.Controls.Add(this.panelContainer2);
            this.Controls.Add(this.panelContainer1);
            this.Name = "form_manage";
            this.Text = "Quản lý cửa hàng";
            this.Load += new System.EventHandler(this.form_manage_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelContainer1;
        private System.Windows.Forms.Panel panelContainer2;
    }
}