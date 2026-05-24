using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TaiKhoan_DAL : DataProvider
    {
        //Phương thức xử lý load TaiKhoan
        public DataTable LoadTaiKhoan()
        {
            string sChuoiTruyVan = "select * from TAI_KHOAN";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

        //Phương thức xử lý thêm TaiKhoan
        public bool ThemTaiKhoan(TaiKhoan_DTO tkDTO)
        {
            //Tạo truy vấn và gọi về phương thức xử lý của class DataProvider.TruyVanExecuteNonQuery
            string sChuoiTruyVan = string.Format("INSERT INTO TAI_KHOAN (TaiKhoan, MatKhau, PhanQuyen, MaNV) VALUES ('{0}', '{1}','{2}','{3}')", tkDTO.TaiKhoan, tkDTO.MatKhau, tkDTO.PhanQuyen, tkDTO.MaNV);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý sửa TaiKhoan
        public bool SuaTaiKhoan(TaiKhoan_DTO tkDTO)
        {
            string sChuoiTruyVan = string.Format("UPDATE TAI_KHOAN SET  MatKhau = '{0}', PhanQuyen = '{1}', MaNV = '{2}' WHERE TaiKhoan = '{3}'", tkDTO.MatKhau, tkDTO.PhanQuyen, tkDTO.MaNV, tkDTO.TaiKhoan);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý xoá TaiKhoan
        public bool XoaTaiKhoan(TaiKhoan_DTO tkDTO)
        {
            string sChuoiTruyVan = string.Format("DELETE FROM TAI_KHOAN WHERE TaiKhoan = '{0}'", tkDTO.TaiKhoan);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phuong thuc them TaiKhoan

        public DataTable TimTaiKhoan(string TuKhoa)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM TAI_KHOAN WHERE MaNV LIKE '%{0}%'", TuKhoa);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

        // Phuong thuc DangNhap
        public DataTable DangNhap(string TaiKhoan, string MatKhau)
        {
            string sChuoiTruyVan = "select * from TAI_KHOAN where TaiKhoan = N'" + TaiKhoan + "' and MatKhau = N'" + MatKhau + "'";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

    }

}
