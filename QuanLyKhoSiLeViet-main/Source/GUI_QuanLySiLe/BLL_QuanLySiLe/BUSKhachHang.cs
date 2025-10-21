using System;
using System.Collections.Generic;
using DAL_QuanLySiLe;
using DTO_QuanLySiLe;

namespace BLL_QuanLySiLe
{
    public class BUSKhachHang
    {
        private readonly DALKhachHang _dalKhachHang = new DALKhachHang();

        // Lấy danh sách tất cả khách hàng
        public List<KhachHang> GetKhachHang()
        {
            return _dalKhachHang.SelectAll();
        }

        // Lấy khách hàng theo mã
        public KhachHang GetKhachHangById(string maKhachHang)
        {
            return _dalKhachHang.SelectById(maKhachHang);
        }

        // Thêm khách hàng mới
        public string InsertKhachHang(KhachHang khachHang)
        {
            try
            {
                // Kiểm tra số điện thoại đã tồn tại
                if (_dalKhachHang.CheckSoDienThoaiExists(khachHang.SoDienThoai))
                {
                    return "Số điện thoại đã tồn tại!";
                }

                // Sinh mã khách hàng tự động nếu chưa có
                if (string.IsNullOrEmpty(khachHang.MaKhachHang))
                {
                    khachHang.MaKhachHang = _dalKhachHang.GenerateMaKhachHang();
                }

                _dalKhachHang.InsertKhachHang(khachHang);
                return "Thêm khách hàng thành công!";
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm khách hàng: " + ex.Message);
            }
        }

        // Cập nhật thông tin khách hàng
        public string UpdateKhachHang(KhachHang khachHang)
        {
            try
            {
                // Kiểm tra khách hàng có tồn tại không
                if (_dalKhachHang.SelectById(khachHang.MaKhachHang) == null)
                {
                    return "Khách hàng không tồn tại!";
                }

                // Kiểm tra số điện thoại mới có trùng với khách hàng khác không
                var existingKhachHang = _dalKhachHang.SelectAll().FirstOrDefault(k => k.SoDienThoai == khachHang.SoDienThoai && k.MaKhachHang != khachHang.MaKhachHang);
                if (existingKhachHang != null)
                {
                    return "Số điện thoại đã được sử dụng bởi khách hàng khác!";
                }

                _dalKhachHang.UpdateKhachHang(khachHang);
                return "Cập nhật khách hàng thành công!";
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật khách hàng: " + ex.Message);
            }
        }

        // Xóa khách hàng
        public string DeleteKhachHang(string maKhachHang)
        {
            try
            {
                // Kiểm tra khách hàng có tồn tại không
                if (_dalKhachHang.SelectById(maKhachHang) == null)
                {
                    return "Khách hàng không tồn tại!";
                }

                _dalKhachHang.DeleteKhachHang(maKhachHang);
                return "Xóa khách hàng thành công!";
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa khách hàng: " + ex.Message);
            }
        }

        // Tìm kiếm khách hàng theo tên
        public List<KhachHang> SearchByName(string name)
        {
            try
            {
                return _dalKhachHang.SearchByName(name);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm khách hàng theo tên: " + ex.Message);
            }
        }

        // Tìm kiếm khách hàng theo tiêu chí (tên, số điện thoại, email)
        public List<KhachHang> SearchByCriteria(string keyword)
        {
            try
            {
                return _dalKhachHang.SearchByCriteria(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm khách hàng: " + ex.Message);
            }
        }

        // Kiểm tra số điện thoại đã tồn tại
        public bool CheckSoDienThoaiExists(string soDienThoai)
        {
            try
            {
                return _dalKhachHang.CheckSoDienThoaiExists(soDienThoai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi kiểm tra số điện thoại: " + ex.Message);
            }
        }

        // Sinh mã khách hàng tự động
        public string GenerateMaKhachHang()
        {
            try
            {
                return _dalKhachHang.GenerateMaKhachHang();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sinh mã khách hàng: " + ex.Message);
            }
        }
    }
}