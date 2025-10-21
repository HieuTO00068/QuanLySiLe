using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DTO_QuanLySiLe;

namespace DAL_QuanLySiLe
{
    public class DALKhachHang
    {
        // Phương thức nội bộ để truy vấn và ánh xạ dữ liệu
        private List<KhachHang> SelectBySql(string sql, List<object> args)
        {
            List<KhachHang> list = new List<KhachHang>();
            try
            {
                using (SqlDataReader reader = DBUtil.Query(sql, args))
                {
                    while (reader.Read())
                    {
                        KhachHang entity = new KhachHang
                        {
                            MaKhachHang = reader["MaKhachHang"].ToString(),
                            TenKhachHang = reader["TenKhachHang"].ToString(),
                            LoaiKhachHang = reader["LoaiKhachHang"].ToString(),
                            SoDienThoai = reader["SoDienThoai"].ToString(),
                            Email = reader["Email"].ToString(),
                            DiaChi = reader["DiaChi"].ToString(),
                            TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai")) 
                        };
                        list.Add(entity);
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception("Lỗi khi thực hiện truy vấn: " + e.Message);
            }
            return list;
        }

        // Truy vấn tất cả khách hàng
        public List<KhachHang> SelectAll()
        {
            string sql = "SELECT MaKhachHang, TenKhachHang, LoaiKhachHang, SoDienThoai, Email, DiaChi, TrangThai FROM KhachHang";
            List<object> args = new List<object>();
            return SelectBySql(sql, args);
        }

        // Truy vấn khách hàng theo mã
        public KhachHang SelectById(string maKhachHang)
        {
            string sql = "SELECT MaKhachHang, TenKhachHang, LoaiKhachHang, SoDienThoai, Email, DiaChi, TrangThai FROM KhachHang WHERE MaKhachHang = @0";
            List<object> args = new List<object> { maKhachHang };
            List<KhachHang> list = SelectBySql(sql, args);
            return list.Count > 0 ? list[0] : null;
        }

        // Thêm mới khách hàng
        public void InsertKhachHang(KhachHang khachHang)
        {
            try
            {
                string sql = "INSERT INTO KhachHang (MaKhachHang, TenKhachHang, LoaiKhachHang, SoDienThoai, Email, DiaChi, TrangThai) " +
                             "VALUES (@0, @1, @2, @3, @4, @5, @6)";
                List<object> args = new List<object>
                {
                    khachHang.MaKhachHang,
                    khachHang.TenKhachHang,
                    khachHang.LoaiKhachHang,
                    khachHang.SoDienThoai,
                    khachHang.Email,
                    khachHang.DiaChi,
                    khachHang.TrangThai 
                };
                DBUtil.Update(sql, args);
            }
            catch (Exception e)
            {
                throw new Exception("Lỗi khi thêm khách hàng: " + e.Message);
            }
        }

        // Cập nhật thông tin khách hàng
        public void UpdateKhachHang(KhachHang khachHang)
        {
            try
            {
                string sql = "UPDATE KhachHang " +
                             "SET TenKhachHang = @1, LoaiKhachHang = @2, SoDienThoai = @3, Email = @4, DiaChi = @5, TrangThai = @6 " +
                             "WHERE MaKhachHang = @0";
                List<object> args = new List<object>
                {
                    khachHang.MaKhachHang,
                    khachHang.TenKhachHang,
                    khachHang.LoaiKhachHang,
                    khachHang.SoDienThoai,
                    khachHang.Email,
                    khachHang.DiaChi,
                    khachHang.TrangThai
                };
                DBUtil.Update(sql, args);
            }
            catch (Exception e)
            {
                throw new Exception("Lỗi khi cập nhật khách hàng: " + e.Message);
            }
        }

        // Xóa khách hàng (xóa mềm bằng cách cập nhật trạng thái)
        public void DeleteKhachHang(string maKhachHang)
        {
            try
            {
                string sql = "DELETE FROM KhachHang WHERE MaKhachHang = @0";
                List<object> args = new List<object> { maKhachHang };
                DBUtil.Update(sql, args);
            }
            catch (Exception e)
            {
                throw new Exception("Lỗi khi xóa khách hàng: " + e.Message);
            }
        }

        // Tìm kiếm khách hàng theo tên
        public List<KhachHang> SearchByName(string name)
        {
            string sql = "SELECT MaKhachHang, TenKhachHang, LoaiKhachHang, SoDienThoai, Email, DiaChi, TrangThai FROM KhachHang WHERE TenKhachHang LIKE @0";
            List<object> args = new List<object> { "%" + name + "%" };
            return SelectBySql(sql, args);
        }

        // Tìm kiếm khách hàng theo tiêu chí (tên, số điện thoại, email)
        public List<KhachHang> SearchByCriteria(string keyword)
        {
            string sql = "SELECT MaKhachHang, TenKhachHang, LoaiKhachHang, SoDienThoai, Email, DiaChi, TrangThai FROM KhachHang " +
                         "WHERE TenKhachHang LIKE @0 OR SoDienThoai LIKE @0 OR Email LIKE @0";
            List<object> args = new List<object> { "%" + keyword + "%" };
            return SelectBySql(sql, args);
        }

        // Kiểm tra số điện thoại đã tồn tại
        public bool CheckSoDienThoaiExists(string soDienThoai)
        {
            string sql = "SELECT COUNT(*) FROM KhachHang WHERE SoDienThoai = @0";
            List<object> args = new List<object> { soDienThoai };
            object result = DBUtil.ScalarQuery(sql, args);
            return Convert.ToInt32(result) > 0;
        }

        // Sinh mã khách hàng tự động
        public string GenerateMaKhachHang()
        {
            string prefix = "KH";
            string sql = "SELECT MAX(MaKhachHang) FROM KhachHang WHERE MaKhachHang LIKE @0";
            List<object> args = new List<object> { prefix + "%" };
            object result = DBUtil.ScalarQuery(sql, args);
            if (result != null && result.ToString().StartsWith(prefix))
            {
                string maxCode = result.ToString().Substring(2);
                int newNumber = int.Parse(maxCode) + 1;
                return $"{prefix}{newNumber:D4}";
            }
            return $"{prefix}0001";
        }
    }
}