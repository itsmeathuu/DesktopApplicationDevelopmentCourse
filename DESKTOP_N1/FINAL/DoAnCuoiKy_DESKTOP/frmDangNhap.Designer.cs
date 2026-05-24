namespace DoAnCuoiKy_DESKTOP
{
    partial class frmDangNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDangNhap));
            this.labelMatKhau = new System.Windows.Forms.Label();
            this.labelTaiKhoan = new System.Windows.Forms.Label();
            this.TxtTaiKhoan = new System.Windows.Forms.TextBox();
            this.TxtMatKhau = new System.Windows.Forms.TextBox();
            this.BtnDangNhap = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelMatKhau
            // 
            this.labelMatKhau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelMatKhau.AutoSize = true;
            this.labelMatKhau.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.labelMatKhau.ForeColor = System.Drawing.Color.Black;
            this.labelMatKhau.Location = new System.Drawing.Point(42, 81);
            this.labelMatKhau.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMatKhau.Name = "labelMatKhau";
            this.labelMatKhau.Size = new System.Drawing.Size(97, 23);
            this.labelMatKhau.TabIndex = 1;
            this.labelMatKhau.Text = "MẬT KHẨU";
            // 
            // labelTaiKhoan
            // 
            this.labelTaiKhoan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTaiKhoan.AutoSize = true;
            this.labelTaiKhoan.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.labelTaiKhoan.ForeColor = System.Drawing.Color.Black;
            this.labelTaiKhoan.Location = new System.Drawing.Point(42, 18);
            this.labelTaiKhoan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTaiKhoan.Name = "labelTaiKhoan";
            this.labelTaiKhoan.Size = new System.Drawing.Size(99, 23);
            this.labelTaiKhoan.TabIndex = 2;
            this.labelTaiKhoan.Text = "TÀI KHOẢN";
            this.labelTaiKhoan.Click += new System.EventHandler(this.labelTaiKhoan_Click);
            // 
            // TxtTaiKhoan
            // 
            this.TxtTaiKhoan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtTaiKhoan.BackColor = System.Drawing.Color.White;
            this.TxtTaiKhoan.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.TxtTaiKhoan.ForeColor = System.Drawing.Color.Black;
            this.TxtTaiKhoan.Location = new System.Drawing.Point(37, 45);
            this.TxtTaiKhoan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TxtTaiKhoan.Name = "TxtTaiKhoan";
            this.TxtTaiKhoan.Size = new System.Drawing.Size(373, 32);
            this.TxtTaiKhoan.TabIndex = 3;
            // 
            // TxtMatKhau
            // 
            this.TxtMatKhau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.TxtMatKhau.BackColor = System.Drawing.Color.White;
            this.TxtMatKhau.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.TxtMatKhau.ForeColor = System.Drawing.Color.PapayaWhip;
            this.TxtMatKhau.Location = new System.Drawing.Point(37, 108);
            this.TxtMatKhau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TxtMatKhau.Name = "TxtMatKhau";
            this.TxtMatKhau.Size = new System.Drawing.Size(373, 32);
            this.TxtMatKhau.TabIndex = 4;
            this.TxtMatKhau.UseSystemPasswordChar = true;
            this.TxtMatKhau.TextChanged += new System.EventHandler(this.TxtMatKhau_TextChanged);
            // 
            // BtnDangNhap
            // 
            this.BtnDangNhap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnDangNhap.BackColor = System.Drawing.Color.LightSeaGreen;
            this.BtnDangNhap.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.BtnDangNhap.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BtnDangNhap.Location = new System.Drawing.Point(443, 35);
            this.BtnDangNhap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BtnDangNhap.Name = "BtnDangNhap";
            this.BtnDangNhap.Size = new System.Drawing.Size(128, 114);
            this.BtnDangNhap.TabIndex = 5;
            this.BtnDangNhap.Text = "Đăng nhập";
            this.BtnDangNhap.UseVisualStyleBackColor = false;
            this.BtnDangNhap.Click += new System.EventHandler(this.BtnDangNhap_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThoat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnThoat.Location = new System.Drawing.Point(161, 308);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(599, 48);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.labelTaiKhoan);
            this.panel1.Controls.Add(this.labelMatKhau);
            this.panel1.Controls.Add(this.TxtMatKhau);
            this.panel1.Controls.Add(this.TxtTaiKhoan);
            this.panel1.Controls.Add(this.BtnDangNhap);
            this.panel1.Location = new System.Drawing.Point(161, 131);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(599, 170);
            this.panel1.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(322, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(303, 41);
            this.label1.TabIndex = 15;
            this.label1.Text = "Vui Lòng Đăng Nhập";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // frmDangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(33)))), ((int)(((byte)(70)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(877, 431);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmDangNhap";
            this.Text = "frmDangNhap";
            this.Load += new System.EventHandler(this.frmDangNhap_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelMatKhau;
        private System.Windows.Forms.Label labelTaiKhoan;
        private System.Windows.Forms.TextBox TxtTaiKhoan;
        private System.Windows.Forms.TextBox TxtMatKhau;
        private System.Windows.Forms.Button BtnDangNhap;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
    }
}
