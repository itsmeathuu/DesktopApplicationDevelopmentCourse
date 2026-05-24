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
    public class PhieuXuat_BLL
    {
        PhieuXuat_DAL dAlPhieuXuat = new PhieuXuat_DAL();
        public DataTable SelectPhieuXuat()
        {
            DataTable dt = dAlPhieuXuat.SelectPhieuXuat();
            return dt;
        }
        public static void InsertPhieuXuat(PhieuXuat_DTO px)
        {
            PhieuXuat_DAL.InsertPhieuXuat(px);
        }
        public static void DeletePhieuXuat(string maxuat)
        {
            PhieuXuat_DAL.DeletePhieuXuat(maxuat);
        }
        public DataTable TimPhieuXuat(string maxuat)
        {
            return dAlPhieuXuat.TimPhieuXuat(maxuat);
        }
        public bool UpdatePhieuXuat(PhieuXuat_DTO px)
        {
            bool ketQua = dAlPhieuXuat.UpdatePhieuXuat(px);
            return ketQua;
        }
    }
}
