using BLL;
using DTO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DoAnCuoiKy_DESKTOP
{
    public partial class frmPhieuNhap : Form
    {
        PhieuNhap_BLL bLLPN = new PhieuNhap_BLL();
        PhieuNhap_DTO pn = null;
        ChiTietPhieuNhap_BLL bLLCTPN = new ChiTietPhieuNhap_BLL();
        ChiTietPhieuNhap_DTO ctpn = null;
        public frmPhieuNhap()
        {
            InitializeComponent();
        }

        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            dgvPN.DataSource = bLLPN.SelectPhieuNhap();
            dgvPN.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCTPN.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCTPN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            try
            {
                dgvCTPN.DataSource = bLLCTPN.SelectChiTietPN();
            }
            catch
            {
                Console.Write(" Error ");
            }

        }
        //Tạo PN
        private void btnTao_Click(object sender, EventArgs e)
        {

            if (this.txtMaNhap.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã nhập ", "Thông Báo");
                txtMaNhap.Focus();
            }
            else
             if (this.txtNCC.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền nhà cung cấp ", "Thông Báo");
                txtNCC.Focus();
            }
            else
             if (this.txtTongGT.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền tổng giá trị nhập ", "Thông Báo");
                txtTongGT.Focus();
            }
            else
                try
                {

                    string manhap = txtMaNhap.Text;
                    DateTime ngaynhap = dtpNgayNhap.Value;
                    string nhacungcap = txtNCC.Text;
                    decimal tonggtr = decimal.Parse(txtTongGT.Text);
                    PhieuNhap_DTO pn = new PhieuNhap_DTO(manhap, nhacungcap, ngaynhap, tonggtr);
                    PhieuNhap_BLL.InsertPhieuNhap(pn);
                    MessageBox.Show(" Bạn đã thêm thành công phiếu nhập " + txtMaNhap.Text, " Thông báo");
                    dgvPN.DataSource = bLLPN.SelectPhieuNhap();
                    txtMaNhap.Text = " ";
                    txtNCC.Text = " ";
                    txtTongGT.Text = " ";


                }
                catch (Exception ex)
                {
                    MessageBox.Show(" Mã nhập " + txtMaNhap.Text + "đã tồn tại. Vui lòng điền mã nhập mới", "Thông Báo Lỗi!");
                }
        }
        //Sửa PN
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (this.txtMaNhap.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã nhập ");
                txtMaNhap.Focus();
            }
            else
             if (this.txtNCC.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền nhà cung cấp ");
                txtNCC.Focus();
            }
            else
             if (this.txtTongGT.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền tổng giá trị nhập ");
                txtTongGT.Focus();
            }
            else
            {
                string manhap = txtMaNhap.Text;
                string nhacungcap = txtNCC.Text;
                DateTime ngaynhap = dtpNgayNhap.Value;
                decimal tonggtr = decimal.Parse(txtTongGT.Text);
                PhieuNhap_DTO pn = new PhieuNhap_DTO(manhap, nhacungcap, ngaynhap, tonggtr);
                if (bLLPN.UpdatePhieuNhap(pn) == true)
                {
                    dgvPN.DataSource = bLLPN.SelectPhieuNhap();
                    MessageBox.Show(" Bạn đã sửa thành công phiếu nhập " + txtMaNhap.Text, "Thông Báo");
                    txtMaNhap.Text = " ";
                    txtNCC.Text = " ";
                    txtTongGT.Text = " ";
                }
                else
                {
                    MessageBox.Show("Sửa thất bại, bạn không được sửa Mã nhập ", "THÔNG BÁO LỖI!");
                }
            }


        }
        // Xóa PN
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string manhap = txtMaNhap.Text;
                string nhacungcap = txtNCC.Text;
                DateTime ngaynhap = dtpNgayNhap.Value;
                decimal tonggtr = decimal.Parse(txtTongGT.Text);
                PhieuNhap_DTO pn = new PhieuNhap_DTO(manhap, nhacungcap, ngaynhap, tonggtr);
                PhieuNhap_BLL.DeletePhieuNhap(manhap);
                MessageBox.Show(" Bạn đã xóa thành công phiếu nhập " + txtMaNhap.Text, "Thông Báo");
                dgvPN.DataSource = bLLPN.SelectPhieuNhap();
                txtMaNhap.Text = " ";
                txtNCC.Text = " ";
                txtTongGT.Text = " ";
            }
            catch (Exception ex)
            {
                MessageBox.Show(" Đã xảy ra lỗi. Vui lòng xóa chi tiết phiếu nhâp " + txtMaNhap.Text, " Thông Báo Lỗi!");

            }
        }
        //Click cell phiếu nhập
        private void dgvPN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i;
            i = dgvPN.CurrentRow.Index;
            txtMaNhap.Text = dgvPN.Rows[i].Cells[0].Value.ToString();
            txtNCC.Text = dgvPN.Rows[i].Cells[2].Value.ToString();
            dtpNgayNhap.Text = dgvPN.Rows[i].Cells[1].Value.ToString();
            txtTongGT.Text = dgvPN.Rows[i].Cells[3].Value.ToString();
        }
        //Tìm kiếm
        public void LoadGrid()
        {
            dgvPN.DataSource = bLLPN.SelectPhieuNhap();
        }
        public void LoadGrid1()
        {
            dgvCTPN.DataSource = bLLCTPN.SelectChiTietPN();
        }
        public void LoadGridByKeyWord()
        {
            dgvPN.DataSource = bLLPN.TimPhieuNhap(txtFind.Text);

        }
        public void LoadGridByKeyWord1()
        {
            dgvCTPN.DataSource = bLLCTPN.TimChiTietPN(txtFind.Text);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            LoadGridByKeyWord();
            LoadGridByKeyWord1();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {

            txtFind.Text = " ";
            LoadGrid();
            LoadGrid1();
        }
        Bitmap bitmap;
        // In phiếu nhập
        private void btnIn_Click(object sender, EventArgs e)
        {

            int height = dgvPN.Height;
            dgvPN.Height = dgvPN.Rows.Count * dgvPN.RowTemplate.Height * 2;
            bitmap = new Bitmap(dgvPN.Width, dgvPN.Height);
            dgvPN.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvPN.Width, dgvPN.Height));
            printPreviewDialog1.PrintPreviewControl.Zoom = 1;
            printPreviewDialog1.ShowDialog();
            dgvPN.Height = height;
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(bitmap, 0, 0);
        }
        // Click cell
        private void dgvCTPN_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int y;
            y = dgvCTPN.CurrentRow.Index;
            txtctMaNhap.Text = dgvCTPN.Rows[y].Cells[0].Value.ToString();
            cboMaSP.Text = dgvCTPN.Rows[y].Cells[1].Value.ToString();
            txtDonGiaNhap.Text = dgvCTPN.Rows[y].Cells[3].Value.ToString();
            txtTongNhap.Text = dgvCTPN.Rows[y].Cells[4].Value.ToString();
            txtSLNhap.Text = dgvCTPN.Rows[y].Cells[2].Value.ToString();
        }
        //Tạo CTPN
        private void TaoCTPN_Click(object sender, EventArgs e)
        {
            if (this.txtctMaNhap.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã nhập ", " Thông Báo Lỗi!");
                txtctMaNhap.Focus();
            }
            else
             if (this.cboMaSP.Items == null)
            {
                MessageBox.Show(" Vui lòng điền mã sản phẩm ", " Thông Báo Lỗi!");
                cboMaSP.Focus();
            }
            else
             if (this.txtSLNhap.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền số lượng nhập ", " Thông Báo Lỗi!");
                txtSLNhap.Focus();
            }
            else
            if (this.txtDonGiaNhap.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền đơn giá nhập ", " Thông Báo Lỗi!");
                txtDonGiaNhap.Focus();
            }
            else

                try
                {
                    string manhap = txtctMaNhap.Text;
                    string masp = cboMaSP.Text;
                    int soluongnhap = int.Parse(txtSLNhap.Text);
                    decimal dongianhap = decimal.Parse(txtDonGiaNhap.Text);
                    //decimal tongnhap = decimal.Parse(txtTongNhap.Text);
                    decimal tongnhap = soluongnhap * dongianhap;
                    ChiTietPhieuNhap_DTO ctpn = new ChiTietPhieuNhap_DTO(manhap, masp, soluongnhap, dongianhap, tongnhap);
                    ChiTietPhieuNhap_BLL.InsertChiTietPN(ctpn);
                    MessageBox.Show(" Bạn đã tạo thành công chi tiết của phiếu nhập " + txtctMaNhap.Text);
                    dgvCTPN.DataSource = bLLCTPN.SelectChiTietPN();
                    txtctMaNhap.Text = " ";
                    cboMaSP.Text = " ";
                    txtSLNhap.Text = " ";
                    txtDonGiaNhap.Text = " ";
                    txtTongNhap.Text = " ";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(" Không tồn tại mã nhập " + txtctMaNhap.Text + "Vui lòng nhập lại mã nhập");
                }

        }
        //Xóa CTPN
        private void btnXoaCTPN_Click(object sender, EventArgs e)
        {
            try
            {
                string manhap = txtctMaNhap.Text;
                string masp = cboMaSP.Text;
                int soluongnhap = int.Parse(txtSLNhap.Text);
                decimal dongianhap = decimal.Parse(txtDonGiaNhap.Text);
                decimal tongnhap = decimal.Parse(txtTongNhap.Text);
                ChiTietPhieuNhap_DTO ctpn = new ChiTietPhieuNhap_DTO(manhap, masp, soluongnhap, dongianhap, tongnhap);
                ChiTietPhieuNhap_BLL.DeleteChiTietPN(manhap);
                MessageBox.Show(" Bạn đã xóa thành công chi tiết phiếu nhập " + txtctMaNhap.Text);
                dgvCTPN.DataSource = bLLCTPN.SelectChiTietPN();
                txtctMaNhap.Text = " ";
                cboMaSP.Text = " ";
                txtSLNhap.Text = " ";
                txtDonGiaNhap.Text = " ";
                txtTongNhap.Text = " ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tồn tại mã nhập " + txtctMaNhap.Text + "Vui lòng nhập lại mã nhập");
            }
        }
        //Sửa CTPN
        private void btnUpCTPN_Click(object sender, EventArgs e)
        {
            if (this.txtctMaNhap.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền mã nhập ", " Thông Báo Lỗi!");
                txtctMaNhap.Focus();
            }
            else
             if (this.cboMaSP.Items == null)
            {
                MessageBox.Show(" Vui lòng điền mã sản phẩm ", " Thông Báo Lỗi!");
                cboMaSP.Focus();
            }
            else
             if (this.txtSLNhap.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền số lượng nhập ", " Thông Báo Lỗi!");
                txtSLNhap.Focus();
            }
            else
            if (this.txtDonGiaNhap.TextLength == 0)
            {
                MessageBox.Show(" Vui lòng điền đơn giá nhập ", " Thông Báo Lỗi!");
                txtDonGiaNhap.Focus();
            }
            else

            {
                string manhap = txtctMaNhap.Text;
                string masp = cboMaSP.Text;
                int soluongnhap = int.Parse(txtSLNhap.Text);
                decimal dongianhap = decimal.Parse(txtDonGiaNhap.Text);
                decimal tongnhap = soluongnhap * dongianhap;
                ChiTietPhieuNhap_DTO ctpn = new ChiTietPhieuNhap_DTO(manhap, masp, soluongnhap, dongianhap, tongnhap);
                if (bLLCTPN.UpdateChiTietPN(ctpn) == true)
                {
                    MessageBox.Show("Bạn đã sửa thành công chi tiết phiếu nhập " + txtctMaNhap.Text);
                    dgvCTPN.DataSource = bLLCTPN.SelectChiTietPN();
                    txtctMaNhap.Text = " ";
                    cboMaSP.Text = " ";
                    txtSLNhap.Text = " ";
                    txtDonGiaNhap.Text = " ";
                    txtTongNhap.Text = " ";
                }
                else
                {
                    MessageBox.Show("Sửa thất bại, bạn không được sửa Mã nhập ", "THÔNG BÁO LỖI!");
                }
            }

        }

        private void btnRe1_Click(object sender, EventArgs e)
        {
            txtMaNhap.Text = " ";
            txtNCC.Text = " ";
            txtTongGT.Text = " ";
            txtctMaNhap.Text = " ";
            cboMaSP.Text = " ";
            txtDonGiaNhap.Text = " ";
            txtSLNhap.Text = " ";
            txtTongNhap.Text = " ";
        }
        // Rành buộc chỉ được nhập số
        private void txtTongGT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDonGiaNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSLNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTongNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        // In chi tiết phiếu nhập
        private void btnInCTPN_Click(object sender, EventArgs e)
        {
            int height = dgvCTPN.Height;
            dgvCTPN.Height = dgvCTPN.Rows.Count * dgvCTPN.RowTemplate.Height * 2;
            bitmap = new Bitmap(dgvCTPN.Width, dgvCTPN.Height);
            dgvCTPN.DrawToBitmap(bitmap, new Rectangle(0, 0, dgvCTPN.Width, dgvCTPN.Height));
            printPreviewDialog1.PrintPreviewControl.Zoom = 1;
            printPreviewDialog1.ShowDialog();
            dgvCTPN.Height = height;
        }


        // check lỗi mã nhập
        private void txtMaNhap_TextChanged(object sender, EventArgs e)
        {
            txtMaNhap.Focus();
            Control control = (Control)sender;

            if (control.Text.Length > 5)
            {
                MessageBox.Show(" Mã nhập không được quá 5 ký tự. Vui lòng nhập lại! ", " Thông Báo Lỗi!");
                txtMaNhap.Text = " ";
            }

        }
        // check lỗi mã nhập chi tiết
        private void txtctMaNhap_TextChanged(object sender, EventArgs e)
        {
            txtctMaNhap.Focus();
            Control control = (Control)sender;

            if (control.Text.Length >= 6)
            {
                MessageBox.Show(" Mã nhập không được quá 5 ký tự. Vui lòng nhập lại! ", " Thông Báo Lỗi!");
                txtctMaNhap.Text = " ";
            }

        }

        private void txtFind_TextChanged(object sender, EventArgs e)
        {
            txtFind.Focus();
            Control control = (Control)sender;

            if (control.Text.Length >= 6)
            {
                MessageBox.Show(" Mã nhập không được quá 5 ký tự. Vui lòng nhập lại! ", " Thông Báo Lỗi!");
                txtFind.Text = " ";
            }
        }
    }
}
