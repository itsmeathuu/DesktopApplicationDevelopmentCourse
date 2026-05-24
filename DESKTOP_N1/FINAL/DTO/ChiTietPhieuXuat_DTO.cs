using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChiTietPhieuXuat_DTO
    {
        private string _MaXuat;
        private string _MaSP;
        private string _GhiChu;
        private int _SoLuongXuat;
        private decimal _DonGiaXuat;
        private decimal _TongXuat;

        public ChiTietPhieuXuat_DTO(string maXuat, string maSP, string ghiChu, int soLuongXuat, decimal donGiaXuat, decimal tongXuat)
        {
            _MaXuat = maXuat;
            _MaSP = maSP;
            _GhiChu = ghiChu;
            _SoLuongXuat = soLuongXuat;
            _DonGiaXuat = donGiaXuat;
            _TongXuat = tongXuat;
        }

        public string MaXuat { get => _MaXuat; set => _MaXuat = value; }
        public string MaSP { get => _MaSP; set => _MaSP = value; }
        public string GhiChu { get => _GhiChu; set => _GhiChu = value; }
        public int SoLuongXuat { get => _SoLuongXuat; set => _SoLuongXuat = value; }
        public decimal DonGiaXuat { get => _DonGiaXuat; set => _DonGiaXuat = value; }
        public decimal TongXuat { get => _TongXuat; set => _TongXuat = value; }
    }
}
