using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLySiLe
{
    public class NhanVien
    {
        public string MaNhanVien { get; set; } // PRIMARY KEY, NVARCHAR(6)
        public string HoTen { get; set; } // NVARCHAR(100), NOT NULL
        public string SoDienThoai { get; set; } // VARCHAR(10), NOT NULL, UNIQUE
        public string MatKhau { get; set; } // NVARCHAR(255), NOT NULL
        public bool GioiTinh { get; set; } // BIT, NOT NULL
        public bool VaiTro { get; set; } // BIT, NOT NULL
        public bool TrangThai { get; set; } // BIT, NOT NULL, DEFAULT 1

        public string Email { get; set; } // NVARCHAR(100), NOT NULL, UNIQUE

        // Thuộc tính hiển thị TrangThai dưới dạng text
        public string TrangThaiText => TrangThai ? "Hoạt động" : "Ngừng hoạt động";

        // Thuộc tính mới hiển thị VaiTro dưới dạng text
        public string VaiTroText => VaiTro ? "Quản lý" : "Nhân viên";


        // hiển thị giới tính dưới dạng text

        public string GioiTinhText => GioiTinh ? "Nam" : "Nữ";


    }
}
