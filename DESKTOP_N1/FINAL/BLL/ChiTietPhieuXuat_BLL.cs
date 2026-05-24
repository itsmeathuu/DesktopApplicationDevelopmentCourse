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
    public class ChiTietPhieuXuat_BLL
    {
        ChiTietPhieuXuat_DAL dAlChiTietPX = new ChiTietPhieuXuat_DAL();
        public DataTable SelectChiTietPX()
        {
            DataTable dt = dAlChiTietPX.SelectChiTietPX();
            return dt;
        }
        public static void InsertChiTietPX(ChiTietPhieuXuat_DTO ctpx)
        {
            ChiTietPhieuXuat_DAL.InsertChiTietPX(ctpx);
        }

        public static void DeleteChiTietPX(string maxuat)
        {
            ChiTietPhieuXuat_DAL.DeleteChiTietPX(maxuat);
        }

        public DataTable TimChiTietPX(string maxuat)
        {
            return dAlChiTietPX.TimChiTietPX(maxuat);
        }
        public bool UpdateChiTietPX(ChiTietPhieuXuat_DTO ctpx)
        {
            bool ketQua = dAlChiTietPX.UpdateChiTietPX(ctpx);
            return ketQua;
        }
    }
}
