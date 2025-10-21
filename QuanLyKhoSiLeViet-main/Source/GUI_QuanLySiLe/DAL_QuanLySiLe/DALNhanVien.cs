using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_QuanLySiLe;
using Microsoft.Data.SqlClient; // Đảm bảo đã cài đặt gói Microsoft.Data.SqlClient

namespace DAL_QuanLySiLe
{
    public class DALNhanVien
    {
        public NhanVien GETNHANVIEN(string username, string password)
        {
            string sql = "SELECT * FROM NhanVien WHERE Email = @0 AND MatKhau = @1 AND TrangThai = 1";
            List<object> thamso = new List<object>();
            thamso.Add(username);
            thamso.Add(password);
            NhanVien nhanVien = DBUtil.Value<NhanVien>(sql, thamso);
            return nhanVien;
        }

        public NhanVien GETNHANVIENBYEMAIL(string email)
        {
            string sql = "SELECT * FROM NhanVien WHERE Email = @0 AND TrangThai = 1";
            List<object> thamso = new List<object>();
            thamso.Add(email);
            NhanVien nhanVien = DBUtil.Value<NhanVien>(sql, thamso);
            return nhanVien;
        }

        public NhanVien GETNHANVIENBYMA(string username, string password)
        {
            string sql = "SELECT * FROM NhanVien WHERE MaNhanVien = @0 AND HoTen = @1";
            List<object> thamso = new List<object>();
            thamso.Add(username);
            thamso.Add(password);
            NhanVien nhanVien = DBUtil.Value<NhanVien>(sql, thamso);
            return nhanVien;
        }

        public void updateMatKhau(string maNhanVien, string newPassword)
        {
            try
            {
                string sql = "UPDATE NhanVien SET MatKhau = @0 WHERE MaNhanVien = @1 AND TrangThai = 1";
                List<object> thamso = new List<object>();
                thamso.Add(newPassword);
                thamso.Add(maNhanVien);
                DBUtil.Update(sql, thamso);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật mật khẩu: " + ex.Message);
            }
        }

        // Fix for CS0029: Cannot implicitly convert type 'int' to 'bool'
        // Update the line where `nhanVien.TrangThai` is being assigned.

        public void insertNhanVien(NhanVien nhanVien)
        {
            try
            {
                // Sinh MaNhanVien tự động
                nhanVien.MaNhanVien = generateMaNhanVien();

                // Kiểm tra trùng lặp MaNhanVien
                if (selectById(nhanVien.MaNhanVien) != null)
                {
                    throw new Exception("Mã nhân viên đã tồn tại.");
                }

                // Kiểm tra trùng lặp SoDienThoai
                if (checkUsernameExists(nhanVien.SoDienThoai))
                {
                    throw new Exception("Số điện thoại đã tồn tại.");
                }

                // Kiểm tra trùng lặp Email
                if (checkEmailExists(nhanVien.Email))
                {
                    throw new Exception("Email đã tồn tại.");
                }

                // Đảm bảo TrangThai được đặt là true (hoạt động)
                nhanVien.TrangThai = true; // Corrected from `1` to `true`

                string sql = "INSERT INTO NhanVien (MaNhanVien, HoTen, SoDienThoai, Email, MatKhau, GioiTinh, VaiTro, TrangThai) " +
                             "VALUES (@0, @1, @2, @3, @4, @5, @6, @7)";
                List<object> thamso = new List<object>
                {
                    nhanVien.MaNhanVien,
                    nhanVien.HoTen,
                    nhanVien.SoDienThoai,
                    nhanVien.Email,
                    nhanVien.MatKhau,
                    nhanVien.GioiTinh,
                    nhanVien.VaiTro,
                    nhanVien.TrangThai
                };

                // Gọi DBUtil.Update để chèn dữ liệu
                DBUtil.Update(sql, thamso);
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601) // Lỗi trùng lặp PRIMARY KEY hoặc UNIQUE
                {
                    throw new Exception("Lỗi: Mã nhân viên, số điện thoại hoặc email đã tồn tại.");
                }
                throw new Exception("Lỗi SQL khi thêm nhân viên: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm nhân viên: " + ex.Message);
            }
        }

        public void updateNhanVien(NhanVien nhanVien)
        {
            try
            {
                string sql = "UPDATE NhanVien SET HoTen = @0, SoDienThoai = @1, Email = @2, MatKhau = @3, GioiTinh = @4, VaiTro = @5, TrangThai = @6 " +
                             "WHERE MaNhanVien = @7";
                List<object> thamso = new List<object>
                {
                    nhanVien.HoTen,
                    nhanVien.SoDienThoai,
                    nhanVien.Email,
                    nhanVien.MatKhau,
                    nhanVien.GioiTinh,
                    nhanVien.VaiTro,
                    nhanVien.TrangThai,
                    nhanVien.MaNhanVien
                };
                DBUtil.Update(sql, thamso);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật nhân viên: " + ex.Message);
            }
        }

