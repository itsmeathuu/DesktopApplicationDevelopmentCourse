using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class KhachHang_DAL : DataProvider
    {
        //Phương thức xử lý load KhachHang 
        public DataTable LoadKhachHang()
        {
            string sChuoiTruyVan = "select * from KHACH_HANG";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

        //Phương thức xử lý thêm KhachHang
        public bool ThemKhachHang(KhachHang_DTO khDTO)
        {
            //Tạo truy vấn và gọi về phương thức xử lý của class DataProvider.TruyVanExecuteNonQuery
            string sChuoiTruyVan = string.Format("INSERT INTO KHACH_HANG (MaKH, TenKH, NgSinhKH, GioiTinh, DiaChi, SDT) VALUES ('{0}', N'{1}','{2:yyyy-MM-dd}',N'{3}',N'{4}','{5}')", khDTO.MaKH, khDTO.TenKH, khDTO.NgaySinhKH, khDTO.GioiTinh, khDTO.DiaChi, khDTO.SDT);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý sửa KhachHang
        public bool SuaKhachHang(KhachHang_DTO khDTO)
        {
            string sChuoiTruyVan = string.Format("UPDATE KHACH_HANG SET TenKH = N'{0}', NgSinhKH = '{1:yyyy-MM-dd}', GioiTinh = N'{2}', DiaChi= N'{3}', SDT = '{4}' WHERE MaKH = '{5}'", khDTO.TenKH, khDTO.NgaySinhKH, khDTO.GioiTinh, khDTO.DiaChi, khDTO.SDT, khDTO.MaKH);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý xoá KhachHang
        public bool XoaKhachHang(KhachHang_DTO khDTO)
        {
            string sChuoiTruyVan = string.Format("DELETE FROM KHACH_HANG WHERE MaKH = '{0}'", khDTO.MaKH);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức timkiem KhachHang
        public DataTable TimKhachHang(string TuKhoa)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM KHACH_HANG WHERE MaKH LIKE '%{0}%'", TuKhoa);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}
