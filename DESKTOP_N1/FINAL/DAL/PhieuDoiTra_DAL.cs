using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data;

namespace DAL
{
    public class PhieuDoiTra_DAL : DataProvider
    {
        public List<PhieuDoiTra_DTO> LoadPhieuDoiTra()
        {
            string sChuoiTruyVan = "SELECT * FROM PHIEU_DOI_TRA";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            if (dt.Rows.Count > 0 && dt != null)
            {
                List<PhieuDoiTra_DTO> lstpdt = new List<PhieuDoiTra_DTO>();
                PhieuDoiTra_DTO pdt;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    pdt = new PhieuDoiTra_DTO();
                    pdt.MaPDT = dt.Rows[i]["MaPDT"].ToString();
                    pdt.SoLuongDoi = int.Parse(dt.Rows[i]["SoLuongDoi"].ToString());
                    pdt.TongTien = decimal.Parse(dt.Rows[i]["TongTien"].ToString());
                    pdt.NgLap = DateTime.Parse(dt.Rows[i]["NgLap"].ToString());
                    pdt.MaSP = (dt.Rows[i]["MaSP"].ToString());
                    pdt.MaHD = dt.Rows[i]["MaHD"].ToString();
                    pdt.MaNV = dt.Rows[i]["MaNV"].ToString();
                    pdt.LyDoDoiTra = dt.Rows[i]["LyDoDoiTra"].ToString();
                    pdt.YeuCauDoiTra = dt.Rows[i]["YeuCauDoiTra"].ToString();
                    lstpdt.Add(pdt);

                }
                return lstpdt;
            }
            else { return null; }
        }

        //Phương thức xử lý thêm PhieuDoiTra
        public bool ThemPhieuDoiTra(PhieuDoiTra_DTO pdt)
        {
            //Tạo truy vấn và gọi về phương thức xử lý của class DataProvider.TruyVanExecuteNonQuery
            string sChuoiTruyVan = string.Format("INSERT INTO PHIEU_DOI_TRA (MaPDT, MaSP, NgLap, MaHD, MaNV, LyDoDoiTra, YeuCauDoiTra, SoLuongDoi, TongTien) VALUES ('{0}',N'{1}','{2:yyyy-MM-dd}','{3}','{4}',N'{5}',N'{6}','{7}','{8}')", pdt.MaPDT, pdt.MaSP, pdt.NgLap, pdt.MaHD, pdt.MaNV, pdt.LyDoDoiTra, pdt.YeuCauDoiTra, pdt.SoLuongDoi, pdt.TongTien);
            bool saukhitruyvan = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return saukhitruyvan;
        }

        //Phương thức xử lý sửa PhieuDoiTra
        public bool SuaPhieuDoiTra(PhieuDoiTra_DTO pdt)
        {
            string sChuoiTruyVan = string.Format("UPDATE PHIEU_DOI_TRA SET MaSP = N'{0}', NgLap = '{1:yyyy-MM-dd}', MaHD = '{2}', MaNV = '{3}', LyDoDoiTra= N'{4}', YeuCauDoiTra = N'{5}', SoLuongDoi = '{6}', TongTien = '{7}' WHERE MaPDT = '{8}'", pdt.MaSP, pdt.NgLap, pdt.MaHD, pdt.MaNV, pdt.LyDoDoiTra, pdt.YeuCauDoiTra, pdt.SoLuongDoi, pdt.TongTien, pdt.MaPDT);
            bool saukhitruyvan = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return saukhitruyvan;
        }

        //Phương thức xử lý xoá PhieuDoiTra
        public bool XoaPhieuDoiTra(PhieuDoiTra_DTO pdt)
        {
            string sChuoiTruyVan = string.Format("DELETE FROM PHIEU_DOI_TRA WHERE MaPDT = '{0}'", pdt.MaPDT);
            bool saukhitruyvan = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return saukhitruyvan;
        }

        //Phương thức xử lý tìm PhieuDoiTra
        public DataTable TimPhieuDoiTra(string TuKhoa)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM PHIEU_DOI_TRA WHERE MaPDT LIKE '%{0}%'", TuKhoa);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

        //In
        public DataTable InPhieuDoiTra(string MaPDT)
        {
            string sChuoiTruyVan = "SELECT pdt.MaPDT, nv.TenNV, sp.TenSP, hd.MaHD, kh.TenKH " +
                           "FROM PHIEU_DOI_TRA pdt " +
                           "INNER JOIN HOA_DON hd ON pdt.MaHD = hd.MaHD " +
                           "INNER JOIN NHAN_VIEN nv ON hd.MaNV = nv.MaNV " +
                           "INNER JOIN KHACH_HANG kh ON hd.MaKH = kh.MaKH " +
                           "INNER JOIN SAN_PHAM sp ON pdt.MaSP = sp.MaSP WHERE pdt.MaPDT = " + "'" + MaPDT + "'";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}