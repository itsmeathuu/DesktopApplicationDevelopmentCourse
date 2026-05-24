using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PhieuXuat_DTO
    {
        private string _MaXuat;
        private DateTime _NgayXuat;
        private decimal _TongGiaTriXuat;

        public PhieuXuat_DTO(string maXuat, DateTime ngayXuat, decimal tongGiaTriXuat)
        {
            _MaXuat = maXuat;
            _NgayXuat = ngayXuat;
            _TongGiaTriXuat = tongGiaTriXuat;
        }

        public string MaXuat { get => _MaXuat; set => _MaXuat = value; }
        public DateTime NgayXuat { get => _NgayXuat; set => _NgayXuat = value; }
        public decimal TongGiaTriXuat { get => _TongGiaTriXuat; set => _TongGiaTriXuat = value; }
    }
}
