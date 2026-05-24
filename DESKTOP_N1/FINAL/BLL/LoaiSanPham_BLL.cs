using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class LoaiSanPham_BLL
    {
        //Tạo đối tượng hdDAL từ class LoaiSanPham_DAL ở tầng DAL
        LoaiSanPham_DAL lspDAL = new LoaiSanPham_DAL();

        //Xây dựng nghiệp vụ Load LoaiSanPham
        public List<LoaiSanPham_DTO> LoadLoaiSanPham()
        {
            return lspDAL.LoadLoaiSanPham();
        }

        //Xây dựng nghiệp vụ thêm LoaiSanPham
        public bool ThemLoaiSanPham(LoaiSanPham_DTO lspDTO)
        {
            bool ketQua = lspDAL.ThemLoaiSanPham(lspDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ sửa LoaiSanPham
        public bool SuaLoaiSanPham(LoaiSanPham_DTO lspDTO)
        {
            bool ketQua = lspDAL.SuaLoaiSanPham(lspDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ xoá LoaiSanPham
        public bool XoaLoaiSanPham(LoaiSanPham_DTO lspDTO)
        {
            bool ketQua = lspDAL.XoaLoaiSanPham(lspDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ tìm kiếm LoaiSanPham
        public DataTable TimLoaiSanPham(string TuKhoa)
        {
            return lspDAL.TimLoaiSanPham(TuKhoa);
        }
    }
}