        public void updateVaiTro(string maNhanVien, bool vaiTro)
        {
            try
            {
                string sql = "UPDATE NhanVien SET VaiTro = @0 WHERE MaNhanVien = @1";
                List<object> thamso = new List<object>
                {
                    vaiTro,
                    maNhanVien
                };
                DBUtil.Update(sql, thamso);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật vai trò: " + ex.Message);
            }
        }

        public void updateTrangThai(string maNhanVien, bool trangThai)
        {
            try
            {
                string sql = "UPDATE NhanVien SET TrangThai = @0 WHERE MaNhanVien = @1";
                List<object> thamso = new List<object>
                {
                    trangThai,
                    maNhanVien
                };
                DBUtil.Update(sql, thamso);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật trạng thái: " + ex.Message);
            }
        }

        public static List<NhanVien> SelectBySql(string sql, List<object> args)
        {
            List<NhanVien> list = new List<NhanVien>();
            try
            {
                SqlDataReader reader = DBUtil.Query(sql, args);
                while (reader.Read())
                {
                    NhanVien entity = new NhanVien
                    {
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        HoTen = reader["HoTen"].ToString(),
                        SoDienThoai = reader["SoDienThoai"].ToString(),
                        Email = reader["Email"].ToString(),
                        MatKhau = reader["MatKhau"].ToString(),
                        GioiTinh = Convert.ToBoolean(reader["GioiTinh"]),
                        VaiTro = Convert.ToBoolean(reader["VaiTro"]),
                        TrangThai = Convert.ToBoolean(reader["TrangThai"])
                    };
                    list.Add(entity);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực hiện truy vấn: " + ex.Message);
            }
            return list;
        }

        public List<NhanVien> selectAll()
        {
            string sql = "SELECT * FROM NhanVien WHERE TrangThai = 1"; // Chỉ lấy nhân viên đang hoạt động
            List<object> args = new List<object>();
            return SelectBySql(sql, args);
        }
        public List<NhanVien> InsertAndLoadNhanVien(NhanVien nhanVien)
        {
            // Thêm nhân viên mới
            insertNhanVien(nhanVien);
            // Load lại danh sách nhân viên
            return selectAll();
        }

        public NhanVien selectById(string id)
        {
            string sql = "SELECT * FROM NhanVien WHERE MaNhanVien = @0 AND TrangThai = 1"; // Chỉ lấy nhân viên đang hoạt động
            List<object> args = new List<object> { id };
            List<NhanVien> result = SelectBySql(sql, args);
            return result.FirstOrDefault(); // Trả về nhân viên đầu tiên hoặc null nếu không tìm thấy
        }

        public List<NhanVien> searchByName(string name)
        {
            string sql = "SELECT * FROM NhanVien WHERE HoTen LIKE @0 AND TrangThai = 1";
            List<object> args = new List<object> { "%" + name + "%" };
            return SelectBySql(sql, args);
        }

        public List<NhanVien> searchByCriteria(string keyword)
        {
            string sql = "SELECT * FROM NhanVien WHERE (HoTen LIKE @0 OR SoDienThoai LIKE @0 OR Email LIKE @0) AND TrangThai = 1";
            List<object> args = new List<object> { "%" + keyword + "%" };
            return SelectBySql(sql, args);
        }

        // Phương thức sinh mã MaNhanVien (giữ nguyên từ mã gốc)
        public string generateMaNhanVien()
        {
            string prefix = "NV";
            string sql = "SELECT MAX(CAST(SUBSTRING(MaNhanVien, 3, LEN(MaNhanVien)) AS INT)) FROM NhanVien WHERE MaNhanVien LIKE @0";
            List<object> thamSo = new List<object> { prefix + "%" };
            object result = DBUtil.ScalarQuery(sql, thamSo);
            int newNumber = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) + 1 : 1;
            return $"{prefix}{newNumber:D4}"; // Đảm bảo mã có dạng NV0001, NV0002,...
        }

        // Phương thức kiểm tra SoDienThoai (giữ nguyên từ mã gốc)
        public bool checkUsernameExists(string username)
        {
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE SoDienThoai = @0 AND TrangThai = 1";
            List<object> args = new List<object> { username };
            object result = DBUtil.ScalarQuery(sql, args);
            return Convert.ToInt32(result) > 0;
        }

        public void deleteNhanVien(string maNhanVien)
        {
            try
            {
                string sql = "DELETE NhanVien WHERE MaNhanVien = @0"; // Đặt TrangThai = 0 (không hoạt động)
                List<object> thamso = new List<object> { maNhanVien };
                DBUtil.Update(sql, thamso);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa nhân viên: " + ex.Message);
            }
        }
        // Phương thức kiểm tra Email tồn tại
        public bool checkEmailExists(string email)
        {
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE Email = @0 AND TrangThai = 1";
            List<object> args = new List<object> { email };
            object result = DBUtil.ScalarQuery(sql, args);
            return Convert.ToInt32(result) > 0;
        }
    }
}