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
    public class DALKhoHang
    {
        
            public List<KhoHang> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
            {
                List<KhoHang> list = new List<KhoHang>();
                SqlDataReader reader = null; // Khai báo reader ở ngoài try để đảm bảo finally có thể đóng nó
                try
                {
                    reader = DBUtil.Query(sql, args, cmdType); // Truyền cmdType vào DBUtil.Query
                    while (reader.Read())
                    {
                        KhoHang entity = new KhoHang();
                        entity.MaKho = reader["MaKho"].ToString();
                        entity.TenKho = reader["TenKho"].ToString();
                        entity.DiaChi = reader.IsDBNull(reader.GetOrdinal("DiaChi")) ? null : reader["DiaChi"].ToString();
                    entity.MaSanPham = reader["MaSanPham"].ToString();
                    entity.SoLuong = reader.GetInt32(reader.GetOrdinal("SoLuong"));
                    entity.NgayCapNhat = reader.GetDateTime(reader.GetOrdinal("NgayCapNhat"));
                    entity.TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai")); 
                    list.Add(entity);
                    }
                }
                catch (Exception e)
                {
                    // Nên log lỗi ở đây thay vì chỉ ném lại
                    Console.WriteLine($"Lỗi trong SelectBySql (DALKhoHang): {e.Message}");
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

            public List<KhoHang> SelectAll()
            {
                string sql = @"SELECT MaKho, TenKho, DiaChi, MaSanPham, SoLuong, NgayCapNhat, TrangThai
                           FROM KhoHang";
                return SelectBySql(sql, new List<object>());
            }

            public string insertKH(KhoHang kh) // Thay đổi kiểu trả về thành string
            {
                string result = ""; // Biến để lưu kết quả hoặc thông báo lỗi
                try
                {
                    string sql = @"INSERT INTO KhoHang (MaKho, TenKho, DiaChi, MaSanPham, SoLuong, NgayCapNhat, TrangThai)
                               VALUES (@0, @1, @2, @3, @4, @5, @6)";
                    List<object> thamSo = new List<object>();
                    thamSo.Add(kh.MaKho);
                    thamSo.Add(kh.TenKho);
                    // Xử lý DiaChi: nếu là null hoặc chuỗi rỗng, truyền DBNull.Value
                    thamSo.Add(string.IsNullOrEmpty(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi);
                thamSo.Add(kh.MaSanPham);
                thamSo.Add(kh.SoLuong);
                thamSo.Add(kh.NgayCapNhat);
                thamSo.Add(kh.TrangThai);

                DBUtil.Update(sql, thamSo);
                    result = ""; // Thành công, trả về chuỗi rỗng
                }
                catch (SqlException sqlEx)
                {
                    if (sqlEx.Number == 2627 || sqlEx.Number == 2601) // Lỗi trùng khóa chính (Primary Key Violation)
                    {
                        result = $"Mã kho '{kh.MaKho}' đã tồn tại. Vui lòng sử dụng mã khác.";
                    }
                    else
                    {
                        result = $"Lỗi SQL khi thêm kho hàng: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
                    }
                }
                catch (Exception e)
                {
                    result = $"Đã xảy ra lỗi không mong muốn khi thêm kho hàng: {e.Message}";
                }
                return result;
            }

            public List<KhoHang> Search(string keyword)
            {
                try
                {
                    // Có thể mở rộng tìm kiếm theo MaKho nữa
                    string sql = $"SELECT MaKho, TenKho, DiaChi, MaSanPham, SoLuong, NgayCapNhat, TrangThai FROM KhoHang WHERE TenKho LIKE @0 OR MaKho LIKE @0";
                    List<object> parameters = new List<object> { "%" + keyword + "%" };
                    return SelectBySql(sql, parameters);
                }
                catch (SqlException sqlEx)
                {
                    throw new Exception($"Lỗi SQL khi tìm kiếm kho hàng: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi khi tìm kiếm kho hàng: " + ex.Message, ex);
                }
            }

            public string updateKH(KhoHang kh) // Thay đổi kiểu trả về thành string
            {
            string result = "";
            try
            {
                string sql = @"UPDATE KhoHang
                       SET TenKho = @1, DiaChi = @2, MaSanPham = @3, SoLuong = @4, NgayCapNhat = @5, TrangThai = @6
                       WHERE MaKho = @0";
                List<object> thamSo = new List<object>();
                thamSo.Add(kh.MaKho);
                thamSo.Add(kh.TenKho);
                // Xử lý DiaChi: nếu là null hoặc chuỗi rỗng, truyền DBNull.Value
                thamSo.Add(string.IsNullOrEmpty(kh.DiaChi) ? (object)DBNull.Value : kh.DiaChi);
                thamSo.Add(kh.MaSanPham);
                thamSo.Add(kh.SoLuong);
                thamSo.Add(kh.NgayCapNhat);
                thamSo.Add(kh.TrangThai);

                DBUtil.Update(sql, thamSo);
                result = ""; // Thành công
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi khi cập nhật kho hàng: {e.Message}";
            }
            return result;
        }

            public string deleteKH(string maKH) // Thay đổi kiểu trả về thành string
            {
                string result = "";
                try
                {
                    string sql = "DELETE FROM KhoHang WHERE MaKho = @0";
                    List<object> thamSo = new List<object>();
                    thamSo.Add(maKH);
                    DBUtil.Update(sql, thamSo);
                    result = ""; // Thành công
                }
                catch (Exception e)
                {
                    result = $"Đã xảy ra lỗi khi xóa kho hàng: {e.Message}";
                }
                return result;
            }

            public string generateMaKhoHang()
            {
                string prefix = "KH";
                // Lấy phần số lớn nhất, giả định MaKho luôn có dạng KH + 4 chữ số
                string sql = $"SELECT MAX(CAST(SUBSTRING(MaKho, {prefix.Length + 1}, 4) AS INT)) FROM KhoHang WHERE MaKho LIKE '{prefix}[0-9][0-9][0-9][0-9]'";
                List<object> thamSo = new List<object>();
                int currentNumber = 0; // Khởi tạo giá trị mặc định

                try
                {
                    object result = DBUtil.ScalarQuery(sql, thamSo);
                    if (result != DBNull.Value && result != null)
                    {
                        // Chắc chắn parse được, nếu không sẽ là 0
                        if (!int.TryParse(result.ToString(), out currentNumber))
                        {
                            // Xử lý trường hợp không parse được (ví dụ: dữ liệu không đúng định dạng)
                            // Có thể log lỗi ở đây hoặc throw một Exception mới nếu muốn
                            Console.WriteLine("Warning: Could not parse max MaKho number. Resetting to 0.");
                            currentNumber = 0;
                        }
                    }

                    int newNumber = currentNumber + 1;
                    return $"{prefix}{newNumber:D4}"; // Format thành 4 chữ số (ví dụ KH0001)
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi tạo mã kho hàng: " + ex.Message);
                    return $"{prefix}0001"; // Trả về mã mặc định nếu có lỗi
                }
            }

            public KhoHang GetById(string maKH)
            {
                try
                {
                    string sql = $"SELECT MaKho, TenKho, DiaChi, MaSanPham, SoLuong, NgayCapNhat, TrangThai FROM KhoHang WHERE MaKho = @0";
                    List<object> parameters = new List<object> { maKH };
                    List<KhoHang> list = SelectBySql(sql, parameters);
                    return list.FirstOrDefault();
                }
                catch (SqlException sqlEx)
                {
                    // Sửa thông báo lỗi cho phù hợp với KhoHang
                    throw new Exception($"Lỗi SQL khi lấy kho hàng theo mã: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
                }
                catch (Exception ex)
                {
                    // Sửa thông báo lỗi cho phù hợp với KhoHang
                    throw new Exception("Lỗi khi lấy kho hàng theo mã: " + ex.Message, ex);
                }
            }
        }
    }

