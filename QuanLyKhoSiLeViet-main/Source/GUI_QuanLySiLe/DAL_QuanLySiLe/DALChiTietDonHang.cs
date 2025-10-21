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
    public class DALChiTietDonHang
    {
        private static readonly object _lockChiTietPhieuGiaoDichKho = new object();
        public string generateMaChiTietDonHang()
        {
            string prefix = "CTDH";
            string sql = $"SELECT MAX(CAST(SUBSTRING(MaChiTietDH, {prefix.Length + 1}, 4) AS INT)) FROM ChiTietDonHang WHERE MaChiTietDH LIKE '{prefix}[0-9][0-9][0-9][0-9]'";
            List<object> thamSo = new List<object>();
            int currentNumber = 0;

            try
            {
                object result = DBUtil.ScalarQuery(sql, thamSo);
                if (result != DBNull.Value && result != null)
                {
                    if (!int.TryParse(result.ToString(), out currentNumber))
                    {
                        Console.WriteLine("Warning: Could not parse max MaChiTietDH number. Resetting to 0.");
                        currentNumber = 0;
                    }
                }

                int newNumber = currentNumber + 1;
                return $"{prefix}{newNumber:D4}";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tạo mã chi tiết đơn hàng: " + ex.Message);
                return $"{prefix}0001";
            }
        }

        public List<ChiTietDonHang> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            List<ChiTietDonHang> list = new List<ChiTietDonHang>();
            SqlDataReader reader = null;
            try
            {
                reader = DBUtil.Query(sql, args, cmdType);
                while (reader.Read())
                {
                    ChiTietDonHang entity = new ChiTietDonHang();
                    entity.MaChiTietDH = reader["MaChiTietDH"].ToString();
                    entity.MaDonHang = reader["MaDonHang"].ToString();
                    entity.MaSanPham = reader["MaSanPham"].ToString();
                    entity.SoLuong = reader.GetInt32(reader.GetOrdinal("SoLuong"));
                    entity.DonGia = reader.GetDecimal(reader.GetOrdinal("DonGia"));

                    // Sửa đổi để xử lý giá trị GiamGia có thể là NULL
                    int giamGiaOrdinal = reader.GetOrdinal("GiamGia");
                    if (!reader.IsDBNull(giamGiaOrdinal))
                    {
                        entity.GiamGia = reader.GetDecimal(giamGiaOrdinal);
                    }
                    else
                    {
                        entity.GiamGia = null; // Gán null nếu giá trị trong DB là NULL
                    }

                    list.Add(entity);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Lỗi trong SelectBySql (DALChiTietDonHang): {e.Message}");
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

        public List<ChiTietDonHang> selectChiTietByMaPhieu(string maPhieu)
        {
            string sql = @"SELECT MaChiTietDH, MaDonHang, MaSanPham, SoLuong, DonGia, GiamGia
                            FROM ChiTietDonHang
                            WHERE MaDonHang = @0";
            List<object> thamSo = new List<object>();
            thamSo.Add(maPhieu);
            return SelectBySql(sql, thamSo);
        }

        public string insertChiTiet(ChiTietDonHang ct)
        {
            string result = "";
            try
            {
                string sql = @"INSERT INTO ChiTietDonHang (MaChiTietDH, MaDonHang, MaSanPham, SoLuong, DonGia, GiamGia)
                                 VALUES (@0, @1, @2, @3, @4, @5)";
                List<object> thamSo = new List<object>();
                thamSo.Add(ct.MaChiTietDH);
                thamSo.Add(ct.MaDonHang);
                thamSo.Add(ct.MaSanPham);
                thamSo.Add(ct.SoLuong);
                thamSo.Add(ct.DonGia);
                // Sửa đổi để xử lý GiamGia có thể là null khi thêm vào DB
                thamSo.Add(ct.GiamGia.HasValue ? (object)ct.GiamGia.Value : DBNull.Value); // Sử dụng DBNull.Value nếu GiamGia là null

                DBUtil.Update(sql, thamSo);
                result = "";
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    result = $"Mã chi tiết đơn hàng '{ct.MaChiTietDH}' đã tồn tại.";
                }
                else if (sqlEx.Number == 547)
                {
                    result = $"Không thể thêm chi tiết đơn hàng. Mã đơn hàng '{ct.MaDonHang}' hoặc mã sản phẩm '{ct.MaSanPham}' không tồn tại.";
                }
                else
                {
                    result = $"Lỗi SQL khi thêm chi tiết đơn hàng: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
                }
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi không mong muốn khi thêm chi tiết đơn hàng: {e.Message}";
            }
            return result;
        }

        public string updateSoluong(ChiTietDonHang ct)
        {
            string result = "";
            try
            {
                string sql = @"UPDATE ChiTietDonHang
                               SET SoLuong = @0, DonGia = @1, GiamGia = @2";
                List<object> thamSo = new List<object>();
                thamSo.Add(ct.SoLuong);
                thamSo.Add(ct.DonGia);
                // Sửa đổi để xử lý GiamGia có thể là null khi cập nhật DB
                thamSo.Add(ct.GiamGia.HasValue ? (object)ct.GiamGia.Value : DBNull.Value); // Sử dụng DBNull.Value nếu GiamGia là null

                sql += " WHERE MaChiTietDH = @3";
                thamSo.Add(ct.MaChiTietDH);

                DBUtil.Update(sql, thamSo);
                result = "";
            }
            catch (SqlException sqlEx)
            {
                result = $"Lỗi SQL khi cập nhật chi tiết đơn hàng: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi khi cập nhật chi tiết đơn hàng: {e.Message}";
            }
            return result;
        }

        public string deleteChiTietPhieu(string Id)
        {
            string result = "";
            try
            {
                string sql = @"DELETE FROM ChiTietDonHang
                                 WHERE MaChiTietDH = @0";
                List<object> thamSo = new List<object>();
                thamSo.Add(Id);
                DBUtil.Update(sql, thamSo);
                result = "";
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547)
                {
                    result = $"Không thể xóa chi tiết đơn hàng '{Id}' vì có dữ liệu liên quan.";
                }
                else
                {
                    result = $"Lỗi SQL khi xóa chi tiết đơn hàng: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
                }
            }
            catch (Exception e)
            {
                result = $"Đã xảy ra lỗi không mong muốn khi xóa chi tiết đơn hàng: {e.Message}";
            }
            return result;
        }

        public List<ChiTietDonHang> timkiemChiTietDonHang(string maDonHang, string maSanPham)
        {
            List<ChiTietDonHang> lstChiTiet = new List<ChiTietDonHang>();
            try
            {
                string sql = @"SELECT MaChiTietDH, MaDonHang, MaSanPham, SoLuong, DonGia, GiamGia
                                 FROM ChiTietDonHang
                                 WHERE MaDonHang = @0 AND MaSanPham = @1";
                List<object> thamSo = new List<object>();
                thamSo.Add(maDonHang);
                thamSo.Add(maSanPham);
                lstChiTiet = SelectBySql(sql, thamSo);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Lỗi khi tìm kiếm chi tiết đơn hàng: {e.Message}");
                throw;
            }
            return lstChiTiet;
        }

        public ChiTietDonHang GetById(string maChiTietDH)
        {
            try
            {
                string sql = $"SELECT MaChiTietDH, MaDonHang, MaSanPham, SoLuong, DonGia, GiamGia FROM ChiTietDonHang WHERE MaChiTietDH = @0";
                List<object> parameters = new List<object> { maChiTietDH };
                List<ChiTietDonHang> list = SelectBySql(sql, parameters);
                return list.FirstOrDefault();
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi lấy chi tiết đơn hàng theo mã: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy chi tiết đơn hàng theo mã: " + ex.Message, ex);
            }
        }
    }
}
