using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ChiTietHoaDon_DAL : DataProvider
    {
        //Phương thức xử lý load ChiTietHoaDon
        public List<ChiTietHoaDon_DTO> LoadChiTietHoaDon()
        {
            string sChuoiTruyVan = "SELECT * FROM CHI_TIET_HOA_DON";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            if(dt != null && dt.Rows.Count > 0)//Nếu datatable hợp lệ và có giá trị
            {
                List<ChiTietHoaDon_DTO> lstCTHD_DTO = new List<ChiTietHoaDon_DTO> ();
                ChiTietHoaDon_DTO cthdDTO;
                for(int i = 0; i < dt.Rows.Count; i++)//Duyệt datatable và đưa vào list đối tượng CTHD_DTO
                {
                    cthdDTO = new ChiTietHoaDon_DTO();
                    cthdDTO.MaHD = dt.Rows[i]["MaHD"].ToString();
                    cthdDTO.MaSP = dt.Rows[i]["MaSP"].ToString();
                    cthdDTO.SoLuongMua = int.Parse(dt.Rows[i]["SoLuongMua"].ToString());
                    cthdDTO.DonGia = decimal.Parse(dt.Rows[i]["DonGia"].ToString());
                    cthdDTO.TongGia = decimal.Parse(dt.Rows[i]["TongGia"].ToString());
                    //add cthd vào lstCTHD_DTO
                    lstCTHD_DTO.Add(cthdDTO);
                }
                return lstCTHD_DTO;
            }
            else { return null; }
        }

        //Phương thức xử lý thêm ChiTietHoaDon
        public bool ThemChiTietHoaDon(ChiTietHoaDon_DTO cthdDTO)
        {
            //Tạo truy vấn và gọi về phương thức xử lý của class DataProvider.TruyVanExecuteNonQuery
            string sChuoiTruyVan = string.Format("INSERT INTO CHI_TIET_HOA_DON (MaHD, MaSP, SoLuongMua, DonGia, TongGia) VALUES ('{0}','{1}',{2},{3},{4})", cthdDTO.MaHD, cthdDTO.MaSP, cthdDTO.SoLuongMua, cthdDTO.DonGia, cthdDTO.TongGia);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý sửa ChiTietHoaDon
        public bool SuaChiTietHoaDon(ChiTietHoaDon_DTO cthdDTO)
        {
            string sChuoiTruyVan = string.Format("UPDATE CHI_TIET_HOA_DON SET SoLuongMua = {0}, DonGia = {1}, TongGia = {2} WHERE MaHD = '{3}' AND MaSP = '{4}'", cthdDTO.SoLuongMua, cthdDTO.DonGia, cthdDTO.TongGia,cthdDTO.MaHD, cthdDTO.MaSP);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý xoá ChiTietHoaDon
        public bool XoaChiTietHoaDon(ChiTietHoaDon_DTO cthdDTO)
        {
            string sChuoiTruyVan = string.Format("DELETE FROM CHI_TIET_HOA_DON WHERE MaHD = '{0}' AND MaSP = '{1}'", cthdDTO.MaHD,cthdDTO.MaSP);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }
        
        //Phương thức xử lý tìm ChiTietHoaDon
        public DataTable TimChiTietHoaDon(string TuKhoa)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM CHI_TIET_HOA_DON WHERE MaHD LIKE '%{0}%'", TuKhoa);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

        //Phương thức in hoá đơn
        public DataTable InHoaDon(string MaHD)
        {
            string sChuoiTruyVan = "SELECT hd.MaHD, hd.NgayTaoHD, kh.TenKH, sp.TenSP, ct.SoLuongMua, sp.GiaBan " +
                           "FROM HOA_DON hd " +
                           "INNER JOIN CHI_TIET_HOA_DON ct ON hd.MaHD = ct.MaHD " +
                           "INNER JOIN KHACH_HANG kh ON hd.MaKH = kh.MaKH " +
                           "INNER JOIN SAN_PHAM sp ON ct.MaSP = sp.MaSP WHERE hd.MaHD = " + "'" + MaHD + "'";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}
