using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QuanLySiLe
{
    public class BUSKhoHang
    {
        private DALKhoHang _dalKhoHang = new DALKhoHang();

        public List<KhoHang> GetAllKhoHang()
        {
            try
            {
                return _dalKhoHang.SelectAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách kho hàng: " + ex.Message);
            }
        }

        public string GenerateMaKhoHang()
        {
            try
            {
                return _dalKhoHang.generateMaKhoHang();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã kho hàng: " + ex.Message);
            }
        }

        public string InsertKhoHang(KhoHang khoHang)
        {
            try
            {
                if (string.IsNullOrEmpty(khoHang.MaKho))
                {
                    // Nếu MaKho chưa được gán, tạo tự động
                    khoHang.MaKho = _dalKhoHang.generateMaKhoHang();
                    // Kiểm tra lại nếu mã vẫn rỗng sau khi tạo
                    if (string.IsNullOrEmpty(khoHang.MaKho))
                    {
                        return "Không thể tạo mã kho hàng tự động. Vui lòng thử lại.";
                    }
                }
                // Gọi phương thức insertKH và trả về kết quả trực tiếp từ DAL
                return _dalKhoHang.insertKH(khoHang);
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu cần
                Console.WriteLine($"Lỗi BUS khi thêm kho hàng: {ex.Message}");
                // Ném lỗi với thông báo chung hơn hoặc chi tiết hơn tùy ý
                throw new Exception("Lỗi khi thêm kho hàng: " + ex.Message);
            }
        }

        public string UpdateKhoHang(KhoHang khoHang)
        {
            try
            {
                if (string.IsNullOrEmpty(khoHang.MaKho))
                {
                    return "Mã kho không hợp lệ.";
                }

                // Sửa lỗi: Lấy kết quả trả về từ DAL và kiểm tra
                string result = _dalKhoHang.updateKH(khoHang);

                // Trả về kết quả trực tiếp từ DAL
                return result;
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu cần
                Console.WriteLine($"Lỗi BUS khi cập nhật kho hàng: {ex.Message}");
                // Ném lỗi với thông báo chi tiết hơn
                return "Lỗi khi cập nhật kho hàng: " + ex.Message;
            }
        }

        public List<KhoHang> Search(string keyword)
        {
            try
            {
                return _dalKhoHang.Search(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm kho hàng: " + ex.Message);
            }
        }

        public string DeleteKhoHang(string maKho)
        {
            try
            {
                if (string.IsNullOrEmpty(maKho))
                {
                    return "Mã kho không hợp lệ.";
                }
                _dalKhoHang.deleteKH(maKho);
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa kho hàng: " + ex.Message);
            }
        }

        public KhoHang GetById(string maKH)
        {
            try
            {
                return _dalKhoHang.GetById(maKH);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy kho hàng theo mã: " + ex.Message);
            }
        }
    }
}
