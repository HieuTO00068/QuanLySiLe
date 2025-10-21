using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DAL_QuanLySiLe
{
    public class DALThongKe
    {
        public List<ThongKeTheoLoaiSP> GetThongKeTheoLoaiSP(DateTime? startDate, DateTime? endDate, string? maLoaiSP)
        {
            List<ThongKeTheoLoaiSP> listThongKe = new List<ThongKeTheoLoaiSP>();
            string sql = "sp_ThongKeDoanhThuTheoLoaiSanPham";
            List<object> args = new List<object>(); // Use List<object>

            // Ensure parameter order matches @0, @1, @2 in the Stored Procedure
            // and add only the VALUE of the parameter, not a SqlParameter object
            args.Add(startDate.HasValue ? (object)startDate.Value : DBNull.Value); // @0: NgayBatDau
            args.Add(endDate.HasValue ? (object)endDate.Value : DBNull.Value);   // @1: NgayKetThuc
            args.Add(string.IsNullOrEmpty(maLoaiSP) ? (object)DBNull.Value : maLoaiSP); // @2: MaLoaiSP

            SqlDataReader reader = null;
            try
            {
                reader = DBUtil.Query(sql, args, CommandType.StoredProcedure);
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        listThongKe.Add(new ThongKeTheoLoaiSP
                        {
                            MaLoaiSP = reader["MaLoaiSP"] as string,
                            TenLoai = reader["TenLoai"] as string,
                            SanPham = reader["SanPham"] as string ?? string.Empty,
                            NgayBan = reader["NgayBan"] as string ?? string.Empty,
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            SoLuongPhieu = Convert.ToInt32(reader["SoLuongPhieu"]),
                            TongTien = reader["TongTien"] as string ?? string.Empty,
                            DaThanhToan = reader["DaThanhToan"] as string ?? string.Empty
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DALThongKe.GetThongKeTheoLoaiSP: {ex.Message}");
                throw;
            }
            finally
            {
                if (reader != null && !reader.IsClosed) { reader.Close(); }
            }
            return listThongKe;
        }

        public List<ThongKeTheoNhanVien> GetThongKeTheoNhanVien(DateTime? startDate, DateTime? endDate, string? maNhanVien)
        {
            List<ThongKeTheoNhanVien> listThongKe = new List<ThongKeTheoNhanVien>();
            string sql = "sp_ThongKeDoanhThuTheoNhanVien";
            List<object> args = new List<object>(); // Use List<object>

            // Ensure parameter order matches @0, @1, @2 in the Stored Procedure
            args.Add(startDate.HasValue ? (object)startDate.Value : DBNull.Value); // @0: NgayBatDau
            args.Add(endDate.HasValue ? (object)endDate.Value : DBNull.Value);   // @1: NgayKetThuc
            args.Add(string.IsNullOrEmpty(maNhanVien) ? (object)DBNull.Value : maNhanVien); // @2: MaNhanVien

            SqlDataReader reader = null;
            try
            {
                reader = DBUtil.Query(sql, args, CommandType.StoredProcedure);
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        listThongKe.Add(new ThongKeTheoNhanVien
                        {
                            MaNhanVien = reader["MaNhanVien"] as string,
                            HoTen = reader["HoTen"] as string,
                            SanPham = reader["SanPham"] as string ?? string.Empty,
                            NgayBan = reader["NgayBan"] as string ?? string.Empty,
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            SoLuongPhieu = Convert.ToInt32(reader["SoLuongPhieu"]),
                            TongTien = reader["TongTien"] as string ?? string.Empty,
                            DaThanhToan = reader["DaThanhToan"] as string ?? string.Empty
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DALThongKe.GetThongKeTheoNhanVien: {ex.Message}");
                throw;
            }
            finally
            {
                if (reader != null && !reader.IsClosed) { reader.Close(); }
            }
            return listThongKe;
        }
        public List<ThongKeTheoChiNhanh> GetThongKeTheoChiNhanh(DateTime? startDate, DateTime? endDate, string? maChiNhanh)
        {
            List<ThongKeTheoChiNhanh> listThongKe = new List<ThongKeTheoChiNhanh>();
            string sql = "sp_ThongKeDoanhThuTheoChiNhanh"; // Stored Procedure Name
            List<object> args = new List<object>(); // Use List<object>

            // Ensure parameter order matches @0, @1, @2 in the Stored Procedure
            // and add only the VALUE of the parameter, not a SqlParameter object
            args.Add(startDate.HasValue ? (object)startDate.Value : DBNull.Value);     // @0: NgayBatDau
            args.Add(endDate.HasValue ? (object)endDate.Value : DBNull.Value);       // @1: NgayKetThuc
            args.Add(string.IsNullOrEmpty(maChiNhanh) ? (object)DBNull.Value : maChiNhanh); // @2: MaKho

            SqlDataReader reader = null;
            try
            {
                reader = DBUtil.Query(sql, args, CommandType.StoredProcedure);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        listThongKe.Add(new ThongKeTheoChiNhanh
                        {
                            MaKho = reader["MaKho"] as string,
                            TenKho = reader["TenKho"] as string,
                            SanPham = reader["SanPham"] as string ?? string.Empty,
                            NgayBan = reader["NgayBan"] as string ?? string.Empty,
                            SoLuong = Convert.ToInt32(reader["SoLuong"]),
                            SoLuongPhieu = Convert.ToInt32(reader["SoLuongPhieu"]),
                            TongTien = reader["TongTien"] as string ?? string.Empty,
                            DaThanhToan = reader["DaThanhToan"] as string ?? string.Empty
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DALThongKe.GetThongKeTheoChiNhanh: {ex.Message}");
                throw;
            }
            finally
            {
                if (reader != null && !reader.IsClosed)
                {
                    reader.Close();
                }
            }
            return listThongKe;
        }
    }
}
