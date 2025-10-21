using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QuanLySiLe
{
    public class ChuongTrinhKhuyenMai
    {
        public string MaKhuyenMai { get; set; }

        public string TenChuongTrinh { get; set; }

        public string MoTa { get; set; }

        public DateTime NgayBatDau { get; set; }

        public DateTime NgayKetThuc { get; set; }

        public decimal? PhanTramGiam { get; set; }

        public decimal? GiaTriGiamToiDa { get; set; }

        public string DieuKienApDung { get; set; }

        public bool TrangThai { get; set; }
    }
}
