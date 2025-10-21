using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLySiLe
{
    public class PhieuGiaoDichKho
    {
        public string MaPhieuGiaoDich { get; set; }

        public string MaKho { get; set; }

        public string MaNhanVien { get; set; }

        public string MaKhachHang { get; set; }

        public string MaNCC { get; set; }

        public string LoaiGiaoDich { get; set; } 

        public string MaKhuyenMai { get; set; }

        public DateTime NgayGiaoDich { get; set; }

        public string GhiChu { get; set; }

        public bool TrangThai { get; set; }

        public decimal TongTien { get; set; }
    }
}
