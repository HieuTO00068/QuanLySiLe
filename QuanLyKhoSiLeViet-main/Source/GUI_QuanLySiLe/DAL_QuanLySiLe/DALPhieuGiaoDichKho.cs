using DTO_QuanLySiLe;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QuanLySiLe
{
    public class DALPhieuGiaoDichKho
    {
        public List<PhieuGiaoDichKho> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            List<PhieuGiaoDichKho> list = new List<PhieuGiaoDichKho>();
            SqlDataReader reader = null; // Khai báo reader ở ngoài try để đảm bảo finally có thể đóng nó
            try
            {
                reader = DBUtil.Query(sql, args, cmdType); // Truyền cmdType vào DBUtil.Query
                while (reader.Read())
                {
                    PhieuGiaoDichKho entity = new PhieuGiaoDichKho();
                    entity.MaPhieuGiaoDich = reader["MaPhieuGiaoDich"].ToString();
                    entity.MaKho = reader["MaKho"].ToString();
                    entity.MaNhanVien = reader["MaNhanVien"].ToString();
                    // Kiểm tra DBNull cho MaNCC và GhiChu nếu chúng có thể NULL trong DB
                    entity.MaNCC = reader.IsDBNull(reader.GetOrdinal("MaNCC")) ? null : reader["MaNCC"].ToString();
                    entity.LoaiGiaoDich = reader["LoaiGiaoDich"].ToString();
                    entity.NgayGiaoDich = reader.GetDateTime(reader.GetOrdinal("NgayGiaoDich"));
                    entity.GhiChu = reader.IsDBNull(reader.GetOrdinal("GhiChu")) ? null : reader["GhiChu"].ToString();
                    entity.TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    list.Add(entity);
                }
            }
            catch (Exception e)
            {
                // Nên log lỗi ở đây thay vì chỉ ném lại
                Console.WriteLine($"Lỗi trong SelectBySql (DALPhieuGiaoDichKho): {e.Message}");
                throw; // Ném lại để lớp trên xử lý
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close(); // Đảm bảo đóng reader sau khi đọc xong
                }
            }
            return list;
        }

        public List<PhieuGiaoDichKho> SelectAll()
        {
            string sql = @"SELECT MaPhieuGiaoDich, MaKho, MaNhanVien, MaNCC, LoaiGiaoDich, NgayGiaoDich, GhiChu, TrangThai
                           FROM PhieuGiaoDichKho"; // Sử dụng trực tiếp tên bảng
            return SelectBySql(sql, new List<object>());
        }

        public string insertPGDKH(PhieuGiaoDichKho pgdk) // Thay đổi kiểu trả về thành string
        {
            string result = ""; // Biến để lưu kết quả hoặc thông báo lỗi
            try
            {
                string sql = @"INSERT INTO PhieuGiaoDichKho (MaPhieuGiaoDich, MaKho, MaNhanVien, MaNCC, LoaiGiaoDich, NgayGiaoDich, GhiChu, TrangThai)
                               VALUES (@0, @1, @2, @3, @4, @5, @6, @7)";
                List<object> thamSo = new List<object>();
                thamSo.Add(pgdk.MaPhieuGiaoDich);
                thamSo.Add(pgdk.MaKho);
                thamSo.Add(pgdk.MaNhanVien);
                // Xử lý MaNCC: nếu là null hoặc chuỗi rỗng, truyền DBNull.Value
                thamSo.Add(string.IsNullOrEmpty(pgdk.MaNCC) ? (object)DBNull.Value : pgdk.MaNCC);
                thamSo.Add(pgdk.LoaiGiaoDich);
                thamSo.Add(pgdk.NgayGiaoDich);
                // Xử lý GhiChu: nếu là null hoặc chuỗi rỗng, truyền DBNull.Value
                thamSo.Add(string.IsNullOrEmpty(pgdk.GhiChu) ? (object)DBNull.Value : pgdk.GhiChu);
                thamSo.Add(pgdk.TrangThai); 

                DBUtil.Update(sql, thamSo);
                result = ""; // Thành công, trả về chuỗi rỗng
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601) // Lỗi trùng khóa chính (Primary Key Violation)
                {
                    result = $"Mã phiếu giao dịch '{pgdk.MaPhieuGiaoDich}' đã tồn tại. Vui lòng sử dụng mã khác.";
                }
                else
                {
                    result = $"Lỗi SQL khi thêm phiếu giao dịch kho: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
                }
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi không mong muốn khi thêm phiếu giao dịch kho: {e.Message}";
            }
            return result;
        }

        public List<PhieuGiaoDichKho> Search(string keyword)
        {
            try
            {
                // Mở rộng tìm kiếm theo MaPhieuGiaoDich, MaKho, MaNhanVien, MaNCC, LoaiGiaoDich
                string sql = $"SELECT MaPhieuGiaoDich, MaKho, MaNhanVien, MaNCC, LoaiGiaoDich, NgayGiaoDich, GhiChu, TrangThai FROM PhieuGiaoDichKho WHERE MaPhieuGiaoDich LIKE @0 OR MaKho LIKE @0 OR MaNhanVien LIKE @0 OR MaNCC LIKE @0 OR LoaiGiaoDich LIKE @0 OR GhiChu LIKE @0";
                List<object> parameters = new List<object> { "%" + keyword + "%" };
                return SelectBySql(sql, parameters);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi tìm kiếm phiếu giao dịch kho: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm phiếu giao dịch kho: " + ex.Message, ex);
            }
        }

        public string updatePGDKH(PhieuGiaoDichKho pgdk) // Thay đổi kiểu trả về thành string
        {
            string result = "";
            try
            {
                // SỬA TÊN BẢNG TỪ KhoHang THÀNH PhieuGiaoDichKho
                string sql = @"UPDATE PhieuGiaoDichKho
                               SET MaKho = @1, MaNhanVien = @2, MaNCC = @3, LoaiGiaoDich = @4, NgayGiaoDich = @5, GhiChu = @6, TrangThai = @7
                               WHERE MaPhieuGiaoDich = @0";
                List<object> thamSo = new List<object>();
                thamSo.Add(pgdk.MaPhieuGiaoDich);
                thamSo.Add(pgdk.MaKho);
                thamSo.Add(pgdk.MaNhanVien);
                // Xử lý MaNCC: nếu là null hoặc chuỗi rỗng, truyền DBNull.Value
                thamSo.Add(string.IsNullOrEmpty(pgdk.MaNCC) ? (object)DBNull.Value : pgdk.MaNCC);
                thamSo.Add(pgdk.LoaiGiaoDich);
                thamSo.Add(pgdk.NgayGiaoDich);
                // Xử lý GhiChu: nếu là null hoặc chuỗi rỗng, truyền DBNull.Value
                thamSo.Add(string.IsNullOrEmpty(pgdk.GhiChu) ? (object)DBNull.Value : pgdk.GhiChu);
                thamSo.Add(pgdk.TrangThai);
                DBUtil.Update(sql, thamSo);
                result = ""; // Thành công
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi khi cập nhật phiếu giao dịch kho: {e.Message}";
            }
            return result;
        }

        public string deletePGDKH(string maPGDK) // Thay đổi kiểu trả về thành string
        {
            string result = "";
            try
            {
                string sql = "DELETE FROM PhieuGiaoDichKho WHERE MaPhieuGiaoDich = @0";
                List<object> thamSo = new List<object>();
                thamSo.Add(maPGDK);
                DBUtil.Update(sql, thamSo);
                result = ""; // Thành công
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi khi xóa phiếu giao dịch kho: {e.Message}";
            }
            return result;
        }

        public string generateMaPhieuGiaoDichKho()
        {
            string prefix = "PGDK";
            int currentNumber = 0;

            try
            {
                string sql = "SELECT ISNULL(MAX(CAST(SUBSTRING(MaPhieuGiaoDich, 5, 2) AS INT)), 0) FROM PhieuGiaoDichKho WHERE MaPhieuGiaoDich LIKE 'PGDK[0-9][0-9]'";
                List<object> thamSo = new List<object>();

                object result = DBUtil.ScalarQuery(sql, thamSo);

                if (result != DBNull.Value && result != null)
                {
                    // Kiểm tra và chuyển đổi sang kiểu số nguyên
                    if (!int.TryParse(result.ToString(), out currentNumber))
                    {
                        // Nếu không thể chuyển đổi, có thể do dữ liệu không đúng định dạng
                        currentNumber = 0;
                    }
                }
                else
                {
                    // Trường hợp bảng rỗng, MAX trả về NULL
                    currentNumber = 0;
                }

                int newNumber = currentNumber + 1;

                // Trả về mã mới với định dạng 2 chữ số (ví dụ: PGDK01, PGDK10)
                return $"{prefix}{newNumber:D2}";
            }
            catch (Exception ex)
            {
                // Log lỗi để dễ dàng gỡ lỗi hơn
                Console.WriteLine("Lỗi khi tạo mã phiếu giao dịch kho: " + ex.Message);

                // Trả về mã mặc định đầu tiên để form cha xử lý
                return $"{prefix}01";
            }
        }
        public PhieuGiaoDichKho GetById(string maPGDK)
        {
            try
            {
                string sql = $"SELECT MaPhieuGiaoDich, MaKho, MaNhanVien, MaNCC, LoaiGiaoDich, NgayGiaoDich, GhiChu, TrangThai FROM PhieuGiaoDichKho WHERE MaPhieuGiaoDich = @0"; // Sử dụng trực tiếp tên bảng
                List<object> parameters = new List<object> { maPGDK };
                List<PhieuGiaoDichKho> list = SelectBySql(sql, parameters);
                return list.FirstOrDefault();
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi lấy phiếu giao dịch kho theo mã: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy phiếu giao dịch kho theo mã: " + ex.Message, ex);
            }
        }
    }
}
