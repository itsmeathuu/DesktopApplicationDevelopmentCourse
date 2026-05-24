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
    public class NhanVien_BLL
    {
        //Tạo đối tượng nvDAL từ class NhanVien_DAL ở tầng DAL
        NhanVien_DAL nvDAL = new NhanVien_DAL();
        public List<NhanVien_DTO> LoadNhanVien()
        {
            return nvDAL.LoadNhanVien();
        }
        public bool ThemNhanVien(NhanVien_DTO nv)
        {
            return nvDAL.ThemNhanVien(nv);
        }
        public bool KiemTraTonTaiMaNV(NhanVien_DTO nv)
        {
            // Gọi phương thức trong lớp DAL (Data Access Layer) để kiểm tra mã nhân viên
            return nvDAL.KiemTraTonTaiMaNV(nv);
        }

        public bool SuaNhanVien(NhanVien_DTO nv)
        {
            return nvDAL.SuaNhanVien(nv);
        }
        public bool XoaNhanVien(NhanVien_DTO nv)
        {
            return nvDAL.XoaNhanVien(nv);
        }
        public DataTable TimNhanVien(string TuKhoa)
        {
            return nvDAL.TimNhanVien(TuKhoa);
        }


    }
}