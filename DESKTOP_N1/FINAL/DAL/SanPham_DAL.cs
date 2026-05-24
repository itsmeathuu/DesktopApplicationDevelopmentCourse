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
    public class SanPham_DAL : DataProvider
    {

        //Phương thức xử lý load SanPham 
        public DataTable LoadSanPham()
        {
            string sChuoiTruyVan = "select * from SAN_PHAM";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

        //Phương thức thêm SanPham
        public bool ThemSanPham(SanPham_DTO spDTO)
        {
            //Tạo truy vấn và gọi về phương thức xử lý của class DataProvider.TruyVanExecuteNonQuery
            string sChuoiTruyVan = string.Format("INSERT INTO SAN_PHAM (MaSP, TenSP, DVTinh, MauSac, Size, GiaBan, SoLuong, MaLoai) VALUES ('{0}',N'{1}',N'{2}',N'{3}','{4}',{5}, 6, '{7}')", spDTO.MaSP, spDTO.TenSP, spDTO.DVTinh, spDTO.MauSac, spDTO.Size, spDTO.GiaBan, spDTO.SoLuong, spDTO.MaLoai);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức sửa SanPham
        public bool SuaSanPham(SanPham_DTO spDTO)
        {
            string sChuoiTruyVan = string.Format("UPDATE SAN_PHAM SET TenSP = N'{0}', DVTinh = N'{1}', MauSac = N'{2}', Size = '{3}', GiaBan = 4, SoLuong = 5, MaLoai = '{6}' WHERE MaSP = '{7}'", spDTO.TenSP, spDTO.DVTinh, spDTO.MauSac, spDTO.Size, spDTO.GiaBan, spDTO.SoLuong, spDTO.MaLoai, spDTO.MaSP);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xoá SanPham
        public bool XoaSanPham(SanPham_DTO spDTO)
        {
            string sChuoiTruyVan = string.Format("DELETE FROM SAN_PHAM WHERE MaSP = '{0}'", spDTO.MaSP);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức timkiem SanPham
        public DataTable TimSanPham(string TuKhoa)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM SAN_PHAM WHERE MaSP LIKE '%{0}%'", TuKhoa);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}
