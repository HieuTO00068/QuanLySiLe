using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_QuanLySiLe;
using Microsoft.Data.SqlClient;

namespace DAL_QuanLySiLe
{
    public class DALSanPham
    {
        public List<SanPham> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            List<SanPham> list = new List<SanPham>();
            SqlDataReader reader = null;
            try
            {
                reader = DBUtil.Query(sql, args, cmdType);
                while (reader.Read())
                {
                    SanPham entity = new SanPham();
                    if (reader.HasColumn("MaSanPham") && !reader.IsDBNull(reader.GetOrdinal("MaSanPham"))) entity.MaSanPham = reader.GetString(reader.GetOrdinal("MaSanPham"));
                    if (reader.HasColumn("TenSanPham") && !reader.IsDBNull(reader.GetOrdinal("TenSanPham"))) entity.TenSanPham = reader.GetString(reader.GetOrdinal("TenSanPham"));
                    if (reader.HasColumn("MaLoaiSP") && !reader.IsDBNull(reader.GetOrdinal("MaLoaiSP"))) entity.MaLoaiSP = reader.GetString(reader.GetOrdinal("MaLoaiSP"));
                    if (reader.HasColumn("MoTa") && !reader.IsDBNull(reader.GetOrdinal("MoTa"))) entity.MoTa = reader.GetString(reader.GetOrdinal("MoTa"));
                    if (reader.HasColumn("HinhAnh") && !reader.IsDBNull(reader.GetOrdinal("HinhAnh"))) entity.HinhAnh = reader.GetString(reader.GetOrdinal("HinhAnh"));
                    if (reader.HasColumn("GiaSi") && !reader.IsDBNull(reader.GetOrdinal("GiaSi"))) entity.GiaSi = reader.GetDecimal(reader.GetOrdinal("GiaSi"));
                    if (reader.HasColumn("GiaLe") && !reader.IsDBNull(reader.GetOrdinal("GiaLe"))) entity.GiaLe = reader.GetDecimal(reader.GetOrdinal("GiaLe"));
                    if (reader.HasColumn("DonVi") && !reader.IsDBNull(reader.GetOrdinal("DonVi"))) entity.DonVi = reader.GetString(reader.GetOrdinal("DonVi"));
                    if (reader.HasColumn("TrangThai") && !reader.IsDBNull(reader.GetOrdinal("TrangThai"))) entity.TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));

                    // Logic để đọc SoLuongTon từ các alias khác nhau
                    if (reader.HasColumn("SoLuongTon") && !reader.IsDBNull(reader.GetOrdinal("SoLuongTon")))
                    {
                        entity.SoLuongTon = reader.GetInt32(reader.GetOrdinal("SoLuongTon"));
                    }
                    else if (reader.HasColumn("SoLuong") && !reader.IsDBNull(reader.GetOrdinal("SoLuong"))) // Nếu cột trả về là SoLuong (từ KhoHang)
                    {
                        entity.SoLuongTon = reader.GetInt32(reader.GetOrdinal("SoLuong"));
                    }
                    // Bỏ kiểm tra "SoLuongTon_FromTonKho" nếu bạn chắc chắn không còn alias này được sử dụng
                    // Nếu vẫn có thể có ở đâu đó, giữ lại để tương thích ngược.
                    // if (reader.HasColumn("SoLuongTon_FromTonKho") && !reader.IsDBNull(reader.GetOrdinal("SoLuongTon_FromTonKho")))
                    // {
                    //     entity.SoLuongTon = reader.GetInt32(reader.GetOrdinal("SoLuongTon_FromTonKho"));
                    // }

