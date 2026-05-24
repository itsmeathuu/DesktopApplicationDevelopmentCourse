using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DataProvider
    {
        //Phương thức dùng để mở kết nối đến CSDL
        public static SqlConnection KetNoi()
        {
            
            string sChuoiKetNoi = @"Data Source=ADMIN-PC\MSSV;Initial Catalog=QLBH_NHOM1;Integrated Security=True";
            
            SqlConnection conn = new SqlConnection(sChuoiKetNoi);
            return conn;
        }

        //Phương thức truy vấn đến CSDL trả về dataTable 
        public DataTable TruyVanDataTable(string sChuoiTruyVan)
        {
            SqlConnection conn = KetNoi();
            conn.Open();
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sChuoiTruyVan, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                da.Dispose();
                conn.Close();
                return dt;
            }
            catch (Exception e)
            {
                conn.Close();
                return null;
            }
        }

        //Phương thức thực hiện các câu lệnh kiểm tra Insert, Update, Delete
        public bool TruyVanExecuteNonQuery(string sChuoiTruyVan)
        {
            SqlConnection conn = KetNoi();
            conn.Open();
            try
            {
                SqlCommand cmd = new SqlCommand(sChuoiTruyVan, conn);
                int iCMD = cmd.ExecuteNonQuery();
                conn.Close();
                if (iCMD > 0)
                {
                    return true;//Truy vấn thành công
                }
                else
                {
                    return false;//Truy vấn thất bại
                }
            }
            catch (Exception e)
            {
                conn.Close();
                return false;
            }
        }
    }
}