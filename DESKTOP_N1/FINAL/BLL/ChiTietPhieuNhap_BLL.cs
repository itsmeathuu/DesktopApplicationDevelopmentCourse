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
    public class ChiTietPhieuNhap_BLL
    {
        ChiTietPhieuNhap_DAL dAlChiTietPN = new ChiTietPhieuNhap_DAL();
        public DataTable SelectChiTietPN()
        {
            DataTable dt = dAlChiTietPN.SelectChiTietPN();
            return dt;
        }
        public static void InsertChiTietPN(ChiTietPhieuNhap_DTO ctpn)
        {
            ChiTietPhieuNhap_DAL.InsertChiTietPN(ctpn);
        }

        public static void DeleteChiTietPN(string manhap1)
        {
            ChiTietPhieuNhap_DAL.DeleteChiTietPN(manhap1);
        }

        public DataTable TimChiTietPN(string manhap)
        {
            return dAlChiTietPN.TimChiTietPN(manhap);
        }
        public bool UpdateChiTietPN(ChiTietPhieuNhap_DTO ctpn)
        {
            bool ketQua = dAlChiTietPN.UpdateChiTietPN(ctpn);
            return ketQua;
        }
    }
}
