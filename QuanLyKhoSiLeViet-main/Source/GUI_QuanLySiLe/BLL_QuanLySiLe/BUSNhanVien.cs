using System;
using System.Collections.Generic;
using DTO_QuanLySiLe;
using DAL_QuanLySiLe;

namespace BLL_QuanLySiLe
{
    public class BUSNhanVien
    {
        private readonly DALNhanVien _dalNhanVien = new DALNhanVien();

        // Đăng nhập nhân viên
        public NhanVien DangNhap(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Tên đăng nhập và mật khẩu không được để trống!");
            }

            NhanVien nhanVien = _dalNhanVien.GETNHANVIEN(username, password);
            return nhanVien; 
        }

        public NhanVien GetNhanVienByEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentException("Email không được để trống!");
            }
            NhanVien nhanVien = _dalNhanVien.GETNHANVIENBYEMAIL(email);
            return nhanVien;
        }

        public NhanVien GetNhanVienByMaVaTen(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Tên đăng nhập và mật khẩu không được để trống!");
            }
            NhanVien nhanVien = _dalNhanVien.GETNHANVIENBYMA(username, password);
            return nhanVien; 
        }

        // Cập nhật mật khẩu
        public bool UpdateMatKhau(string username, string newPassword)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(newPassword))
            {
                throw new ArgumentException("Tên đăng nhập và mật khẩu mới không được để trống!");
            }

            try
            {
                // TODO: Thêm logic mã hóa mật khẩu (ví dụ: sử dụng BCrypt hoặc SHA256)
                _dalNhanVien.updateMatKhau(username, newPassword);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật mật khẩu: {ex.Message}");
            }
        }

        // Lấy danh sách nhân viên
        public List<NhanVien> GetNhanVien()
        {
            try
            {
                return _dalNhanVien.selectAll();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách nhân viên: {ex.Message}");
            }
        }

        // Thêm nhân viên mới
        public bool InsertNhanVien(NhanVien nhanVien)
        {
            if (nhanVien == null || string.IsNullOrEmpty(nhanVien.HoTen) || string.IsNullOrEmpty(nhanVien.SoDienThoai))
            {
                throw new ArgumentException("Thông tin nhân viên không hợp lệ hoặc thiếu các trường bắt buộc!");
            }

            try
            {
                // TODO: Mã hóa mật khẩu nếu có trường mật khẩu trong NhanVien
                _dalNhanVien.insertNhanVien(nhanVien);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm nhân viên: {ex.Message}");
            }
        }

        // Thêm nhân viên mới và load danh sách cập nhật
        public List<NhanVien> InsertAndLoadNhanVien(NhanVien nhanVien)
        {
            if (nhanVien == null || string.IsNullOrEmpty(nhanVien.HoTen) || string.IsNullOrEmpty(nhanVien.SoDienThoai))
            {
                throw new ArgumentException("Thông tin nhân viên không hợp lệ hoặc thiếu các trường bắt buộc!");
            }

            try
            {
                // TODO: Mã hóa mật khẩu nếu có trường mật khẩu trong NhanVien
                _dalNhanVien.insertNhanVien(nhanVien);
                return _dalNhanVien.selectAll(); // Load lại danh sách sau khi thêm
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi thêm và load danh sách nhân viên: {ex.Message}");
            }
        }

        // Cập nhật vai trò nhân viên
        public bool UpdateVaiTro(string maNhanVien, bool vaiTro)
        {
            if (string.IsNullOrEmpty(maNhanVien))
            {
                throw new ArgumentException("Mã nhân viên không được để trống!");
            }

            try
            {
                _dalNhanVien.updateVaiTro(maNhanVien, vaiTro);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật vai trò: {ex.Message}");
            }
        }

        // Cập nhật trạng thái nhân viên
        public bool UpdateTrangThai(string maNhanVien, bool trangThai)
        {
            if (string.IsNullOrEmpty(maNhanVien))
            {
                throw new ArgumentException("Mã nhân viên không được để trống!");
            }

            try
            {
                _dalNhanVien.updateTrangThai(maNhanVien, trangThai);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật trạng thái: {ex.Message}");
            }
        }

        // Xóa nhân viên
        public bool DeleteNhanVien(string maNhanVien)
        {
            if (string.IsNullOrEmpty(maNhanVien))
            {
                throw new ArgumentException("Mã nhân viên không được để trống!");
            }

            try
            {
                _dalNhanVien.deleteNhanVien(maNhanVien);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi xóa nhân viên: {ex.Message}");
            }
        }

        // Cập nhật thông tin nhân viên
        public bool UpdateNhanVien(NhanVien nhanVien)
        {
            if (nhanVien == null || string.IsNullOrEmpty(nhanVien.HoTen) || string.IsNullOrEmpty(nhanVien.SoDienThoai))
            {
                throw new ArgumentException("Thông tin nhân viên không hợp lệ hoặc thiếu các trường bắt buộc!");
            }

            try
            {
                _dalNhanVien.updateNhanVien(nhanVien);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi cập nhật nhân viên: {ex.Message}");
            }
        }

        // Tìm kiếm theo tên
        public List<NhanVien> SearchByName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Tên tìm kiếm không được để trống!");
            }

            try
            {
                return _dalNhanVien.searchByName(name);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tìm kiếm theo tên: {ex.Message}");
            }
        }

        // Tìm kiếm theo tiêu chí
        public List<NhanVien> SearchByCriteria(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                throw new ArgumentException("Từ khóa tìm kiếm không được để trống!");
            }

            try
            {
                return _dalNhanVien.searchByCriteria(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi tìm kiếm theo tiêu chí: {ex.Message}");
            }
        }

        public string GenerateMaNhanVien()
        {
            try
            {
                return _dalNhanVien.generateMaNhanVien();
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi sinh mã nhân viên: {ex.Message}");
            }
        }
    }
}