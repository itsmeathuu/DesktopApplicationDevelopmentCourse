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
    public class ChiTietPhieuXuat_DAL : DataProvider
    {
        public DataTable SelectChiTietPX()
        {
            SqlConnection conn = DataProvider.KetNoi();
            //conn.Open();
            SqlDataAdapter da = new SqlDataAdapter(" select * from CHI_TIET_PHIEU_XUAT", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            da.Dispose();
            return dt;
        }
        public bool UpdateChiTietPX(ChiTietPhieuXuat_DTO ctpx)
        {

            SqlConnection conn = DataProvider.KetNoi();
            conn.Close();
            SqlCommand cmdct = new SqlCommand("sp_UpdateChiTietPX", conn);
            cmdct.CommandType = CommandType.StoredProcedure;
            cmdct.Parameters.Add("@maXuat", SqlDbType.Char, 10);
            cmdct.Parameters.Add("@maSP", SqlDbType.Char, 10);
            cmdct.Parameters.Add("@ghiChu", SqlDbType.NVarChar, 50);
            cmdct.Parameters.Add("@soLuongXuat", SqlDbType.Int);
            cmdct.Parameters.Add("@donGiaXuat", SqlDbType.Decimal);
            cmdct.Parameters.Add("@tongXuat", SqlDbType.Decimal);
            cmdct.Parameters["@maXuat"].Value = ctpx.MaXuat;
            cmdct.Parameters["@maSP"].Value = ctpx.MaSP;
            cmdct.Parameters["@ghiChu"].Value = ctpx.GhiChu;
            cmdct.Parameters["@soLuongXuat"].Value = ctpx.SoLuongXuat;
            cmdct.Parameters["@donGiaXuat"].Value = ctpx.DonGiaXuat;
            cmdct.Parameters["@tongXuat"].Value = ctpx.TongXuat;
            conn.Open();
            int iCMD = cmdct.ExecuteNonQuery();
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
        public static void DeleteChiTietPX(string maxuat)
        {

            SqlConnection conn = DataProvider.KetNoi();
            conn.Close();
            SqlCommand cmdct = new SqlCommand("sp_DeleteCTPX", conn);
            cmdct.CommandType = CommandType.StoredProcedure;
            cmdct.Parameters.Add("@maXuat", SqlDbType.Char, 10);
            cmdct.Parameters["@maXuat"].Value = maxuat;

            conn.Open();
            cmdct.ExecuteNonQuery();
            conn.Close();

        }
        public static void InsertChiTietPX(ChiTietPhieuXuat_DTO ctpx)
        {

            SqlConnection conn = DataProvider.KetNoi();
            conn.Close();
            SqlCommand cmdct = new SqlCommand("insert into CHI_TIET_PHIEU_XUAT(MaXuat,MaSP,GhiChu, SoLuongXuat, DonGiaXuat, TongXuat) values (@maXuat, @maSP,@ghiChu, @soLuongXuat, @donGiaXuat, @tongXuat)", conn);
            cmdct.Parameters.AddWithValue("@maXuat", ctpx.MaXuat);
            cmdct.Parameters.AddWithValue("@maSP", ctpx.MaSP);
            cmdct.Parameters.AddWithValue("@ghiChu", ctpx.GhiChu);
            cmdct.Parameters.AddWithValue("@soLuongXuat", ctpx.SoLuongXuat);
            cmdct.Parameters.AddWithValue("@donGiaXuat", ctpx.DonGiaXuat);
            cmdct.Parameters.AddWithValue("@tongXuat", ctpx.TongXuat);
            conn.Open();
            cmdct.ExecuteNonQuery();
            conn.Close();

        }
        public DataTable TimChiTietPX(string maxuat)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM CHI_TIET_PHIEU_XUAT WHERE MaXuat LIKE '%{0}%'", maxuat);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }
    }
}
