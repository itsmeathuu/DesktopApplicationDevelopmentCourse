using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class LoaiSanPham_DAL : DataProvider
    {
        //Phương thức xử lý load LoaiSanPham
        public List<LoaiSanPham_DTO> LoadLoaiSanPham()
        {
            string sChuoiTruyVan = "SELECT * FROM LOAI_SAN_PHAM";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            if (dt.Rows.Count > 0 && dt != null)
            {
                List<LoaiSanPham_DTO> lstlsp_DTO = new List<LoaiSanPham_DTO>();
                LoaiSanPham_DTO lspDTO;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    lspDTO = new LoaiSanPham_DTO();
                    lspDTO.MaLoai = dt.Rows[i]["MaLoai"].ToString();
                    lspDTO.TenLoai = dt.Rows[i]["TenLoai"].ToString();
                    lstlsp_DTO.Add(lspDTO);
                }
                return lstlsp_DTO;
            }
            else { return null; }
        }

        //Phương thức xử lý thêm LoaiSanPham
        public bool ThemLoaiSanPham(LoaiSanPham_DTO lspDTO)
        {
            //Tạo truy vấn và gọi về phương thức xử lý của class DataProvider.TruyVanExecuteNonQuery
            string sChuoiTruyVan = string.Format("INSERT INTO LOAI_SAN_PHAM (MaLoai, TenLoai) VALUES ('{0}', N'{1}')", lspDTO.MaLoai, lspDTO.TenLoai);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý sửa LoaiSanPham
        public bool SuaLoaiSanPham(LoaiSanPham_DTO lspDTO)
        {
            string sChuoiTruyVan = string.Format("UPDATE LOAI_SAN_PHAM SET TenLoai = N'{0}' WHERE MaLoai = '{1}'", lspDTO.TenLoai, lspDTO.MaLoai);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý xoá LoaiSanPham
        public bool XoaLoaiSanPham(LoaiSanPham_DTO lspDTO)
        {
            string sChuoiTruyVan = string.Format("DELETE FROM LOAI_SAN_PHAM WHERE MaLoai = '{0}'", lspDTO.MaLoai);
            bool ketQua = TruyVanExecuteNonQuery(sChuoiTruyVan);
            return ketQua;
        }

        //Phương thức xử lý tìm LoaiSanPham
        public DataTable TimLoaiSanPham(string TuKhoa)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM LOAI_SAN_PHAM WHERE MaLoai LIKE '%{0}%'", TuKhoa);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}
