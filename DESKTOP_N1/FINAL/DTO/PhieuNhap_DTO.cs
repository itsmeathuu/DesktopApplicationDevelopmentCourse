using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PhieuNhap_DTO
    {
        private string _MaNhap;
        private string _NhaCungCap;
        private DateTime _NgayNhap;
        private decimal _TongGiaTriNhap;


        public PhieuNhap_DTO(string maNhap, string nhaCungCap, DateTime ngayNhap, decimal tongGiaTriNhap)
        {
            _MaNhap = maNhap;
            _NhaCungCap = nhaCungCap;
            _NgayNhap = ngayNhap;
            _TongGiaTriNhap = tongGiaTriNhap;
        }

        public string MaNhap { get => _MaNhap; set => _MaNhap = value; }
        public string NhaCungCap { get => _NhaCungCap; set => _NhaCungCap = value; }
        public DateTime NgayNhap { get => _NgayNhap; set => _NgayNhap = value; }
        public decimal TongGiaTriNhap { get => _TongGiaTriNhap; set => _TongGiaTriNhap = value; }
    }
}