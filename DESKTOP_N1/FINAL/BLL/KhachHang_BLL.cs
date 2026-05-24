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
    public class KhachHang_BLL
    {
        //Tạo đối tượng khDAL từ class KhachHang_DAL ở tầng DAL
        KhachHang_DAL khDAL = new KhachHang_DAL();

        //Xây dựng nghiệp vụ Load KhachHang
        public DataTable LoadKhachHang()
        {
            return khDAL.LoadKhachHang();
        }

        //Xây dựng nghiệp vụ thêm KhachHang
        public bool ThemKhachHang(KhachHang_DTO khDTO)
        {
            bool ketQua = khDAL.ThemKhachHang(khDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ sửa KhachHang
        public bool SuaKhachHang(KhachHang_DTO khDTO)
        {
            bool ketQua = khDAL.SuaKhachHang(khDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ xoá KhachHang
        public bool XoaKhachHang(KhachHang_DTO khDTO)
        {
            bool ketQua = khDAL.XoaKhachHang(khDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ tìm kiếm KhachHang
        public DataTable TimKhachHang(string TuKhoa)
        {
            return khDAL.TimKhachHang(TuKhoa);
        }
    }
}
