using System;

namespace DTO_QuanLySiLe
{
    public class KhachHang
    {
       
        public string MaKhachHang { get; set; }

        
        public string TenKhachHang { get; set; }

       
        public string LoaiKhachHang { get; set; }

       
        public string SoDienThoai { get; set; }

     
        public string Email { get; set; }

        
        public string DiaChi { get; set; }

        public bool TrangThai { get; set; }


        public string LoaiKhachHangText => LoaiKhachHang == "Sỉ" ? "Khách sỉ" : "Khách lẻ";
    }
}