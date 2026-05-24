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
    public class PhieuNhap_BLL
    {
        PhieuNhap_DAL dAlPhieuNhap = new PhieuNhap_DAL();
        public DataTable SelectPhieuNhap()
        {
            DataTable dt = dAlPhieuNhap.SelectPhieuNhap();
            return dt;
        }
        public static void InsertPhieuNhap(PhieuNhap_DTO pn)
        {
            PhieuNhap_DAL.InsertPhieuNhap(pn);
        }

        public static void DeletePhieuNhap(string manhap)
        {
            PhieuNhap_DAL.DeletePhieuNhap(manhap);
        }
        public DataTable TimPhieuNhap(string manhap)
        {
            return dAlPhieuNhap.TimPhieuNhap(manhap);
        }
        public bool UpdatePhieuNhap(PhieuNhap_DTO pn)
        {
            bool ketQua = dAlPhieuNhap.UpdatePhieuNhap(pn);
            return ketQua;
        }
    }
}
