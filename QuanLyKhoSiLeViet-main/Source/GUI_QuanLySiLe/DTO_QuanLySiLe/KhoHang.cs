using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLySiLe
{
    public class KhoHang
    {
        public string MaKho { get; set; }

        public string TenKho { get; set; }

        public string DiaChi { get; set; }

        public string MaSanPham {get; set; }

        public int SoLuong { get; set; }

        public DateTime NgayCapNhat { get; set; }

        public bool TrangThai { get; set; } 
    }
}
