using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietPhieuNhap_DTO
    {
        private string _MaNhap;
        private string _MaSP;
        private int _SoLuongNhap;
        private decimal _DonGiaNhap;
        private decimal _TongNhap;

        public ChiTietPhieuNhap_DTO(string maNhap, string maSP, int soLuongNhap, decimal donGiaNhap, decimal tongNhap)
        {
            _MaNhap = maNhap;
            _MaSP = maSP;
            _SoLuongNhap = soLuongNhap;
            _DonGiaNhap = donGiaNhap;
            _TongNhap = tongNhap;
        }

        public string MaNhap { get => _MaNhap; set => _MaNhap = value; }
        public string MaSP { get => _MaSP; set => _MaSP = value; }
        public int SoLuongNhap { get => _SoLuongNhap; set => _SoLuongNhap = value; }
        public decimal DonGiaNhap { get => _DonGiaNhap; set => _DonGiaNhap = value; }
        public decimal TongNhap { get => _TongNhap; set => _TongNhap = value; }
    }
}
