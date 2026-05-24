using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class PhieuXuat_DAL : DataProvider
    {
        public DataTable SelectPhieuXuat()
        {
            SqlConnection conn = DataProvider.KetNoi();
            SqlCommand cmd = new SqlCommand("sp_GetAllPhieuXuat", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            da.Dispose();

            return dt;
        }
        public static void InsertPhieuXuat(PhieuXuat_DTO px)
        {

            SqlConnection conn = DataProvider.KetNoi();
            SqlCommand cmd = new SqlCommand("sp_InsertPhieuXuat", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@maXuat", SqlDbType.Char, 10);
            cmd.Parameters.Add("@ngayXuat", SqlDbType.Date);
            cmd.Parameters.Add("@tongGiaTriXuat", SqlDbType.Decimal);
            cmd.Parameters["@maXuat"].Value = px.MaXuat;
            cmd.Parameters["@ngayXuat"].Value = px.NgayXuat;
            cmd.Parameters["@tongGiaTriXuat"].Value = px.TongGiaTriXuat;
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public bool UpdatePhieuXuat(PhieuXuat_DTO px)
        {

            SqlConnection conn = DataProvider.KetNoi();
            SqlCommand cmd = new SqlCommand("sp_UpdatePhieuXuat", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@maXuat", SqlDbType.Char, 10);
            cmd.Parameters.Add("@ngayXuat", SqlDbType.Date);
            cmd.Parameters.Add("@tongGiaTriXuat", SqlDbType.Decimal);
            cmd.Parameters["@maXuat"].Value = px.MaXuat;
            cmd.Parameters["@ngayXuat"].Value = px.NgayXuat;
            cmd.Parameters["@tongGiaTriXuat"].Value = px.TongGiaTriXuat;
            conn.Open();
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
        public static void DeletePhieuXuat(string maxuat)
        {

            SqlConnection conn = DataProvider.KetNoi();
            //conn.Close();
            SqlCommand cmd = new SqlCommand("sp_DeletePhieuXuat", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@maXuat", SqlDbType.Char, 10);
            cmd.Parameters["@maXuat"].Value = maxuat;

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

        }
        public DataTable TimPhieuXuat(string maxuat)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM PHIEU_XUAT WHERE MaXuat LIKE '%{0}%'", maxuat);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}

