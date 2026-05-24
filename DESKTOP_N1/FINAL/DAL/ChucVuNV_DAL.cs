using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ChucVuNV_DAL : DataProvider
    {
        public DataTable LoadChucVu()
        {
            string sChuoiTruyVan = "SELECT * FROM CHUC_VU";
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}