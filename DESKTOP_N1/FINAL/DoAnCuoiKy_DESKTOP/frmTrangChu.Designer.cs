namespace DoAnCuoiKy_DESKTOP
{
    partial class frmTrangChu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTrangChu));
            this.label1 = new System.Windows.Forms.Label();
            this.BtnKhachHang = new System.Windows.Forms.Button();
            this.BtnDanhMuc = new System.Windows.Forms.Button();
            this.BtnPhieuNhap = new System.Windows.Forms.Button();
            this.BtnPhieuXuat = new System.Windows.Forms.Button();
            this.BtnHoaDon = new System.Windows.Forms.Button();
            this.BtnNhanVien = new System.Windows.Forms.Button();
            this.BtnTaiKhoan = new System.Windows.Forms.Button();
            this.BtnDangXuat = new System.Windows.Forms.Button();
            this.panelTrangChu = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelButton = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.panelTrangChu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(922, 50);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(218, 46);
            this.label1.TabIndex = 8;
            this.label1.Text = "TRANG CHỦ";
            // 
            // BtnKhachHang
            // 
            this.BtnKhachHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(23)))), ((int)(((byte)(24)))));
            this.BtnKhachHang.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.BtnKhachHang.ForeColor = System.Drawing.Color.White;
            this.BtnKhachHang.Location = new System.Drawing.Point(43, 62);
            this.BtnKhachHang.Margin = new System.Windows.Forms.Padding(4);
            this.BtnKhachHang.Name = "BtnKhachHang";
            this.BtnKhachHang.Size = new System.Drawing.Size(244, 60);
            this.BtnKhachHang.TabIndex = 10;
            this.BtnKhachHang.Text = "KHÁCH HÀNG";
            this.BtnKhachHang.UseVisualStyleBackColor = false;
            this.BtnKhachHang.Click += new System.EventHandler(this.BtnKhachHang_Click);
            // 
            // BtnDanhMuc
            // 
            this.BtnDanhMuc.BackColor = System.Drawing.Color.LightSeaGreen;
            this.BtnDanhMuc.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.BtnDanhMuc.ForeColor = System.Drawing.Color.White;
            this.BtnDanhMuc.Location = new System.Drawing.Point(43, 370);
            this.BtnDanhMuc.Margin = new System.Windows.Forms.Padding(4);
            this.BtnDanhMuc.Name = "BtnDanhMuc";
            this.BtnDanhMuc.Size = new System.Drawing.Size(244, 60);
            this.BtnDanhMuc.TabIndex = 11;
            this.BtnDanhMuc.Text = "DANH MỤC SẢN PHẨM";
            this.BtnDanhMuc.UseVisualStyleBackColor = false;
            this.BtnDanhMuc.Click += new System.EventHandler(this.BtnDanhMuc_Click);
            // 
            // BtnPhieuNhap
            // 
            this.BtnPhieuNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(23)))), ((int)(((byte)(24)))));
            this.BtnPhieuNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.BtnPhieuNhap.ForeColor = System.Drawing.Color.White;
            this.BtnPhieuNhap.Location = new System.Drawing.Point(43, 222);
            this.BtnPhieuNhap.Margin = new System.Windows.Forms.Padding(4);
            this.BtnPhieuNhap.Name = "BtnPhieuNhap";
            this.BtnPhieuNhap.Size = new System.Drawing.Size(244, 60);
            this.BtnPhieuNhap.TabIndex = 12;
            this.BtnPhieuNhap.Text = "PHIẾU NHẬP";
            this.BtnPhieuNhap.UseVisualStyleBackColor = false;
            this.BtnPhieuNhap.Click += new System.EventHandler(this.BtnPhieuNhap_Click);
            // 
            // BtnPhieuXuat
            // 
            this.BtnPhieuXuat.BackColor = System.Drawing.Color.LightSeaGreen;
            this.BtnPhieuXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.BtnPhieuXuat.ForeColor = System.Drawing.Color.White;
            this.BtnPhieuXuat.Location = new System.Drawing.Point(43, 297);
            this.BtnPhieuXuat.Margin = new System.Windows.Forms.Padding(4);
            this.BtnPhieuXuat.Name = "BtnPhieuXuat";
            this.BtnPhieuXuat.Size = new System.Drawing.Size(244, 60);
            this.BtnPhieuXuat.TabIndex = 13;
            this.BtnPhieuXuat.Text = "PHIẾU XUẤT";
            this.BtnPhieuXuat.UseVisualStyleBackColor = false;
            this.BtnPhieuXuat.Click += new System.EventHandler(this.BtnPhieuXuat_Click);
            // 
            // BtnHoaDon
            // 
            this.BtnHoaDon.BackColor = System.Drawing.Color.LightSeaGreen;
            this.BtnHoaDon.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.BtnHoaDon.ForeColor = System.Drawing.Color.White;
            this.BtnHoaDon.Location = new System.Drawing.Point(43, 519);
            this.BtnHoaDon.Margin = new System.Windows.Forms.Padding(4);
            this.BtnHoaDon.Name = "BtnHoaDon";
            this.BtnHoaDon.Size = new System.Drawing.Size(244, 60);
            this.BtnHoaDon.TabIndex = 16;
            this.BtnHoaDon.Text = "HÓA ĐƠN";
            this.BtnHoaDon.UseVisualStyleBackColor = false;
            this.BtnHoaDon.Click += new System.EventHandler(this.BtnHoaDon_Click);
            // 
            // BtnNhanVien
            // 
            this.BtnNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(23)))), ((int)(((byte)(24)))));
            this.BtnNhanVien.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.BtnNhanVien.ForeColor = System.Drawing.Color.White;
            this.BtnNhanVien.Location = new System.Drawing.Point(43, 144);
            this.BtnNhanVien.Margin = new System.Windows.Forms.Padding(4);
            this.BtnNhanVien.Name = "BtnNhanVien";
            this.BtnNhanVien.Size = new System.Drawing.Size(244, 60);
            this.BtnNhanVien.TabIndex = 14;
            this.BtnNhanVien.Text = "NHÂN VIÊN";
            this.BtnNhanVien.UseVisualStyleBackColor = false;
            this.BtnNhanVien.Click += new System.EventHandler(this.BtnNhanVien_Click);
            // 
            // BtnTaiKhoan
            // 
            this.BtnTaiKhoan.BackColor = System.Drawing.Color.LightSeaGreen;
            this.BtnTaiKhoan.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.BtnTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.BtnTaiKhoan.Location = new System.Drawing.Point(43, 592);
            this.BtnTaiKhoan.Margin = new System.Windows.Forms.Padding(4);
            this.BtnTaiKhoan.Name = "BtnTaiKhoan";
            this.BtnTaiKhoan.Size = new System.Drawing.Size(244, 60);
            this.BtnTaiKhoan.TabIndex = 17;
            this.BtnTaiKhoan.Text = "THÔNG TIN TÀI KHOẢN";
            this.BtnTaiKhoan.UseVisualStyleBackColor = false;
            this.BtnTaiKhoan.Click += new System.EventHandler(this.BtnTaiKhoan_Click);
            // 
            // BtnDangXuat
            // 
            this.BtnDangXuat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnDangXuat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.BtnDangXuat.Location = new System.Drawing.Point(92, 677);
            this.BtnDangXuat.Margin = new System.Windows.Forms.Padding(4);
            this.BtnDangXuat.Name = "BtnDangXuat";
            this.BtnDangXuat.Size = new System.Drawing.Size(136, 50);
            this.BtnDangXuat.TabIndex = 6;
            this.BtnDangXuat.Text = "Đăng xuất";
            this.BtnDangXuat.UseVisualStyleBackColor = true;
            this.BtnDangXuat.Click += new System.EventHandler(this.BtnDangXuat_Click);
            // 
            // panelTrangChu
            // 
            this.panelTrangChu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelTrangChu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panelTrangChu.Controls.Add(this.label1);
            this.panelTrangChu.Controls.Add(this.pictureBox1);
            this.panelTrangChu.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTrangChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panelTrangChu.Location = new System.Drawing.Point(0, 0);
            this.panelTrangChu.Margin = new System.Windows.Forms.Padding(4);
            this.panelTrangChu.Name = "panelTrangChu";
            this.panelTrangChu.Size = new System.Drawing.Size(1540, 119);
            this.panelTrangChu.TabIndex = 19;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(83, 4);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(145, 114);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 37;
            this.pictureBox1.TabStop = false;
            // 
            // panelMain
            // 
            this.panelMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMain.AutoSize = true;
            this.panelMain.BackColor = System.Drawing.SystemColors.ControlText;
            this.panelMain.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelMain.BackgroundImage")));
            this.panelMain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelMain.Location = new System.Drawing.Point(315, 119);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1225, 727);
            this.panelMain.TabIndex = 20;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint);
            // 
            // panelButton
            // 
            this.panelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panelButton.Controls.Add(this.BtnKhachHang);
            this.panelButton.Controls.Add(this.button1);
            this.panelButton.Controls.Add(this.BtnTaiKhoan);
            this.panelButton.Controls.Add(this.BtnDanhMuc);
            this.panelButton.Controls.Add(this.BtnHoaDon);
            this.panelButton.Controls.Add(this.BtnPhieuNhap);
            this.panelButton.Controls.Add(this.BtnDangXuat);
            this.panelButton.Controls.Add(this.BtnPhieuXuat);
            this.panelButton.Controls.Add(this.BtnNhanVien);
            this.panelButton.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelButton.Location = new System.Drawing.Point(0, 119);
            this.panelButton.Margin = new System.Windows.Forms.Padding(4);
            this.panelButton.Name = "panelButton";
            this.panelButton.Size = new System.Drawing.Size(325, 727);
            this.panelButton.TabIndex = 18;
            this.panelButton.Paint += new System.Windows.Forms.PaintEventHandler(this.panelButton_Paint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightSeaGreen;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(43, 438);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(244, 60);
            this.button1.TabIndex = 18;
            this.button1.Text = "ĐỔI TRẢ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // frmTrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1540, 846);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelButton);
            this.Controls.Add(this.panelTrangChu);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmTrangChu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trang Chủ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmTrangChu_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmTrangChu_FormClosed);
            this.panelTrangChu.ResumeLayout(false);
            this.panelTrangChu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelButton.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnDangXuat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnKhachHang;
        private System.Windows.Forms.Button BtnDanhMuc;
        private System.Windows.Forms.Button BtnPhieuNhap;
        private System.Windows.Forms.Button BtnPhieuXuat;
        private System.Windows.Forms.Button BtnHoaDon;
        private System.Windows.Forms.Button BtnNhanVien;
        private System.Windows.Forms.Panel panelTrangChu;
        private System.Windows.Forms.Button BtnTaiKhoan;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelButton;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
    }
}

