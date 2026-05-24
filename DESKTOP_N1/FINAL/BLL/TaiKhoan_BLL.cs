using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TaiKhoan_BLL
    {
        //Tạo đối tượng khDAL từ class TaiKhoan_DAL ở tầng DAL
        TaiKhoan_DAL tkDAL = new TaiKhoan_DAL();

        //Xây dựng nghiệp vụ Load TaiKhoan
        public DataTable LoadTaiKhoan()
        {
            return tkDAL.LoadTaiKhoan();
        }

        //Xây dựng nghiệp vụ thêm TaiKhoan
        public bool ThemTaiKhoan(TaiKhoan_DTO tkDTO)
        {
            bool ketQua = tkDAL.ThemTaiKhoan(tkDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ sửa TaiKhoan
        public bool SuaTaiKhoan(TaiKhoan_DTO tkDTO)
        {
            bool ketQua = tkDAL.SuaTaiKhoan(tkDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ xoá TaiKhoan
        public bool XoaTaiKhoan(TaiKhoan_DTO tkDTO)
        {
            bool ketQua = tkDAL.XoaTaiKhoan(tkDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ tìm TaiKhoan
        public DataTable TimTaiKhoan(string TuKhoa)
        {
            return tkDAL.TimTaiKhoan(TuKhoa);
        }

        //Xây dựng nghiệp vụ kiểm tra đăng nhập
        public DataTable DangNhap(string TaiKhoan, string MatKhau)
        {
            return tkDAL.DangNhap(TaiKhoan, MatKhau);
        }

    }

}
