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
    public class ChiTietPhieuNhap_DAL : DataProvider
    {
        public DataTable SelectChiTietPN()
        {

            SqlConnection conn = DataProvider.KetNoi();
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter(" select * from CHI_TIET_PHIEU_NHAP", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            da.Dispose();
            return dt;
        }

        public bool UpdateChiTietPN(ChiTietPhieuNhap_DTO ctpn)
        {

            SqlConnection conn = DataProvider.KetNoi();
            //conn.Close();
            SqlCommand cmdct = new SqlCommand("sp_UpdateChiTietPN", conn);
            cmdct.CommandType = CommandType.StoredProcedure;
            cmdct.Parameters.Add("@maNhap", SqlDbType.Char, 10);
            cmdct.Parameters.Add("@maSP", SqlDbType.Char, 10);
            cmdct.Parameters.Add("@soLuongNhap", SqlDbType.Int);
            cmdct.Parameters.Add("@donGiaNhap", SqlDbType.Decimal);
            cmdct.Parameters.Add("@tongNhap", SqlDbType.Decimal);
            cmdct.Parameters["@maNhap"].Value = ctpn.MaNhap;
            cmdct.Parameters["@maSP"].Value = ctpn.MaSP;
            cmdct.Parameters["@soLuongNhap"].Value = ctpn.SoLuongNhap;
            cmdct.Parameters["@donGiaNhap"].Value = ctpn.DonGiaNhap;
            cmdct.Parameters["@tongNhap"].Value = ctpn.TongNhap;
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
        public static void DeleteChiTietPN(string manhap)
        {

            SqlConnection conn = DataProvider.KetNoi();
            //conn.Close();
            SqlCommand cmdct = new SqlCommand("sp_DeleteCTPN", conn);
            cmdct.CommandType = CommandType.StoredProcedure;
            cmdct.Parameters.Add("@maNhap", SqlDbType.Char, 10);
            cmdct.Parameters["@maNhap"].Value = manhap;

            conn.Open();
            cmdct.ExecuteNonQuery();
            conn.Close();

        }
        public static void InsertChiTietPN(ChiTietPhieuNhap_DTO ctpn)
        {

            SqlConnection conn = DataProvider.KetNoi();
            //conn.Close();
            SqlCommand cmd = new SqlCommand("insert into CHI_TIET_PHIEU_NHAP(MaNhap,MaSP, SoLuongNhap, DonGiaNhap, TongNhap) values (@maNhap, @maSP, @soLuongNhap, @donGiaNhap, @tongNhap)", conn);
            cmd.Parameters.AddWithValue("@maNhap", ctpn.MaNhap);
            cmd.Parameters.AddWithValue("@maSP", ctpn.MaSP);
            cmd.Parameters.AddWithValue("@soLuongNhap", ctpn.SoLuongNhap);
            cmd.Parameters.AddWithValue("@donGiaNhap", ctpn.DonGiaNhap);
            cmd.Parameters.AddWithValue("@tongNhap", ctpn.TongNhap);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

        }
        public DataTable TimChiTietPN(string manhap)
        {
            string sChuoiTruyVan = string.Format("SELECT * FROM CHI_TIET_PHIEU_NHAP WHERE MaNhap LIKE '%{0}%'", manhap);
            DataTable dt = new DataTable();
            dt = TruyVanDataTable(sChuoiTruyVan);
            return dt;
        }

    }
}
