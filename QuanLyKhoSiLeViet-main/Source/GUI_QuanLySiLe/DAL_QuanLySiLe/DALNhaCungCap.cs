using DTO_QuanLySiLe;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace DAL_QuanLySiLe
{
        public class DALNhaCungCap
        {
            public List<NhaCungCap> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
            {
                var list = new List<NhaCungCap>();
                SqlDataReader reader = null;
                try
                {
                    reader = DBUtil.Query(sql, args, cmdType);
                    while (reader.Read())
                    {
                        var entity = new NhaCungCap
                        {
                            MaNCC = reader["MaNCC"].ToString(),
                            TenNCC = reader["TenNCC"].ToString(),
                            SoDienThoai = reader.IsDBNull(reader.GetOrdinal("SoDienThoai")) ? null : reader["SoDienThoai"].ToString(),
                            DiaChi = reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader["DiaChi"].ToString(),
                            TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"))
                        };
                        list.Add(entity);
                    }
                }
                finally
                {
                    reader?.Close();
                }
                return list;
            }

            public List<NhaCungCap> SelectAll()
            {
                const string sql = @"
        SELECT MaNCC, TenNCC, SoDienThoai, DiaChi, TrangThai
          FROM NhaCungCap
       ORDER BY MaNCC";   // <-- sắp xếp theo MaNCC tăng dần
                return SelectBySql(sql, new List<object>());
            }

            public NhaCungCap GetById(string maNCC)
            {
                const string sql = @"
        SELECT MaNCC, TenNCC, SoDienThoai, DiaChi, TrangThai
          FROM NhaCungCap
         WHERE MaNCC = @0
       ORDER BY MaNCC";   // <-- không thực sự cần cho 1 bản ghi, nhưng để nhất quán
                return SelectBySql(sql, new List<object> { maNCC }).FirstOrDefault();
            }

            public List<NhaCungCap> Search(string keyword)
            {
                const string sql = @"
        SELECT MaNCC, TenNCC, SoDienThoai, DiaChim TrangThai
          FROM NhaCungCap
         WHERE TenNCC      LIKE @0
            OR MaNCC       LIKE @0
            OR SoDienThoai LIKE @0
            OR DiaChi      LIKE @0
            OR TrangThai   LIKE @0
       ORDER BY MaNCC";   // <-- thêm ORDER BY MaNCC
                return SelectBySql(sql, new List<object> { "%" + keyword + "%" });
            }

            public string Insert(NhaCungCap ncc)
            {
                const string sql = @"
                INSERT INTO NhaCungCap (MaNCC, TenNCC, SoDienThoai, DiaChi, TrangThai)
                VALUES (@0, @1, @2, @3, @4)";
                var args = new List<object>
            {
                ncc.MaNCC,
                ncc.TenNCC,
                string.IsNullOrWhiteSpace(ncc.SoDienThoai) ? (object)DBNull.Value : ncc.SoDienThoai,
                string.IsNullOrWhiteSpace(ncc.DiaChi)      ? (object)DBNull.Value : ncc.DiaChi,
                ncc.TrangThai
            };

                try
                {
                    DBUtil.Update(sql, args);
                    return "";
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    return $"Mã nhà cung cấp '{ncc.MaNCC}' đã tồn tại.";
                }
                catch (Exception ex)
                {
                    return $"Lỗi khi thêm nhà cung cấp: {ex.Message}";
                }
            }

            public string Update(NhaCungCap ncc)
            {
                const string sql = @"
                UPDATE NhaCungCap
                   SET TenNCC      = @1,
                       SoDienThoai = @2,
                       DiaChi      = @3,
                       TrangThai   = @4
                 WHERE MaNCC = @0";
                var args = new List<object>
            {
                ncc.MaNCC,
                ncc.TenNCC,
                string.IsNullOrWhiteSpace(ncc.SoDienThoai) ? (object)DBNull.Value : ncc.SoDienThoai,
                string.IsNullOrWhiteSpace(ncc.DiaChi)      ? (object)DBNull.Value : ncc.DiaChi,
                ncc.TrangThai
            };

                try
                {
                    DBUtil.Update(sql, args);
                    return "";
                }
                catch (Exception ex)
                {
                    return $"Lỗi khi cập nhật nhà cung cấp: {ex.Message}";
                }
            }

            public string Delete(string maNCC)
            {
                const string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @0";
                try
                {
                    DBUtil.Update(sql, new List<object> { maNCC });
                    return "";
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    return $"Không thể xóa nhà cung cấp '{maNCC}' vì đang có dữ liệu tham chiếu.";
                }
                catch (Exception ex)
                {
                    return $"Lỗi khi xóa nhà cung cấp: {ex.Message}";
                }
            }

            public string GenerateMaNCC()
            {
                const string prefix = "NCC";
                // Lấy số lớn nhất trong các mã hiện có, 3 chữ số
                string sql = $@"
                SELECT MAX(CAST(SUBSTRING(MaNCC, {prefix.Length + 1}, 3) AS INT))
                  FROM NhaCungCap
                 WHERE MaNCC LIKE @0";
                // @0 = "NCC%"
                var args = new List<object> { prefix + "%" };

                try
                {
                    object result = DBUtil.ScalarQuery(sql, args);
                    int max = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
                    int next = max + 1;
                    if (next > 999)
                        next = 1; // hoặc báo lỗi tùy ý
                                  // Kết quả ví dụ "NCC001", "NCC123"
                    return $"{prefix}{next:D3}";
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi sinh mã NCC: " + ex.Message);
                    // Fallback mã đầu
                    return $"{prefix}001";
                }
            }
        }
}
