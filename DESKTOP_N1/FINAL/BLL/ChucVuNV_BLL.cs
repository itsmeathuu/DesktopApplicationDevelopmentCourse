using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{

    public class ChucVuNV_BLL
    {
        ChucVuNV_DAL cvDAL = new ChucVuNV_DAL();
        //Xây dựng nghiệp vụ Load 
        public DataTable LoadChucVu()
        {
            return cvDAL.LoadChucVu();
        }
    }
}