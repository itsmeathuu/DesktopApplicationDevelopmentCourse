using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class PhieuDoiTra_DTO
    {
        public string MaPDT { get; set; }
        public DateTime NgLap { get; set; }
        public int SoLuongDoi { get; set; }
        public decimal TongTien { get; set; }
        public string MaSP { get; set; }
        public string MaHD { get; set; }
        public string MaNV { get; set; }
        public string LyDoDoiTra { get; set; }
        public string YeuCauDoiTra { get; set; }
    }
}
