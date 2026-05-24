namespace DoAnCuoiKy_DESKTOP
{
    partial class frmDanhMucSanPham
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDanhMucSanPham));
            this.DGVSanPham = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.nudGiaBan = new System.Windows.Forms.NumericUpDown();
            this.cboSize = new System.Windows.Forms.ComboBox();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.cboMaLoai = new System.Windows.Forms.ComboBox();
            this.labelGiaBan = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMauSac = new System.Windows.Forms.TextBox();
            this.labelMauSac = new System.Windows.Forms.Label();
            this.labelSize = new System.Windows.Forms.Label();
            this.txtDVTinh = new System.Windows.Forms.TextBox();
            this.labelDVTinh = new System.Windows.Forms.Label();
            this.labelMaLoai = new System.Windows.Forms.Label();
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.labelTenSP = new System.Windows.Forms.Label();
            this.txtMaSP = new System.Windows.Forms.TextBox();
            this.labelMaSP = new System.Windows.Forms.Label();
            this.txtMaSP0 = new System.Windows.Forms.TextBox();
            this.labelMaSP0 = new System.Windows.Forms.Label();
            this.btn_TimKiem = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.btn_xoa = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnMaLoai = new System.Windows.Forms.Button();
            this.loi1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnLoad = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.DGVSanPham)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loi1)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.flowLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGVSanPham
            // 
            this.DGVSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVSanPham.BackgroundColor = System.Drawing.Color.LightSeaGreen;
            this.DGVSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVSanPham.GridColor = System.Drawing.SystemColors.ActiveBorder;
            this.DGVSanPham.Location = new System.Drawing.Point(52, 348);
            this.DGVSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.DGVSanPham.Name = "DGVSanPham";
            this.DGVSanPham.RowHeadersWidth = 51;
            this.DGVSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVSanPham.Size = new System.Drawing.Size(880, 244);
            this.DGVSanPham.TabIndex = 0;
            this.DGVSanPham.Click += new System.EventHandler(this.DGVSanPham_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.LightSeaGreen;
            this.groupBox1.Controls.Add(this.nudGiaBan);
            this.groupBox1.Controls.Add(this.cboSize);
            this.groupBox1.Controls.Add(this.nudSoLuong);
            this.groupBox1.Controls.Add(this.cboMaLoai);
            this.groupBox1.Controls.Add(this.labelGiaBan);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtMauSac);
            this.groupBox1.Controls.Add(this.labelMauSac);
            this.groupBox1.Controls.Add(this.labelSize);
            this.groupBox1.Controls.Add(this.txtDVTinh);
            this.groupBox1.Controls.Add(this.labelDVTinh);
            this.groupBox1.Controls.Add(this.labelMaLoai);
            this.groupBox1.Controls.Add(this.txtTenSP);
            this.groupBox1.Controls.Add(this.labelTenSP);
            this.groupBox1.Controls.Add(this.txtMaSP);
            this.groupBox1.Controls.Add(this.labelMaSP);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.groupBox1.Location = new System.Drawing.Point(52, 101);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(880, 184);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DANH MỤC SẢN PHẨM";
            // 
            // nudGiaBan
            // 
            this.nudGiaBan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudGiaBan.Location = new System.Drawing.Point(622, 146);
            this.nudGiaBan.Margin = new System.Windows.Forms.Padding(2);
            this.nudGiaBan.Maximum = new decimal(new int[] {
            1410065408,
            2,
            0,
            0});
            this.nudGiaBan.Name = "nudGiaBan";
            this.nudGiaBan.Size = new System.Drawing.Size(192, 27);
            this.nudGiaBan.TabIndex = 24;
            // 
            // cboSize
            // 
            this.cboSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboSize.FormattingEnabled = true;
            this.cboSize.Location = new System.Drawing.Point(622, 65);
            this.cboSize.Margin = new System.Windows.Forms.Padding(2);
            this.cboSize.Name = "cboSize";
            this.cboSize.Size = new System.Drawing.Size(193, 27);
            this.cboSize.TabIndex = 23;
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.Location = new System.Drawing.Point(127, 104);
            this.nudSoLuong.Margin = new System.Windows.Forms.Padding(2);
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(192, 27);
            this.nudSoLuong.TabIndex = 22;
            // 
            // cboMaLoai
            // 
            this.cboMaLoai.FormattingEnabled = true;
            this.cboMaLoai.Location = new System.Drawing.Point(127, 142);
            this.cboMaLoai.Margin = new System.Windows.Forms.Padding(2);
            this.cboMaLoai.Name = "cboMaLoai";
            this.cboMaLoai.Size = new System.Drawing.Size(193, 27);
            this.cboMaLoai.TabIndex = 21;
            // 
            // labelGiaBan
            // 
            this.labelGiaBan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelGiaBan.AutoSize = true;
            this.labelGiaBan.Location = new System.Drawing.Point(535, 148);
            this.labelGiaBan.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelGiaBan.Name = "labelGiaBan";
            this.labelGiaBan.Size = new System.Drawing.Size(61, 20);
            this.labelGiaBan.TabIndex = 12;
            this.labelGiaBan.Text = "Giá bán";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 106);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 20);
            this.label1.TabIndex = 14;
            this.label1.Text = "Số Lượng";
            // 
            // txtMauSac
            // 
            this.txtMauSac.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMauSac.Location = new System.Drawing.Point(622, 108);
            this.txtMauSac.Margin = new System.Windows.Forms.Padding(2);
            this.txtMauSac.Name = "txtMauSac";
            this.txtMauSac.Size = new System.Drawing.Size(193, 27);
            this.txtMauSac.TabIndex = 11;
            this.txtMauSac.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelMauSac
            // 
            this.labelMauSac.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelMauSac.AutoSize = true;
            this.labelMauSac.Location = new System.Drawing.Point(529, 111);
            this.labelMauSac.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMauSac.Name = "labelMauSac";
            this.labelMauSac.Size = new System.Drawing.Size(67, 20);
            this.labelMauSac.TabIndex = 10;
            this.labelMauSac.Text = "Màu Sắc";
            // 
            // labelSize
            // 
            this.labelSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSize.AutoSize = true;
            this.labelSize.Location = new System.Drawing.Point(560, 70);
            this.labelSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(36, 20);
            this.labelSize.TabIndex = 8;
            this.labelSize.Text = "Size";
            // 
            // txtDVTinh
            // 
            this.txtDVTinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDVTinh.Location = new System.Drawing.Point(622, 22);
            this.txtDVTinh.Margin = new System.Windows.Forms.Padding(2);
            this.txtDVTinh.Name = "txtDVTinh";
            this.txtDVTinh.Size = new System.Drawing.Size(193, 27);
            this.txtDVTinh.TabIndex = 7;
            this.txtDVTinh.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelDVTinh
            // 
            this.labelDVTinh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDVTinh.AutoSize = true;
            this.labelDVTinh.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDVTinh.Location = new System.Drawing.Point(506, 24);
            this.labelDVTinh.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDVTinh.Name = "labelDVTinh";
            this.labelDVTinh.Size = new System.Drawing.Size(90, 20);
            this.labelDVTinh.TabIndex = 6;
            this.labelDVTinh.Text = "Đơn Vị Tính";
            // 
            // labelMaLoai
            // 
            this.labelMaLoai.AutoSize = true;
            this.labelMaLoai.Location = new System.Drawing.Point(58, 144);
            this.labelMaLoai.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMaLoai.Name = "labelMaLoai";
            this.labelMaLoai.Size = new System.Drawing.Size(63, 20);
            this.labelMaLoai.TabIndex = 4;
            this.labelMaLoai.Text = "Mã Loại";
            // 
            // txtTenSP
            // 
            this.txtTenSP.Location = new System.Drawing.Point(126, 66);
            this.txtTenSP.Margin = new System.Windows.Forms.Padding(2);
            this.txtTenSP.Name = "txtTenSP";
            this.txtTenSP.Size = new System.Drawing.Size(193, 27);
            this.txtTenSP.TabIndex = 3;
            this.txtTenSP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // labelTenSP
            // 
            this.labelTenSP.AutoSize = true;
            this.labelTenSP.Location = new System.Drawing.Point(67, 70);
            this.labelTenSP.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTenSP.Name = "labelTenSP";
            this.labelTenSP.Size = new System.Drawing.Size(54, 20);
            this.labelTenSP.TabIndex = 2;
            this.labelTenSP.Text = "Tên SP";
            // 
            // txtMaSP
            // 
            this.txtMaSP.Location = new System.Drawing.Point(125, 24);
            this.txtMaSP.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaSP.Name = "txtMaSP";
            this.txtMaSP.Size = new System.Drawing.Size(193, 27);
            this.txtMaSP.TabIndex = 1;
            this.txtMaSP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaSP.TextChanged += new System.EventHandler(this.txtMaSP_TextChanged);
            // 
            // labelMaSP
            // 
            this.labelMaSP.AutoSize = true;
            this.labelMaSP.Location = new System.Drawing.Point(69, 27);
            this.labelMaSP.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMaSP.Name = "labelMaSP";
            this.labelMaSP.Size = new System.Drawing.Size(52, 20);
            this.labelMaSP.TabIndex = 0;
            this.labelMaSP.Text = "Mã SP";
            // 
            // txtMaSP0
            // 
            this.txtMaSP0.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.txtMaSP0.Location = new System.Drawing.Point(125, 303);
            this.txtMaSP0.Margin = new System.Windows.Forms.Padding(2);
            this.txtMaSP0.Name = "txtMaSP0";
            this.txtMaSP0.Size = new System.Drawing.Size(226, 27);
            this.txtMaSP0.TabIndex = 13;
            this.txtMaSP0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaSP0.TextChanged += new System.EventHandler(this.txtMaSP0_TextChanged);
            // 
            // labelMaSP0
            // 
            this.labelMaSP0.AutoSize = true;
            this.labelMaSP0.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.labelMaSP0.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.labelMaSP0.Location = new System.Drawing.Point(61, 310);
            this.labelMaSP0.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelMaSP0.Name = "labelMaSP0";
            this.labelMaSP0.Size = new System.Drawing.Size(52, 20);
            this.labelMaSP0.TabIndex = 12;
            this.labelMaSP0.Text = "Mã SP";
            // 
            // btn_TimKiem
            // 
            this.btn_TimKiem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_TimKiem.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_TimKiem.Location = new System.Drawing.Point(365, 300);
            this.btn_TimKiem.Margin = new System.Windows.Forms.Padding(2);
            this.btn_TimKiem.Name = "btn_TimKiem";
            this.btn_TimKiem.Size = new System.Drawing.Size(128, 30);
            this.btn_TimKiem.TabIndex = 16;
            this.btn_TimKiem.Text = "Tìm kiếm";
            this.btn_TimKiem.UseVisualStyleBackColor = true;
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            // 
            // btn_Sua
            // 
            this.btn_Sua.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_Sua.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Sua.Location = new System.Drawing.Point(2, 110);
            this.btn_Sua.Margin = new System.Windows.Forms.Padding(2);
            this.btn_Sua.Name = "btn_Sua";
            this.btn_Sua.Size = new System.Drawing.Size(140, 50);
            this.btn_Sua.TabIndex = 17;
            this.btn_Sua.Text = "Sửa";
            this.btn_Sua.UseVisualStyleBackColor = true;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            // 
            // btn_xoa
            // 
            this.btn_xoa.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_xoa.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_xoa.Location = new System.Drawing.Point(2, 56);
            this.btn_xoa.Margin = new System.Windows.Forms.Padding(2);
            this.btn_xoa.Name = "btn_xoa";
            this.btn_xoa.Size = new System.Drawing.Size(140, 50);
            this.btn_xoa.TabIndex = 18;
            this.btn_xoa.Text = "Xóa";
            this.btn_xoa.UseVisualStyleBackColor = true;
            this.btn_xoa.Click += new System.EventHandler(this.btn_xoa_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Location = new System.Drawing.Point(2, 2);
            this.btnThem.Margin = new System.Windows.Forms.Padding(2);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(140, 50);
            this.btnThem.TabIndex = 19;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnMaLoai
            // 
            this.btnMaLoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaLoai.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMaLoai.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMaLoai.Location = new System.Drawing.Point(2, 2);
            this.btnMaLoai.Margin = new System.Windows.Forms.Padding(2);
            this.btnMaLoai.Name = "btnMaLoai";
            this.btnMaLoai.Size = new System.Drawing.Size(140, 50);
            this.btnMaLoai.TabIndex = 20;
            this.btnMaLoai.Text = "Loại Sản Phẩm";
            this.btnMaLoai.UseVisualStyleBackColor = true;
            this.btnMaLoai.Click += new System.EventHandler(this.btnMaLoai_Click);
            // 
            // loi1
            // 
            this.loi1.ContainerControl = this;
            // 
            // btnLoad
            // 
            this.btnLoad.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.Location = new System.Drawing.Point(2, 164);
            this.btnLoad.Margin = new System.Windows.Forms.Padding(2);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(140, 50);
            this.btnLoad.TabIndex = 21;
            this.btnLoad.Text = "Làm mới";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.Controls.Add(this.btnThem);
            this.flowLayoutPanel1.Controls.Add(this.btn_xoa);
            this.flowLayoutPanel1.Controls.Add(this.btn_Sua);
            this.flowLayoutPanel1.Controls.Add(this.btnLoad);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(949, 348);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(190, 244);
            this.flowLayoutPanel1.TabIndex = 23;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(50, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(60, 60);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 38;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.label2.ForeColor = System.Drawing.Color.Firebrick;
            this.label2.Location = new System.Drawing.Point(116, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(429, 37);
            this.label2.TabIndex = 37;
            this.label2.Text = "QUẢN LÝ DANH MỤC SẢN PHẨM";
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel2.Controls.Add(this.btnMaLoai);
            this.flowLayoutPanel2.Location = new System.Drawing.Point(949, 112);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(193, 100);
            this.flowLayoutPanel2.TabIndex = 39;
            // 
            // frmDanhMucSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Pink;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1142, 621);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.btn_TimKiem);
            this.Controls.Add(this.txtMaSP0);
            this.Controls.Add(this.labelMaSP0);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.DGVSanPham);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "frmDanhMucSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DANH MỤC SẢN PHẨM";
            this.Load += new System.EventHandler(this.frmDanhMucSanPham_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGVSanPham)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loi1)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.flowLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVSanPham;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtMaSP;
        private System.Windows.Forms.Label labelMaSP;
        private System.Windows.Forms.TextBox txtMauSac;
        private System.Windows.Forms.Label labelMauSac;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.TextBox txtDVTinh;
        private System.Windows.Forms.Label labelDVTinh;
        private System.Windows.Forms.Label labelMaLoai;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.Label labelTenSP;
        private System.Windows.Forms.TextBox txtMaSP0;
        private System.Windows.Forms.Label labelMaSP0;
        private System.Windows.Forms.Button btn_TimKiem;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_xoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label labelGiaBan;
        private System.Windows.Forms.Button btnMaLoai;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboMaLoai;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.ComboBox cboSize;
        private System.Windows.Forms.ErrorProvider loi1;
        private System.Windows.Forms.NumericUpDown nudGiaBan;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
    }
}
