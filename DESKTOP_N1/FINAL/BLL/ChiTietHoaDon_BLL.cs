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
    public class ChiTietHoaDon_BLL
    {
        //Tạo đối tượng cthdDAL từ class ChiTietHoaDon_DAL ở tầng DAL
        ChiTietHoaDon_DAL cthdDAL = new ChiTietHoaDon_DAL();

        //Xây dựng nghiệp vụ Load ChiTietHoaDon
        public List<ChiTietHoaDon_DTO> LoadChiTietHoaDon()
        {
            return cthdDAL.LoadChiTietHoaDon();
        }

        //Xây dựng nghiệp vụ thêm ChiTietHoaDon
        public bool ThemChiTietHoaDon(ChiTietHoaDon_DTO cthdDTO)
        {
            bool ketQua = cthdDAL.ThemChiTietHoaDon(cthdDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ sửa ChiTietHoaDon
        public bool SuaChiTietHoaDon(ChiTietHoaDon_DTO cthdDTO)
        {
            bool ketQua = cthdDAL.SuaChiTietHoaDon(cthdDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ xoá ChiTietHoaDon
        public bool XoaChiTietHoaDon(ChiTietHoaDon_DTO cthdDTO)
        {
            bool ketQua = cthdDAL.XoaChiTietHoaDon(cthdDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ tìm kiếm ChiTietHoaDon
        public DataTable TimChiTietHoaDon(string TuKhoa)
        {
            return cthdDAL.TimChiTietHoaDon(TuKhoa);
        }

        //Xây dựng nghiệp vụ InHoaDon
        public DataTable InHoaDon(string MaHD)
        {
            return cthdDAL.InHoaDon(MaHD);
        }
    }
}