                    list.Add(entity);
                }
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi truy vấn danh sách sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn danh sách sản phẩm: " + ex.Message, ex);
            }
            finally
            {
                reader?.Close(); // Đóng SqlDataReader để giải phóng tài nguyên
            }
            return list;
        }

        public List<SanPham> SelectProductsByTrangThai(bool trangThai)
        {

            string sql = @"SELECT
                sp.MaSanPham, sp.TenSanPham, sp.MaLoaiSP, sp.MoTa, sp.GiaSi, sp.GiaLe, sp.HinhAnh, sp.DonVi, sp.TrangThai,
                COALESCE(SUM(kh.SoLuong), 0) AS SoLuongTon -- Lấy từ KhoHang và đặt alias là SoLuongTon
            FROM SanPham sp
            LEFT JOIN KhoHang kh ON sp.MaSanPham = kh.MaSanPham -- JOIN với KhoHang
            WHERE sp.TrangThai = @0
            GROUP BY sp.MaSanPham, sp.TenSanPham, sp.MaLoaiSP, sp.MoTa, sp.GiaSi, sp.GiaLe, sp.HinhAnh, sp.DonVi, sp.TrangThai;
            ";

            System.Diagnostics.Debug.WriteLine("SQL Being Executed in SelectProductsByTrangThai: " + sql);

            List<object> args = new List<object>();
            args.Add(trangThai);

            return SelectBySql(sql, args);
        }

        public List<SanPham> SelectAll(int status = -1)
        {
            string sql = @"
            SELECT
                sp.*,
                ISNULL(SUM(kh.SoLuong), 0) AS SoLuongTon -- Đổi từ tk.SoLuong thành kh.SoLuong và đổi alias cho nhất quán
            FROM SanPham sp
            LEFT JOIN KhoHang kh ON sp.MaSanPham = kh.MaSanPham"; // Đổi từ TonKho tk thành KhoHang kh

            List<string> conditions = new List<string>();
            List<object> args = new List<object>();

            if (status != -1)
            {
                conditions.Add("sp.TrangThai = @0");
                args.Add(status);
            }

            if (conditions.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", conditions);
            }

            sql += @"
            GROUP BY sp.MaSanPham, sp.TenSanPham, sp.GiaSi, sp.GiaLe, sp.MaLoaiSP, sp.TrangThai, sp.MoTa, sp.HinhAnh, sp.DonVi";

            return SelectBySql(sql, args);
        }

        public List<SanPham> GetForCBO(int trangThai = -1)
        {
            string sql = @"
            SELECT MaSanPham, TenSanPham, MaLoaiSP, MoTa, HinhAnh, GiaSi, GiaLe, DonVi, TrangThai
            FROM SanPham";

            List<object> args = new List<object>();

            if (trangThai != -1)
            {
                sql += " WHERE TrangThai = @TrangThai"; // Sử dụng @TrangThai thay vì @0 nếu DBUtil không tự động map số
                args.Add(trangThai);
            }

            return SelectBySql(sql, args);
        }

        public SanPham SelectById(string id)
        {
            SanPham sanPham = null;
            SqlDataReader reader = null;
            try
            {
                string sql = @"
                SELECT
                    sp.MaSanPham,
                    sp.TenSanPham,
                    sp.MaLoaiSP,
                    sp.MoTa,
                    sp.GiaSi,
                    sp.GiaLe,
                    sp.HinhAnh,
                    sp.DonVi,
                    sp.TrangThai,
                    COALESCE(SUM(kh.SoLuong), 0) AS SoLuongTon -- Tổng số lượng tồn từ KhoHang
                FROM
                    SanPham sp
                LEFT JOIN
                    KhoHang kh ON sp.MaSanPham = kh.MaSanPham
                WHERE
                    sp.MaSanPham = @0
                GROUP BY
                    sp.MaSanPham, sp.TenSanPham, sp.MaLoaiSP, sp.MoTa, sp.GiaSi, sp.GiaLe, sp.HinhAnh, sp.DonVi, sp.TrangThai; -- Thêm GROUP BY nếu SUM
                ";
                List<object> parameters = new List<object> { id };
                reader = DBUtil.Query(sql, parameters);

                if (reader.Read())
                {
                    sanPham = new SanPham
                    {
                        MaSanPham = reader["MaSanPham"].ToString(),
                        TenSanPham = reader["TenSanPham"].ToString(),
                        MaLoaiSP = reader["MaLoaiSP"].ToString(),
                        MoTa = reader["MoTa"].ToString(),
                        GiaSi = reader.GetDecimal(reader.GetOrdinal("GiaSi")),
                        GiaLe = reader.GetDecimal(reader.GetOrdinal("GiaLe")),
                        SoLuongTon = reader.GetInt32(reader.GetOrdinal("SoLuongTon")), // Đọc từ alias SoLuongTon
                        HinhAnh = reader["HinhAnh"].ToString(),
                        DonVi = reader["DonVi"].ToString(),
                        TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"))
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi trong DALSanPham.SelectById: {ex.Message}");
                throw new Exception("Lỗi khi lấy thông tin sản phẩm theo mã: " + ex.Message, ex);
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }
            }
            return sanPham;
        }

        // Đã cập nhật để nhận maKho
        public string UpdateSoLuongTon(string maSanPham, string maKho, int luongThayDoi)
        {
            string result = "";
            try
            {
                // Bước 1: Lấy tên kho. 
                string tenKho = GetTenKhoByMaKho(maKho);
                if (string.IsNullOrEmpty(tenKho))
                {
                    return "Không tìm thấy Tên Kho cho Mã Kho đã cung cấp: " + maKho;
                }

                // Bước 2: Kiểm tra xem bản ghi tồn kho đã tồn tại chưa và lấy số lượng hiện tại
                string checkSql = "SELECT SoLuong FROM KhoHang WHERE MaSanPham = @0 AND MaKho = @1";
                List<object> checkParams = new List<object> { maSanPham, maKho };

                object soLuongTonObj = DBUtil.ScalarQuery(checkSql, checkParams);
                int soLuongTonHienTai = (soLuongTonObj != null && soLuongTonObj != DBNull.Value) ? Convert.ToInt32(soLuongTonObj) : 0;

                // BƯỚC QUAN TRỌNG: KIỂM TRA ĐIỀU KIỆN TỒN KHO TRƯỚC KHI CẬP NHẬT
                // LuongThayDoi là số âm khi bán hàng, nên soLuongTonHienTai + luongThayDoi sẽ nhỏ hơn SoLuongTonHienTai
                if (soLuongTonHienTai + luongThayDoi < 0)
                {
                    return $"Sản phẩm '{maSanPham}' không đủ tồn kho tại kho '{maKho}'. " +
                           $"Tồn kho hiện tại là: {soLuongTonHienTai}, số lượng cần bán là: {-luongThayDoi}.";
                }

                // Nếu sản phẩm chưa có trong kho (soLuongTonHienTai == 0) và bạn đang cố gắng bán hàng (luongThayDoi < 0), 
                // thì không thể thực hiện.
                if (soLuongTonHienTai == 0 && luongThayDoi < 0)
                {
                    return $"Sản phẩm '{maSanPham}' chưa có trong kho '{maKho}'. Không thể thực hiện giao dịch bán hàng.";
                }


                // Bước 3: Thực hiện cập nhật
                if (soLuongTonHienTai > 0)
                {
                    // Nếu đã có, cập nhật SoLuong tại kho đó
                    string updateSql = "UPDATE KhoHang SET SoLuong = SoLuong + @0, NgayCapNhat = GETDATE() WHERE MaSanPham = @1 AND MaKho = @2";
                    List<object> updateParams = new List<object> { luongThayDoi, maSanPham, maKho };
                    DBUtil.Update(updateSql, updateParams);
                }
                else
                {
                    // Trường hợp này chỉ xảy ra khi thêm mới tồn kho, không phải khi bán hàng
                    // Nếu bạn đang bán hàng và đến đây, có nghĩa là đã có lỗi ở logic trước.
                    // Để đảm bảo code chạy đúng, chỉ INSERT khi luongThayDoi > 0 (nhập kho)
                    if (luongThayDoi > 0)
                    {
                        string insertSql = "INSERT INTO KhoHang (MaKho, MaSanPham, SoLuong, NgayCapNhat, TenKho) VALUES (@0, @1, @2, GETDATE(), @3)";
                        List<object> insertParams = new List<object> { maKho, maSanPham, luongThayDoi, tenKho };
                        DBUtil.Update(insertSql, insertParams);
                    }
                    else
                    {
                        // Trường hợp này không nên xảy ra sau khi đã kiểm tra ở trên
                        return "Logic cập nhật tồn kho bị lỗi.";
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                result = $"Lỗi SQL khi cập nhật số lượng tồn trong KhoHang: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
            }
            catch (Exception ex)
            {
                result = $"Lỗi không mong muốn khi cập nhật số lượng tồn trong KhoHang: {ex.Message}";
            }
            return result;
        }

        public int GetSoLuongTon(string maSanPham, string maKho)
        {
            string query = "SELECT SoLuong FROM KhoHang WHERE MaSanPham = @0 AND MaKho = @1";
            // Sử dụng DBUtil để thực thi query và lấy giá trị scalar
            object result = DBUtil.ScalarQuery(query, new List<object> { maSanPham, maKho });

            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }
            return 0; // Trả về 0 nếu không tìm thấy sản phẩm hoặc không có tồn kho tại kho đó
        }

        private string GetTenKhoByMaKho(string maKho)
        {
            // Sửa câu truy vấn để lấy TenKho từ bảng Kho
            string query = "SELECT TenKho FROM KhoHang WHERE MaKho = @0";
            object tenKhoObj = DBUtil.ScalarQuery(query, new List<object> { maKho });
            return tenKhoObj?.ToString();
        }
        // Hàm GenerateMaTonKho() đã được đổi tên thành GenerateMaKhoHang() và logic truy vấn KhoHang
        public string GenerateMaKhoHang()
        {
            string prefix = "KH";
            string sql = $"SELECT MAX(CAST(SUBSTRING(MaKho, {prefix.Length + 1}, 4) AS INT)) FROM KhoHang WHERE MaKho LIKE '{prefix}[0-9][0-9][0-9][0-9]'";
            List<object> thamSo = new List<object>();
            int currentNumber = 0;
            try
            {
                object result = DBUtil.ScalarQuery(sql, thamSo);
                if (result != DBNull.Value && result != null)
                {
                    if (!int.TryParse(result.ToString(), out currentNumber))
                    {
                        currentNumber = 0;
                    }
                }
                int newNumber = currentNumber + 1;
                return $"{prefix}{newNumber:D4}";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tạo mã kho hàng: " + ex.Message);
                return $"{prefix}0001";
            }
        }

        public List<SanPham> SelectByMaLoai(string maLoai)
        {
            string sql = @"
            SELECT
                sp.*,
                ISNULL(SUM(kh.SoLuong), 0) AS SoLuongTon -- Đổi từ tk.SoLuong thành kh.SoLuong và alias thành SoLuongTon
            FROM SanPham sp
            LEFT JOIN KhoHang kh ON sp.MaSanPham = kh.MaSanPham -- Đổi từ TonKho tk thành KhoHang kh
            WHERE sp.MaLoaiSP = @0
            GROUP BY sp.MaSanPham, sp.TenSanPham, sp.GiaSi, sp.GiaLe, sp.MaLoaiSP, sp.TrangThai, sp.MoTa, sp.HinhAnh, sp.DonVi";
            List<object> args = new List<object> { maLoai };
            return SelectBySql(sql, args);
        }

        public void InsertSanPham(SanPham sp)
        {
            if (sp == null) throw new ArgumentNullException(nameof(sp), "Sản phẩm không được null");
            try
            {
                string sql = @"INSERT INTO SanPham (MaSanPham, TenSanPham, MaLoaiSP, MoTa, HinhAnh, GiaSi, GiaLe, DonVi, TrangThai)
                                 VALUES (@0, @1, @2, @3, @4, @5, @6, @7, @8)";
                List<object> thamSo = new List<object>
                {
                    sp.MaSanPham,
                    sp.TenSanPham,
                    sp.MaLoaiSP,
                    sp.MoTa ?? (object)DBNull.Value,
                    sp.HinhAnh ?? (object)DBNull.Value,
                    sp.GiaSi,
                    sp.GiaLe,
                    sp.DonVi ?? (object)DBNull.Value,
                    sp.TrangThai
                };
                DBUtil.Update(sql, thamSo);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi thêm sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm sản phẩm: " + ex.Message, ex);
            }
        }

        public void UpdateSanPham(SanPham sp)
        {
            if (sp == null) throw new ArgumentNullException(nameof(sp), "Sản phẩm không được null");
            try
            {
                string sql = @"UPDATE SanPham
                                 SET TenSanPham = @1, MaLoaiSP = @2, MoTa = @3, HinhAnh = @4, GiaSi = @5, GiaLe = @6, DonVi = @7, TrangThai = @8
                                 WHERE MaSanPham = @0";
                List<object> thamSo = new List<object>
                {
                    sp.MaSanPham,
                    sp.TenSanPham,
                    sp.MaLoaiSP,
                    sp.MoTa ?? (object)DBNull.Value,
                    sp.HinhAnh ?? (object)DBNull.Value,
                    sp.GiaSi,
                    sp.GiaLe,
                    sp.DonVi ?? (object)DBNull.Value,
                    sp.TrangThai
                };
                DBUtil.Update(sql, thamSo);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi cập nhật sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật sản phẩm: " + ex.Message, ex);
            }
        }

        public void DeleteSanPham(string maSanPham)
        {
            if (string.IsNullOrEmpty(maSanPham)) throw new ArgumentNullException(nameof(maSanPham), "Mã sản phẩm không được để trống");
            try
            {
                string sql = "DELETE FROM SanPham WHERE MaSanPham = @0";
                List<object> thamSo = new List<object> { maSanPham };
                DBUtil.Update(sql, thamSo);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi xóa sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa sản phẩm: " + ex.Message, ex);
            }
        }

        public string GenerateMaSanPham()
        {
            try
            {
                string prefix = "SP";
                string sql = "SELECT MAX(MaSanPham) FROM SanPham";
                List<object> thamSo = new List<object>();
                object result = DBUtil.ScalarQuery(sql, thamSo);
                if (result != null && result != DBNull.Value && result.ToString().StartsWith(prefix))
                {
                    string maxCode = result.ToString().Substring(2); // Lấy phần số sau "SP"
                    int newNumber;
                    if (int.TryParse(maxCode, out newNumber))
                    {
                        newNumber++;
                    }
                    else
                    {
                        newNumber = 1; // Trường hợp không parse được hoặc là mã đầu tiên
                    }
                    return $"{prefix}{newNumber:D4}";
                }
                return $"{prefix}0001"; // Nếu không có sản phẩm nào hoặc định dạng không đúng
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi tạo mã sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã sản phẩm: " + ex.Message, ex);
            }
        }

        public List<LoaiSanPham> SelectLoaiSanPhams()
        {
            List<LoaiSanPham> list = new List<LoaiSanPham>();
            SqlDataReader reader = null;
            try
            {
                string sql = "SELECT MaLoaiSP, TenLoai, GhiChu FROM LoaiSanPham ORDER BY TenLoai";
                reader = DBUtil.Query(sql, new List<object>());
                while (reader.Read())
                {
                    LoaiSanPham entity = new LoaiSanPham();
                    if (reader.HasColumn("MaLoaiSP") && !reader.IsDBNull(reader.GetOrdinal("MaLoaiSP"))) entity.MaLoaiSP = reader.GetString(reader.GetOrdinal("MaLoaiSP"));
                    if (reader.HasColumn("TenLoai") && !reader.IsDBNull(reader.GetOrdinal("TenLoai"))) entity.TenLoai = reader.GetString(reader.GetOrdinal("TenLoai"));
                    if (reader.HasColumn("GhiChu") && !reader.IsDBNull(reader.GetOrdinal("GhiChu"))) entity.GhiChu = reader.GetString(reader.GetOrdinal("GhiChu"));
                    list.Add(entity);
                }
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi lấy danh sách loại sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lấy danh sách loại sản phẩm: {ex.Message}", ex);
            }
            finally
            {
                reader?.Close(); // Đóng SqlDataReader để giải phóng tài nguyên
            }
            return list;
        }

        public List<SanPham> SearchSanPham(string keyword, string maLoaiSP = null, int trangThai = -1)
        {
            try
            {
                string sql = "SELECT MaSanPham, TenSanPham, MaLoaiSP, MoTa, HinhAnh, GiaSi, GiaLe, DonVi, TrangThai FROM SanPham WHERE 1=1";
                List<object> thamSo = new List<object>();
                int paramIndex = 0;

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += " AND (MaSanPham LIKE @" + paramIndex + " OR TenSanPham LIKE @" + paramIndex + ")";
                    thamSo.Add("%" + keyword.Trim() + "%");
                    paramIndex++;
                }

                if (!string.IsNullOrWhiteSpace(maLoaiSP))
                {
                    sql += " AND MaLoaiSP = @" + paramIndex;
                    thamSo.Add(maLoaiSP);
                    paramIndex++;
                }

                if (trangThai > -1)
                {
                    sql += " AND TrangThai = @" + paramIndex;
                    thamSo.Add(trangThai);
                    paramIndex++;
                }

                return SelectBySql(sql, thamSo);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi tìm kiếm sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm sản phẩm: " + ex.Message, ex);
            }
        }

        public List<SanPham> SelectByKho(string maKho)
        {
            if (string.IsNullOrWhiteSpace(maKho))
                return new List<SanPham>();
            string sql = @"
                SELECT
                    sp.MaSanPham,
                    sp.TenSanPham,
                    sp.MaLoaiSP,
                    sp.MoTa,
                    sp.HinhAnh,
                    sp.GiaSi,
                    sp.GiaLe,
                    sp.DonVi,
                    sp.TrangThai,
                    kh.SoLuong AS SoLuongTon -- Đổi từ tk.SoLuong thành kh.SoLuong và alias thành SoLuongTon
                FROM SanPham sp
                INNER JOIN KhoHang kh ON sp.MaSanPham = kh.MaSanPham -- Đổi từ TonKho tk thành KhoHang kh
                WHERE kh.MaKho = @0"; // Đổi từ tk.MaKho thành kh.MaKho
            return SelectBySql(sql, new List<object> { maKho });
        }

        public List<SanPham> GetProductsBySupplier(string maNCC)
        {
            List<SanPham> lstSanPham = new List<SanPham>();
            List<object> args = new List<object> { maNCC ?? (object)DBNull.Value };

            SqlCommand cmd = DBUtil.GetCommand("sp_GetProductsBySupplier", args, CommandType.StoredProcedure);
            SqlDataReader reader = null;

            try
            {
                cmd.Connection.Open(); // <-- Đã thêm dòng này để mở kết nối
                reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lstSanPham.Add(new SanPham
                    {
                        MaSanPham = reader["MaSanPham"].ToString(),
                        TenSanPham = reader["TenSanPham"].ToString(),
                        MaLoaiSP = reader["MaLoaiSP"].ToString(),
                        MoTa = reader["MoTa"].ToString(),
                        HinhAnh = reader["HinhAnh"].ToString(),
                        GiaSi = Convert.ToDecimal(reader["GiaSi"]),
                        GiaLe = Convert.ToDecimal(reader["GiaLe"]),
                        DonVi = reader["DonVi"].ToString(),
                        TrangThai = Convert.ToBoolean(reader["TrangThai"]),
                        SoLuongTon = Convert.ToInt32(reader["SoLuongTon"])
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi lấy sản phẩm theo nhà cung cấp: " + ex.Message);
                throw new Exception("Lỗi khi lấy sản phẩm theo nhà cung cấp: " + ex.Message, ex);
            }
            finally
            {
                reader?.Close();
                if (cmd.Connection.State == ConnectionState.Open)
                {
                    cmd.Connection.Close();
                }
            }
            return lstSanPham;
        }

        // Thêm hàm này để tìm sản phẩm theo tên và mã loại.
        // Hàm này giúp kiểm tra xem sản phẩm đã tồn tại hay chưa.
        public SanPham FindSanPhamByNameAndLoai(string tenSanPham, string maLoaiSP)
        {
            string sql = "SELECT * FROM SanPham WHERE TenSanPham = @0 AND MaLoaiSP = @1";
            List<object> args = new List<object> { tenSanPham, maLoaiSP };
            var result = SelectBySql(sql, args);
            return result.FirstOrDefault();
        }

        // Thêm hàm này để chèn nhiều sản phẩm mới
        public bool InsertRange(List<SanPham> listSanPham)
        {
            if (listSanPham == null || listSanPham.Count == 0)
                return false;

            using (SqlConnection conn = new SqlConnection(DBUtil.connString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    foreach (var sp in listSanPham)
                    {
                        // Sử dụng câu lệnh INSERT bạn đã có
                        string sql = @"INSERT INTO SanPham (MaSanPham, TenSanPham, MaLoaiSP, MoTa, HinhAnh, GiaSi, GiaLe, DonVi, TrangThai)
                               VALUES (@0, @1, @2, @3, @4, @5, @6, @7, @8)";

                        SqlCommand cmd = new SqlCommand(sql, conn, transaction);
                        cmd.Parameters.AddWithValue("@0", sp.MaSanPham);
                        cmd.Parameters.AddWithValue("@1", sp.TenSanPham);
                        cmd.Parameters.AddWithValue("@2", sp.MaLoaiSP);
                        cmd.Parameters.AddWithValue("@3", (object)sp.MoTa ?? string.Empty);
                        cmd.Parameters.AddWithValue("@4", (object)sp.HinhAnh ?? string.Empty);
                        cmd.Parameters.AddWithValue("@5", sp.GiaSi);
                        cmd.Parameters.AddWithValue("@6", sp.GiaLe);
                        cmd.Parameters.AddWithValue("@7", (object)sp.DonVi ?? string.Empty);
                        cmd.Parameters.AddWithValue("@8", sp.TrangThai);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw; // Ném lại ngoại lệ để lớp BLL xử lý
                }
            }
        }


    }
    }




public static class DataReaderExtensions
{
    public static bool HasColumn(this SqlDataReader reader, string columnName)
    {
        if (reader == null) throw new ArgumentNullException(nameof(reader));
        if (string.IsNullOrEmpty(columnName)) throw new ArgumentNullException(nameof(columnName));

        for (int i = 0; i < reader.FieldCount; i++)
        {
            if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }
}