using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLySiLe
{
    public class DonHang
    {
        public string MaDonHang { get; set; }

        public string MaKhachHang { get; set; }

        public string MaKhuyenMai { get; set; }

        public string MaNhanVien { get; set; }

        public string MaKho { get; set; }

        public DateTime NgayTao { get; set; }

        public bool TrangThai { get; set; }



        public decimal TongTien { get; set; }
    }
}
