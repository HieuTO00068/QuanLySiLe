using DTO_QuanLySiLe;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
// Các using khác không cần thiết cho đoạn code này nhưng giữ lại nếu có dùng ở nơi khác trong file
// using System.Text;
// using System.Threading.Tasks;

namespace DAL_QuanLySiLe
{
    public class DALThanhToan
    {
        public List<ThanhToan> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            List<ThanhToan> list = new List<ThanhToan>();
            SqlDataReader reader = null; // Khởi tạo reader là null

            try
            {
                reader = DBUtil.Query(sql, args, cmdType); // Lấy SqlDataReader từ DBUtil

                // Kiểm tra xem reader có dữ liệu không trước khi đọc
                if (reader.HasRows)
                {
                    while (reader.Read()) // Duyệt qua từng dòng dữ liệu
                    {
                        ThanhToan entity = new ThanhToan();

                        // Đảm bảo lấy đúng kiểu dữ liệu và xử lý DBNull
                        entity.MaThanhToan = reader.GetString(reader.GetOrdinal("MaThanhToan"));
                        entity.MaDonHang = reader.GetString(reader.GetOrdinal("MaDonHang"));
                        entity.PhuongThucThanhToan = reader.GetString(reader.GetOrdinal("PhuongThucThanhToan"));
                        entity.SoTienThanhToan = reader.GetDecimal(reader.GetOrdinal("SoTienThanhToan"));
                        entity.NgayThanhToan = reader.GetDateTime(reader.GetOrdinal("NgayThanhToan"));

                        // Xử lý cột GhiChu có thể NULL trong database
                        if (reader.IsDBNull(reader.GetOrdinal("GhiChu")))
                        {
                            entity.GhiChu = null; // Gán null nếu là DBNull
                        }
                        else
                        {
                            entity.GhiChu = reader.GetString(reader.GetOrdinal("GhiChu"));
                        }
                        entity.TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai")); 

                        list.Add(entity); // Thêm đối tượng vào danh sách
                    }
                }
                // Nếu reader.HasRows là false, list sẽ trả về rỗng, điều này là đúng.
            }
            catch (Exception ex)
            {
                // Ném lại một exception với thông điệp rõ ràng hơn
                throw new Exception($"Lỗi khi đọc dữ liệu thanh toán từ database: {ex.Message}", ex);
            }
            finally
            {
                // Đảm bảo SqlDataReader được đóng, giải phóng tài nguyên.
                // Nếu DBUtil.Query của bạn không đóng kết nối, thì kết nối sẽ vẫn mở.
                // Việc đóng reader ở đây là cần thiết.
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }
            }
            return list;
        }

        public List<ThanhToan> SelectAll()
        {
            string sql = @"SELECT MaThanhToan, MaDonHang, PhuongThucThanhToan, SoTienThanhToan, NgayThanhToan, GhiChu, TrangThai
                           FROM ThanhToan
                           ORDER BY MaThanhToan"; 
            return SelectBySql(sql, new List<object>());
        }

        public string insertTT(ThanhToan tt)
        {
            string result = ""; // This will be returned if successful
            try
            {
                string sql = @"INSERT INTO ThanhToan (MaThanhToan, MaDonHang, PhuongThucThanhToan, SoTienThanhToan, NgayThanhToan, GhiChu, TrangThai)
                        VALUES (@0, @1, @2, @3, @4, @5, @6)";

                var thamSo = new List<object>
        {
            tt.MaThanhToan,
            tt.MaDonHang,
            tt.PhuongThucThanhToan,
            tt.SoTienThanhToan,
            tt.NgayThanhToan,
            string.IsNullOrWhiteSpace(tt.GhiChu) ? (object)DBNull.Value : tt.GhiChu,
            tt.TrangThai
        };

                DBUtil.Update(sql, thamSo);

                result = ""; // If DBUtil.Update doesn't throw, we assume success here
            }
            catch (SqlException ex)
            {
                // --- PROBLEM AREA 2: Catching SqlException ---
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    return $"Mã thanh toán '{tt.MaThanhToan}' đã tồn tại. Vui lòng sử dụng mã khác.";
                }
                else if (ex.Number == 515)
                {
                    return $"Lỗi thiếu dữ liệu cho các trường bắt buộc (NOT NULL): {ex.Message} (Mã lỗi: {ex.Number})";
                }
                else
                {
                    return $"Lỗi SQL khi thêm thanh toán vào CSDL: {ex.Message} (Mã lỗi: {ex.Number})";
                }
            }
            catch (Exception ex) // General catch-all
            {
                // --- PROBLEM AREA 3: Catching General Exception ---
                return "Đã xảy ra lỗi không mong muốn khi thêm thanh toán: " + ex.Message;
            }
            return result;
        }

        public List<ThanhToan> Search(string keyword)
        {
            try
            {
                string sql = $"SELECT MaThanhToan, MaDonHang, PhuongThucThanhToan, SoTienThanhToan, NgayThanhToan, GhiChu, TrangThai FROM ThanhToan WHERE MaDonHang LIKE @0 OR MaThanhToan LIKE @0 OR PhuongThucThanhToan LIKE @0 OR GhiChu LIKE @0";
                List<object> parameters = new List<object> { "%" + keyword + "%" };
                return SelectBySql(sql, parameters);
            }
            catch (SqlException sqlEx)
            {
                // Nên throw Exception lên để tầng BUS/GUI xử lý
                throw new Exception($"Lỗi SQL khi tìm kiếm thanh toán: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm thanh toán: " + ex.Message, ex);
            }
        }

        public string updateTT(ThanhToan tt)
        {
            string result = "";
            try
            {
                string sql = @"UPDATE ThanhToan
                               SET MaDonHang = @1, PhuongThucThanhToan = @2, SoTienThanhToan = @3, NgayThanhToan = @4, GhiChu = @5, TrangThai = @6
                               WHERE MaThanhToan = @0";
                var thamSo = new List<object>
                {
                    tt.MaThanhToan,
                    tt.MaDonHang,
                    tt.PhuongThucThanhToan,
                    tt.SoTienThanhToan,
                    tt.NgayThanhToan,
                    string.IsNullOrWhiteSpace(tt.GhiChu) ? (object)DBNull.Value : tt.GhiChu,
                    tt.TrangThai
                };
                DBUtil.Update(sql, thamSo);
                result = "";
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi khi cập nhật thanh toán: {e.Message}";
            }
            return result;
        }

        public string deleteTT(string maTT)
        {
            string result = "";
            try
            {
                string sql = "DELETE FROM ThanhToan WHERE MaThanhToan = @0";
                List<object> thamSo = new List<object>();
                thamSo.Add(maTT);
                DBUtil.Update(sql, thamSo);
                result = ""; // Thành công
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Lỗi khóa ngoại (Foreign Key Violation)
                {
                    result = $"Không thể xóa thanh toán '{maTT}' vì có dữ liệu liên quan trong các bảng khác.";
                }
                else
                {
                    result = $"Lỗi SQL khi xóa thanh toán: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
                }
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi không mong muốn khi xóa thanh toán: {e.Message}";
            }
            return result;
        }

        public string generateMaThanhToan()
        {
            const string prefix = "TT"; // Sử dụng const cho prefix

            // Lấy phần số lớn nhất trong các mã hiện có, giả định MaThanhToan có dạng TTXXXX (4 chữ số)
            // SỬ DỤNG THAM SỐ VÀ LIKE CHÍNH XÁC HƠN NHƯ DALNhaCungCap
            string sql = $"SELECT MAX(CAST(SUBSTRING(MaThanhToan, {prefix.Length + 1}, 4) AS INT)) FROM ThanhToan WHERE MaThanhToan LIKE @0";

            // Tham số @0 sẽ là 'TT%' để tìm tất cả các mã bắt đầu bằng 'TT'
            // Hoặc 'TT[0-9][0-9][0-9][0-9]' nếu bạn muốn chính xác 4 số sau prefix
            var args = new List<object> { prefix + "%" };

            int currentNumber = 0; // Khởi tạo giá trị mặc định

            try
            {
                object result = DBUtil.ScalarQuery(sql, args); // Đã truyền tham số vào đây
                if (result != DBNull.Value && result != null)
                {
                    // Sử dụng Convert.ToInt32 an toàn hơn sau khi kiểm tra DBNull.Value
                    currentNumber = Convert.ToInt32(result);
                }

                int newNumber = currentNumber + 1;
                // Đảm bảo mã luôn có 4 chữ số, ví dụ TT0001, TT0010, TT0100
                return $"{prefix}{newNumber:D4}";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tạo mã thanh toán: " + ex.Message);
                // Trả về mã mặc định nếu có lỗi để tránh lỗi null reference hoặc mã không hợp lệ
                return $"{prefix}0001";
            }
        }

        public ThanhToan GetById(string maTT)
        {
            try
            {
                string sql = $"SELECT MaThanhToan, MaDonHang, PhuongThucThanhToan, SoTienThanhToan, NgayThanhToan, GhiChu, TrangThai FROM ThanhToan WHERE MaThanhToan = @0";
                List<object> parameters = new List<object> { maTT };
                List<ThanhToan> list = SelectBySql(sql, parameters);
                return list.FirstOrDefault();
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi lấy thanh toán theo mã: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thanh toán theo mã: " + ex.Message, ex);
            }
        }
    }
}