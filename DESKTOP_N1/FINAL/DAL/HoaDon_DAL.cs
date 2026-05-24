using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class HoaDon_DAL : DataProvider
    {
        //Phương thức xử lý load HoaDon
        public List<HoaDon_DTO> LoadHoaDon()
        {
            string sChuoiTruyVan = "SELECT * FROM HOA_DON";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            if(dt.Rows.Count > 0 && dt != null)
            {
                List<HoaDon_DTO> lstHD_DTO = new List<HoaDon_DTO>();
                HoaDon_DTO hdDTO;
                for(int i = 0; i< dt.Rows.Count; i++)
                {
                    hdDTO = new HoaDon_DTO();
                    hdDTO.MaHD = dt.Rows[i]["MaHD"].ToString();
                    hdDTO.NgayTaoHD = DateTime.Parse(dt.Rows[i]["NgayTaoHD"].ToString());
                    hdDTO.TriGia = decimal.Parse(dt.Rows[i]["TriGia"].ToString());
                    hdDTO.KhuyenMai = decimal.Parse(dt.Rows[i]["KhuyenMai"].ToString());
                    hdDTO.TongTien = decimal.Parse(dt.Rows[i]["TongTien"].ToString());
                    hdDTO.GhiChu = dt.Rows[i]["GhiChu"].ToString();
                    hdDTO.MaKH = dt.Rows[i]["MaKH"].ToString();
                    hdDTO.MaNV = dt.Rows[i]["MaNV"].ToString();
                    lstHD_DTO.Add(hdDTO);
                }
                return lstHD_DTO;
            }
            else { return null; }
        }

        //Phương thức xử lý thêm HoaDon
        public bool ThemHoaDon(HoaDon_DTO hdDTO)
        {
            //Tạo truy vấn và gọi về phương thức xử lý của class DataProvider.TruyVanExecuteNonQuery
            string sChuoiTruyVan = string.Format("INSERT INTO HOA_DON (MaHD, NgayTaoHD, TriGia, KhuyenMai, TongTien, GhiChu, MaKH, MaNV) VALUES ('{0}','{1:yyyy-MM-dd HH:mm:ss}',{2},{3},{4},N'{5}','{6}','{7}')", hdDTO.MaHD,hdDTO.NgayTaoHD,hdDTO.TriGia,hdDTO.KhuyenMai,hdDTO.TongTien,hdDTO.GhiChu,hdDTO.MaKH,hdDTO.MaNV);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý sửa HoaDon
        public bool SuaHoaDon(HoaDon_DTO hdDTO)
        {
            string sChuoiTruyVan = string.Format("UPDATE HOA_DON SET NgayTaoHD = '{0:yyyy-MM-dd HH:mm:ss}', TriGia = {1}, KhuyenMai = {2}, TongTien = {3}, GhiChu = N'{4}', MaKH = '{5}', MaNV = '{6}' WHERE MaHD = '{7}'", hdDTO.NgayTaoHD, hdDTO.TriGia, hdDTO.KhuyenMai, hdDTO.TongTien, hdDTO.GhiChu, hdDTO.MaKH, hdDTO.MaNV,hdDTO.MaHD);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý xoá HoaDon
        public bool XoaHoaDon(HoaDon_DTO hdDTO)
        {
            string sChuoiTruyVan = string.Format("DELETE FROM HOA_DON WHERE MaHD = '{0}'", hdDTO.MaHD);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý tìm HoaDon
        public DataTable TimHoaDon(string TuKhoa)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM HOA_DON WHERE MaHD LIKE '%{0}%'", TuKhoa);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

        //Phương thức xử lý tính Tổng tiền
        public decimal TinhTong(string key)
        {
            string sChuoiTruyVan = string.Format("SELECT SUM(TongGia) AS Tong FROM CHI_TIET_HOA_DON WHERE MaHD LIKE '%{0}%'", key);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            string kq = dt.Rows[0]["Tong"].ToString();
            if (kq=="")
                kq= "0";
            return decimal.Parse(kq);
        }
    }
}
