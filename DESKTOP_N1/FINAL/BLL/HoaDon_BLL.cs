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
    public class HoaDon_BLL
    {
        //Tạo đối tượng hdDAL từ class HoaDon_DAL ở tầng DAL
        HoaDon_DAL hdDAL = new HoaDon_DAL();

        //Xây dựng nghiệp vụ Load HoaDon
        public List<HoaDon_DTO> LoadHoaDon()
        {
            return hdDAL.LoadHoaDon();
        }

        //Xây dựng nghiệp vụ thêm HoaDon
        public bool ThemHoaDon(HoaDon_DTO hdDTO)
        {
            bool ketQua = hdDAL.ThemHoaDon(hdDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ sửa HoaDon
        public bool SuaHoaDon(HoaDon_DTO hdDTO)
        {
            bool ketQua = hdDAL.SuaHoaDon(hdDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ xoá HoaDon
        public bool XoaHoaDon(HoaDon_DTO hdDTO)
        {
            bool ketQua = hdDAL.XoaHoaDon(hdDTO);
            return ketQua;
        }

        //Xây dựng nghiệp vụ tìm kiếm HoaDon
        public DataTable TimHoaDon(string TuKhoa)
        {
            return hdDAL.TimHoaDon(TuKhoa);
        }

        //Tính tổng bill
        public decimal TinhTong(string key)
        {
            return hdDAL.TinhTong(key);
        }
    }
}
