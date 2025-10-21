using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLySiLe
{
    public class ChiTietDonHang
    {
        public string MaChiTietDH { get; set; }

        public string MaDonHang { get; set; }

        public string MaSanPham { get; set; }

        public string MaKho { get; set; }

        public int SoLuong { get; set; }

        public decimal? DonGia { get; set; }

        public decimal? GiamGia { get; set; }

        public string TenSanPham { get; set; }   
        public decimal? GiaLe { get; set; }      
        public decimal? GiaSi { get; set; }      
        public int SoLuongTon { get; set; }

        public decimal ThanhTien 
        {
            get { return (decimal)((DonGia.GetValueOrDefault() * SoLuong) - GiamGia.GetValueOrDefault()); }
        }
    }
}
