using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QuanLySiLe
{
    public class BUSChiTietDonHang
    {
        private DALChiTietDonHang _dalChiTietDonHang = new DALChiTietDonHang();
        private BUSSanPham _busSanPham = new BUSSanPham();
        // private KhoHang KhoHang = new KhoHang(); // Dòng này không cần thiết nếu bạn không dùng nó

        public List<ChiTietDonHang> GetChiTietByMaDonHang(string maDonHang)
        {
            try
            {
                return _dalChiTietDonHang.selectChiTietByMaPhieu(maDonHang);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi BUS khi lấy chi tiết đơn hàng theo mã: {ex.Message}");
                throw new Exception("Lỗi khi tải chi tiết đơn hàng: " + ex.Message);
            }
        }

        public string GenerateMaChiTietDonHang()
        {
            try
            {
                string maChiTiet = _dalChiTietDonHang.generateMaChiTietDonHang();
                if (string.IsNullOrEmpty(maChiTiet))
                {
                    throw new Exception("Không thể tạo mã chi tiết đơn hàng.");
                }
                return maChiTiet;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã chi tiết đơn hàng: " + ex.Message);
            }
        }

        public string InsertChiTietDonHang(ChiTietDonHang chiTiet)
        {
            try
            {
                // 1. Lấy thông tin sản phẩm để kiểm tra tồn kho (kiểm tra này vẫn cần để ngăn thêm quá số lượng TỒN HIỆN TẠI)
                SanPham sanPham = _busSanPham.GetById(chiTiet.MaSanPham);
                if (sanPham == null)
                {
                    return "Sản phẩm không tồn tại trong hệ thống.";
                }

                // 2. Kiểm tra số lượng hợp lệ
                if (chiTiet.SoLuong <= 0)
                {
                    return "Số lượng phải lớn hơn 0.";
                }

                // 3. Kiểm tra số lượng tồn kho trước khi thêm vào CSDL
                // Nếu bạn thêm vào chi tiết đơn hàng thì số lượng tồn phải đủ.
                // Trigger sẽ tự động giảm sau khi thêm thành công vào ChiTietDonHang.
                if (chiTiet.SoLuong > sanPham.SoLuongTon)
                {
                    return $"Số lượng yêu cầu ({chiTiet.SoLuong}) vượt quá số lượng tồn kho ({sanPham.SoLuongTon}) của sản phẩm '{sanPham.TenSanPham}'.";
                }

                // 4. Tạo mã chi tiết đơn hàng nếu chưa có (nếu bạn không muốn GUI tạo)
                if (string.IsNullOrEmpty(chiTiet.MaChiTietDH))
                {
                    chiTiet.MaChiTietDH = _dalChiTietDonHang.generateMaChiTietDonHang();
                    if (string.IsNullOrEmpty(chiTiet.MaChiTietDH))
                    {
                        return "Không thể tạo mã chi tiết đơn hàng.";
                    }
                }

                // 5. Thực hiện thêm chi tiết đơn hàng vào DAL
                string insertResult = _dalChiTietDonHang.insertChiTiet(chiTiet);

                // KHÔNG CẦN CẬP NHẬT TỒN KHO THỦ CÔNG TẠI ĐÂY NỮA!
                // Trigger trg_ChiTietDonHang_AfterInsert đã xử lý việc này.

                return insertResult; // Trả về chuỗi rỗng nếu thành công, hoặc thông báo lỗi từ DAL
            }
            catch (Exception ex)
            {
                return "Lỗi BUS khi thêm chi tiết đơn hàng: " + ex.Message;
            }
        }

        public string UpdateChiTietDonHang(ChiTietDonHang chiTiet)
        {
            try
            {
                if (string.IsNullOrEmpty(chiTiet.MaChiTietDH))
                {
                    return "Mã chi tiết đơn hàng không hợp lệ để cập nhật.";
                }

                // 1. Lấy chi tiết đơn hàng cũ để so sánh số lượng và kiểm tra tồn kho
                ChiTietDonHang oldChiTiet = _dalChiTietDonHang.GetById(chiTiet.MaChiTietDH);
                if (oldChiTiet == null)
                {
                    return "Không tìm thấy chi tiết đơn hàng để cập nhật.";
                }

                SanPham sanPham = _busSanPham.GetById(chiTiet.MaSanPham);
                if (sanPham == null)
                {
                    return "Sản phẩm không tồn tại trong hệ thống.";
                }

                if (chiTiet.SoLuong <= 0)
                {
                    return "Số lượng phải lớn hơn 0.";
                }

                // Tính toán số lượng cần kiểm tra tồn kho (nếu tăng thêm)
                int soLuongTangThem = chiTiet.SoLuong - oldChiTiet.SoLuong;

                if (soLuongTangThem > 0) // Nếu tăng số lượng
                {
                    // Kiểm tra xem số lượng tăng thêm có vượt quá tồn kho hiện tại không
                    // Trigger sẽ tự động điều chỉnh tồn kho sau khi update thành công ChiTietDonHang
                    if (soLuongTangThem > sanPham.SoLuongTon)
                    {
                        return $"Số lượng yêu cầu tăng thêm ({soLuongTangThem}) vượt quá số lượng tồn kho ({sanPham.SoLuongTon}) của sản phẩm '{sanPham.TenSanPham}'.";
                    }
                }

                // Thực hiện cập nhật chi tiết đơn hàng trong DAL
                string updateResult = _dalChiTietDonHang.updateSoluong(chiTiet);

                // KHÔNG CẦN CẬP NHẬT TỒN KHO THỦ CÔNG TẠI ĐÂY NỮA!
                // Trigger trg_ChiTietDonHang_AfterUpdate đã xử lý việc này.

                return updateResult; // Trả về chuỗi rỗng nếu thành công, hoặc thông báo lỗi từ DAL
            }
            catch (Exception ex)
            {
                return "Lỗi BUS khi cập nhật chi tiết đơn hàng: " + ex.Message;
            }
        }

        public string DeleteChiTietDonHang(string maChiTiet)
        {
            try
            {
                if (string.IsNullOrEmpty(maChiTiet))
                {
                    return "Mã chi tiết đơn hàng không hợp lệ để xóa.";
                }

                // Lấy thông tin chi tiết đơn hàng trước khi xóa để Trigger biết số lượng cần hoàn trả
                // (Bạn vẫn cần dòng này để trigger có dữ liệu Old.SoLuong)
                ChiTietDonHang chiTietToDelete = _dalChiTietDonHang.GetById(maChiTiet);
                if (chiTietToDelete == null)
                {
                    return "Không tìm thấy chi tiết đơn hàng để xóa.";
                }

                // Thực hiện xóa chi tiết đơn hàng trong DAL
                string deleteResult = _dalChiTietDonHang.deleteChiTietPhieu(maChiTiet);

                // KHÔNG CẦN CẬP NHẬT TỒN KHO THỦ CÔNG TẠI ĐÂY NỮA!
                // Trigger trg_ChiTietDonHang_AfterDelete đã xử lý việc này.

                return deleteResult; // Trả về chuỗi rỗng nếu thành công, hoặc thông báo lỗi từ DAL
            }
            catch (Exception ex)
            {
                return "Lỗi BUS khi xóa chi tiết đơn hàng: " + ex.Message;
            }
        }

        public List<ChiTietDonHang> TimKiemChiTietDonHang(string maDonHang, string maSanPham)
        {
            try
            {
                return _dalChiTietDonHang.timkiemChiTietDonHang(maDonHang, maSanPham);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi BUS khi tìm kiếm chi tiết đơn hàng: {ex.Message}");
                throw new Exception("Lỗi khi tìm kiếm chi tiết đơn hàng: " + ex.Message);
            }
        }
    }
}
