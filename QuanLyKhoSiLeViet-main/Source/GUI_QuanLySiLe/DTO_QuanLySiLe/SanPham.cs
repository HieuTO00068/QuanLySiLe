using System;

namespace DTO_QuanLySiLe
{
    public class SanPham
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string MaLoaiSP { get; set; }
        public string TenLoai { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        public decimal GiaSi { get; set; }
        public decimal GiaLe { get; set; }
        public string DonVi { get; set; }
        public bool TrangThai { get; set; }

        public string MaNCC { get; set; }

        public int SoLuongTon { get; set; }

        public string TrangThaiText => TrangThai ? "Đang kinh doanh" : "Ngừng kinh doanh";
    }
}