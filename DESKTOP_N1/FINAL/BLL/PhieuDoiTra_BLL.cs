using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;
using System.Data;
namespace BLL
{

    public class PhieuDoiTra_BLL
    {
        //Tạo đối tượng pdtDAL từ class PhieuDoiTra_DAL ở tầng DAL
        PhieuDoiTra_DAL pdtDAL = new PhieuDoiTra_DAL();
        public List<PhieuDoiTra_DTO> LoadPhieuDoiTra()
        {
            return pdtDAL.LoadPhieuDoiTra();
        }
        public bool ThemPhieuDoiTra(PhieuDoiTra_DTO pdt)
        {
            return pdtDAL.ThemPhieuDoiTra(pdt);
        }
        public bool SuaPhieuDoiTra(PhieuDoiTra_DTO pdt)
        {
            return pdtDAL.SuaPhieuDoiTra(pdt);
        }
        public bool XoaPhieuDoiTra(PhieuDoiTra_DTO pdt)
        {
            return pdtDAL.XoaPhieuDoiTra(pdt);
        }
        public DataTable TimPhieuDoiTra(string TuKhoa)
        {
            return pdtDAL.TimPhieuDoiTra(TuKhoa);
        }

        public DataTable InPhieuDoiTra(string MaPDT)
        {
            return pdtDAL.InPhieuDoiTra(MaPDT);
        }
    }
}