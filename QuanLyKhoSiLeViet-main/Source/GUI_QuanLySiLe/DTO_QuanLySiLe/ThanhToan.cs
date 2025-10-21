using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLySiLe
{
    public class ThanhToan
    {
        public string MaThanhToan { get; set; }

        public string MaDonHang { get; set; }

        public string PhuongThucThanhToan { get; set; }

        public decimal SoTienThanhToan { get; set; }

        public DateTime NgayThanhToan { get; set; }

        public string GhiChu { get; set; }

        public bool TrangThai { get; set; } 
    }
}
