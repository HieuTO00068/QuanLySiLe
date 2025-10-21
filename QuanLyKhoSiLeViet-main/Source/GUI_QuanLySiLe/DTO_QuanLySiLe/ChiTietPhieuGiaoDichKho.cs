using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLySiLe
{
    public class ChiTietPhieuGiaoDichKho
    {
        public string MaChiTietGiaoDich { get; set; }

        public string MaPhieuGiaoDich { get; set; }

        public string MaSanPham { get; set; }

        public int SoLuong { get; set; }

        public decimal DonGia { get; set; }

        public decimal GiamGia { get; set; }

        public decimal ThanhTien
        {
            get
            {
                return (DonGia - GiamGia) * SoLuong;
            }
        }
    }
}
