using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class NhanVien_DAL : DataProvider
    {
        public List<NhanVien_DTO> LoadNhanVien()
        {
            string sChuoiTruyVan = "SELECT * FROM NHAN_VIEN";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            if (dt.Rows.Count > 0 && dt != null)
            {
                List<NhanVien_DTO> lstNV_DTO = new List<NhanVien_DTO>();
                NhanVien_DTO nv;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    nv = new NhanVien_DTO();
                    nv.MaNV = dt.Rows[i]["MaNV"].ToString();
                    nv.TenNV = (dt.Rows[i]["TenNV"].ToString());
                    nv.NgSinhNV = DateTime.Parse(dt.Rows[i]["NgSinhNV"].ToString());
                    nv.GioiTinh = (dt.Rows[i]["GioiTinh"].ToString());
                    nv.CMND = (dt.Rows[i]["CMND"].ToString());
                    nv.DiaChi = dt.Rows[i]["DiaChi"].ToString();
                    nv.SDT = dt.Rows[i]["SDT"].ToString();
                    nv.MaChucVu = dt.Rows[i]["MaChucVu"].ToString();
                    lstNV_DTO.Add(nv);

                }
                return lstNV_DTO;
            }
            else { return null; }
        }

        public bool ThemNhanVien(NhanVien_DTO nv)
        {
            //Tạo truy vấn và gọi về phương thức xử lý của class DataProvider.TruyVanExecuteNonQuery
            string sChuoiTruyVan = string.Format("INSERT INTO NHAN_VIEN (MaNV, TenNV, NgSinhNV, CMND, GioiTinh, DiaChi, SDT, MaChucVu) VALUES ('{0}',N'{1}','{2:yyyy-MM-dd}','{3}',N'{4}',N'{5}','{6}','{7}')", nv.MaNV, nv.TenNV, nv.NgSinhNV, nv.CMND, nv.GioiTinh, nv.DiaChi, nv.SDT, nv.MaChucVu);
            bool saukhitruyvan = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return saukhitruyvan;
        }
        public bool KiemTraTonTaiMaNV(NhanVien_DTO nv)
        {
            string sChuoiTruyVan = "SELECT COUNT(*) FROM NhanVien WHERE MaNV = @MaNV";
            bool saukhitruyvan = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return saukhitruyvan;

        }
        //Phương thức xử lý sửa NhanVien
        public bool SuaNhanVien(NhanVien_DTO nv)
        {
            string sChuoiTruyVan = string.Format("UPDATE NHAN_VIEN SET TenNV = N'{0}', NgSinhNV = '{1:yyyy-MM-dd}', GioiTinh = N'{2}', CMND = '{3}', DiaChi= N'{4}', SDT = '{5}', MaChucVu = '{6}' WHERE MaNV = '{7}'", nv.TenNV, nv.NgSinhNV, nv.GioiTinh, nv.CMND, nv.DiaChi, nv.SDT, nv.MaChucVu, nv.MaNV);
            bool saukhitruyvan = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return saukhitruyvan;
        }

        //Phương thức xử lý xoá NhanVien
        public bool XoaNhanVien(NhanVien_DTO nv)
        {
            string sChuoiTruyVan = string.Format("DELETE FROM NHAN_VIEN WHERE MaNV = '{0}'", nv.MaNV);
            bool saukhitruyvan = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return saukhitruyvan;
        }

        //Phương thức xử lý tìm NhanVien
        public DataTable TimNhanVien(string TuKhoa)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM NHAN_VIEN WHERE MaNV LIKE '%{0}%'", TuKhoa);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}