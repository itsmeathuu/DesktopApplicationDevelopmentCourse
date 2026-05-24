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
    public class PhieuNhap_DAL : DataProvider
    {
        public DataTable SelectPhieuNhap()
        {
            SqlConnection conn = DataProvider.KetNoi();
            SqlCommand cmd = new SqlCommand("sp_GetAllPhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            da.Dispose();

            return dt;
        }
        public static void InsertPhieuNhap(PhieuNhap_DTO pn)
        {

            SqlConnection conn = DataProvider.KetNoi();
            SqlCommand cmd = new SqlCommand("sp_InsertPhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@maNhap", SqlDbType.Char, 10);
            cmd.Parameters.Add("@nhaCungCap", SqlDbType.VarChar, 20);
            cmd.Parameters.Add("@ngayNhap", SqlDbType.Date);
            cmd.Parameters.Add("@tongGiaTriNhap", SqlDbType.Decimal);
            cmd.Parameters["@maNhap"].Value = pn.MaNhap;
            cmd.Parameters["@nhaCungCap"].Value = pn.NhaCungCap;
            cmd.Parameters["@ngayNhap"].Value = pn.NgayNhap;
            cmd.Parameters["@tongGiaTriNhap"].Value = pn.TongGiaTriNhap;
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public bool UpdatePhieuNhap(PhieuNhap_DTO pn)
        {

            SqlConnection conn = DataProvider.KetNoi();
            SqlCommand cmd = new SqlCommand("sp_UpdatePhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@maNhap", SqlDbType.Char, 10);
            cmd.Parameters.Add("@nhaCungCap", SqlDbType.VarChar, 20);
            cmd.Parameters.Add("@ngayNhap", SqlDbType.Date);
            cmd.Parameters.Add("@tongGiaTriNhap", SqlDbType.Decimal);
            cmd.Parameters["@maNhap"].Value = pn.MaNhap;
            cmd.Parameters["@nhaCungCap"].Value = pn.NhaCungCap;
            cmd.Parameters["@ngayNhap"].Value = pn.NgayNhap;
            cmd.Parameters["@tongGiaTriNhap"].Value = pn.TongGiaTriNhap;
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

        public static void DeletePhieuNhap(string manhap)
        {
            SqlConnection conn = DataProvider.KetNoi();
            SqlCommand cmd = new SqlCommand("sp_DeletePhieuNhap", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@maNhap", SqlDbType.Char, 10);
            cmd.Parameters["@maNhap"].Value = manhap;
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

        }
        public DataTable TimPhieuNhap(string manhap)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM PHIEU_NHAP WHERE MaNhap LIKE '%{0}%'", manhap);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}
