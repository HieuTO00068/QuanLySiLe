using DTO_QuanLySiLe;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace DAL_QuanLySiLe
{
    public class DALDonHang
    {
        /// <summary>
        /// Truy vấn dữ liệu từ cơ sở dữ liệu và ánh xạ sang đối tượng DonHang
        /// </summary>
        public List<DonHang> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            List<DonHang> list = new List<DonHang>();
            SqlDataReader reader = null;
            try
            {
                reader = DBUtil.Query(sql, args, cmdType);
                while (reader.Read())
                {
                    DonHang entity = new DonHang();
                    entity.MaDonHang = reader["MaDonHang"].ToString();
                    entity.MaKhachHang = reader["MaKhachHang"].ToString();
                    entity.MaKhuyenMai = reader.IsDBNull(reader.GetOrdinal("MaKhuyenMai")) ? null : reader["MaKhuyenMai"].ToString();
                    entity.MaNhanVien = reader.IsDBNull(reader.GetOrdinal("MaNhanVien")) ? null : reader["MaNhanVien"].ToString();
                    entity.MaKho = reader.IsDBNull(reader.GetOrdinal("MaKho")) ? null : reader["MaKho"].ToString();
                    entity.NgayTao = reader.GetDateTime(reader.GetOrdinal("NgayTao"));
                    entity.TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    entity.TongTien = reader.GetDecimal(reader.GetOrdinal("TongTien"));
                    list.Add(entity);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Lỗi trong SelectBySql (DALDonHang): {e.Message}");
                throw;
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }
            }
            return list;
        }

        /// <summary>
        /// Lấy tất cả đơn hàng, có thể lọc theo trạng thái
        /// </summary>
        public List<DonHang> SelectAll(int trangThai = -1)
        {
            string sql = @"SELECT MaDonHang, MaKhachHang, MaKhuyenMai, MaNhanVien, MaKho, NgayTao, TrangThai, TongTien
                          FROM DonHang";
            List<object> p = new List<object>();
            if (trangThai > -1)
            {
                sql += " WHERE TrangThai = @0";
                p.Add(trangThai);
            }
            return SelectBySql(sql, p, CommandType.Text);
        }

        /// <summary>
        /// Tìm kiếm đơn hàng theo từ khóa (MaDonHang hoặc MaKhachHang)
        /// </summary>
        public List<DonHang> Search(string keyword)
        {
            try
            {
                string sql = @"SELECT MaDonHang, MaKhachHang, MaKhuyenMai, MaNhanVien, MaKho, NgayTao, TrangThai, TongTien 
                              FROM DonHang  
                              WHERE MaDonHang LIKE @0 OR MaKhachHang LIKE @0";
                List<object> parameters = new List<object> { "%" + keyword + "%" };
                return SelectBySql(sql, parameters);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi tìm kiếm đơn hàng: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm đơn hàng: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Thêm mới một đơn hàng
        /// </summary>
        public string insertDH(DonHang dh)
        {
            string result = "";
            try
            {
                string sql = @"INSERT INTO DonHang (MaDonHang, MaKhachHang, MaKhuyenMai, MaNhanVien, MaKho, NgayTao, TrangThai, TongTien)
                                 VALUES (@0, @1, @2, @3, @4, @5, @6, @7)";

                List<object> thamSo = new List<object>
                {
                    dh.MaDonHang,
                    dh.MaKhachHang,
                    string.IsNullOrEmpty(dh.MaKhuyenMai) ? (object)DBNull.Value : dh.MaKhuyenMai,
                    dh.MaNhanVien,
                    string.IsNullOrEmpty(dh.MaKho) ? (object)DBNull.Value : dh.MaKho, // Thêm kiểm tra cho MaKho
                    dh.NgayTao,
                    dh.TrangThai, // Truyền trực tiếp giá trị boolean
                    dh.TongTien
                };

                DBUtil.Update(sql, thamSo);
                result = "";
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    result = $"Mã đơn hàng '{dh.MaDonHang}' đã tồn tại. Vui lòng sử dụng mã khác.";
                }
                else if (sqlEx.Number == 547)
                {
                    // Lỗi FK: Ví dụ, MaKhachHang, MaKhuyenMai, MaNhanVien, MaKho không tồn tại
                    result = $"Lỗi ràng buộc khóa ngoại. Có thể mã khách hàng, mã khuyến mãi, mã nhân viên hoặc mã kho không tồn tại.";
                }
                else
                {
                    result = $"Lỗi SQL khi thêm đơn hàng: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
                }
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi không mong muốn khi thêm đơn hàng: {e.Message}";
            }
            return result;
        }

        /// <summary>
        /// Cập nhật thông tin đơn hàng
        /// </summary>
        public string updateDH(DonHang dh)
        {
            string result = "";
            try
            {
                string sql = @"UPDATE DonHang
                         SET MaKhachHang = @1, MaKhuyenMai = @2, MaNhanVien = @3, MaKho = @4, NgayTao = @5, TrangThai = @6, TongTien = @7
                         WHERE MaDonHang = @0";
                List<object> thamSo = new List<object>
        {
            dh.MaDonHang,
            dh.MaKhachHang,
            string.IsNullOrEmpty(dh.MaKhuyenMai) ? (object)DBNull.Value : dh.MaKhuyenMai,
            dh.MaNhanVien,
            dh.MaKho,
            dh.NgayTao,
            dh.TrangThai,
            dh.TongTien
        };

                int rowsAffected = DBUtil.Update(sql, thamSo);

                if (rowsAffected > 0)
                {
                    result = ""; // Cập nhật thành công
                }
                else
                {
                    // Không tìm thấy đơn hàng để cập nhật
                    result = "Không tìm thấy đơn hàng để cập nhật. Vui lòng kiểm tra lại mã đơn hàng.";
                }
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi khi cập nhật đơn hàng: {e.Message}";
            }
            return result;
        }

        public string deleteDH(string maDH)
        {
            string result = "";
            try
            {
                string sql = "DELETE FROM DonHang WHERE MaDonHang = @0";
                List<object> thamSo = new List<object> { maDH };
                DBUtil.Update(sql, thamSo);
                result = "";
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi khi xóa đơn hàng: {e.Message}";
            }
            return result;
        }

        public string generateMaDonHang()
        {
            string prefix = "DH";
            string sql = @"SELECT MAX(CAST(SUBSTRING(MaDonHang, @prefixLengthPlus1, 4) AS INT))
                   FROM DonHang 
                   WHERE MaDonHang LIKE @likePattern";

            int prefixLengthPlus1 = prefix.Length + 1;
            string likePattern = prefix + "____"; // 4 ký tự bất kỳ

            // Không dùng tham số trong SUBSTRING/LENGTH trong SQL Server => cần nhúng trực tiếp giá trị
            // nên viết như sau:
            sql = $@"
        SELECT MAX(CAST(SUBSTRING(MaDonHang, {prefixLengthPlus1}, 4) AS INT)) 
        FROM DonHang 
        WHERE MaDonHang LIKE '{prefix}____'";

            List<object> thamSo = new List<object>();
            int currentNumber = 0;

            try
            {
                object result = DBUtil.ScalarQuery(sql, thamSo);
                if (result != DBNull.Value && result != null)
                {
                    int.TryParse(result.ToString(), out currentNumber);
                }
                int newNumber = currentNumber + 1;
                return $"{prefix}{newNumber:D4}";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tạo mã đơn hàng: " + ex.Message);
                return $"{prefix}0001";
            }
        }

        /// <summary>
        /// Lấy đơn hàng theo mã
        /// </summary>
        public DonHang GetById(string maDH)
        {
            try
            {
                string sql = @"SELECT MaDonHang, MaKhachHang, MaKhuyenMai, MaNhanVien, MaKho, NgayTao, TrangThai, TongTien 
                              FROM DonHang 
                              WHERE MaDonHang = @0";
                List<object> parameters = new List<object> { maDH };
                List<DonHang> list = SelectBySql(sql, parameters);
                return list.FirstOrDefault();
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi lấy đơn hàng theo mã: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy đơn hàng theo mã: " + ex.Message, ex);
            }
        }
    }
}