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

    public class DALChuongTrinhKhuyenMai
    {
        public List<ChuongTrinhKhuyenMai> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            List<ChuongTrinhKhuyenMai> list = new List<ChuongTrinhKhuyenMai>();
            try
            {
                SqlDataReader reader = DBUtil.Query(sql, args, cmdType); // Pass cmdType to DBUtil.Query
                while (reader.Read())
                {
                    ChuongTrinhKhuyenMai entity = new ChuongTrinhKhuyenMai();
                    entity.MaKhuyenMai = reader["MaKhuyenMai"].ToString();
                    entity.TenChuongTrinh = reader["TenChuongTrinh"].ToString();
                    // Đảm bảo xử lý DBNull cho MoTa và DieuKienApDung khi đọc từ DB
                    entity.MoTa = reader.IsDBNull(reader.GetOrdinal("MoTa")) ? null : reader["MoTa"].ToString();
                    entity.NgayBatDau = reader.GetDateTime(reader.GetOrdinal("NgayBatDau"));
                    entity.NgayKetThuc = reader.GetDateTime(reader.GetOrdinal("NgayKetThuc"));
                    entity.PhanTramGiam = reader.IsDBNull(reader.GetOrdinal("PhanTramGiam")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("PhanTramGiam"));
                    entity.GiaTriGiamToiDa = reader.IsDBNull(reader.GetOrdinal("GiaTriGiamToiDa")) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal("GiaTriGiamToiDa"));
                    // Đảm bảo xử lý DBNull cho DieuKienApDung khi đọc từ DB
                    entity.DieuKienApDung = reader.IsDBNull(reader.GetOrdinal("DieuKienApDung")) ? null : reader["DieuKienApDung"].ToString();
                    entity.TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    list.Add(entity);
                }
            }
            catch (Exception e)
            {
                // Nên log lỗi ở đây thay vì chỉ ném lại
                Console.WriteLine($"Lỗi trong SelectBySql: {e.Message}");
                throw; // Ném lại để lớp trên xử lý
            }
            return list;
        }

        public List<ChuongTrinhKhuyenMai> Search(string keyword)
        {
            try
            {
                string sql = $"SELECT MaKhuyenMai, TenChuongTrinh, MoTa, NgayBatDau, NgayKetThuc, PhanTramGiam, GiaTriGiamToiDa, DieuKienApDung, TrangThai FROM ChuongTrinhKhuyenMai WHERE TenChuongTrinh LIKE @0";
                List<object> parameters = new List<object> { "%" + keyword + "%" };
                return SelectBySql(sql, parameters);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi tìm kiếm chương trình khuyến mãi: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm chương trình khuyến mãi: " + ex.Message, ex);
            }
        }

        public List<ChuongTrinhKhuyenMai> SelectAll(int trangThai = -1)
        {
            string sql = "SELECT * FROM ChuongTrinhKhuyenMai";

            List<object> p = new List<object>();
            if (trangThai > -1)
            {
                sql += " WHERE TrangThai = @0";
                p.Add(trangThai);
            }
            return SelectBySql(sql, p, CommandType.Text);
        }

        public string insertKM(ChuongTrinhKhuyenMai km) // Thay đổi kiểu trả về thành string để trả về thông báo lỗi
        {
            try
            {
                string sql = @"INSERT INTO ChuongTrinhKhuyenMai (MaKhuyenMai, TenChuongTrinh, MoTa, NgayBatDau, NgayKetThuc, PhanTramGiam, GiaTriGiamToiDa, DieuKienApDung, TrangThai)
                                VALUES (@0, @1, @2, @3, @4, @5, @6, @7, @8)";
                List<object> thamSo = new List<object>();
                thamSo.Add(km.MaKhuyenMai);
                thamSo.Add(km.TenChuongTrinh);
                // Xử lý MoTa: nếu là null hoặc rỗng, truyền DBNull.Value
                thamSo.Add(string.IsNullOrEmpty(km.MoTa) ? (object)DBNull.Value : km.MoTa);
                thamSo.Add(km.NgayBatDau);
                thamSo.Add(km.NgayKetThuc);
                // Xử lý PhanTramGiam: nếu là null, truyền DBNull.Value
                thamSo.Add(km.PhanTramGiam.HasValue ? (object)km.PhanTramGiam.Value : DBNull.Value);
                // Xử lý GiaTriGiamToiDa: nếu là null, truyền DBNull.Value
                thamSo.Add(km.GiaTriGiamToiDa.HasValue ? (object)km.GiaTriGiamToiDa.Value : DBNull.Value);
                // Xử lý DieuKienApDung: nếu là null hoặc rỗng, truyền DBNull.Value
                thamSo.Add(string.IsNullOrEmpty(km.DieuKienApDung) ? (object)DBNull.Value : km.DieuKienApDung);
                thamSo.Add(km.TrangThai);

                DBUtil.Update(sql, thamSo);
                return ""; // Thành công, trả về chuỗi rỗng
            }
            catch (SqlException sqlEx)
            {
                // Bắt lỗi SQL cụ thể để trả về thông báo rõ ràng hơn
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601) // Lỗi trùng khóa chính (Primary Key Violation)
                {
                    return $"Mã khuyến mãi '{km.MaKhuyenMai}' đã tồn tại. Vui lòng sử dụng mã khác.";
                }
                return $"Lỗi SQL khi thêm chương trình khuyến mãi: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})";
            }
            catch (Exception e)
            {
                // Bắt lỗi chung
                return $"Đã xảy ra lỗi không mong muốn khi thêm chương trình khuyến mãi: {e.Message}";
            }
        }

        public string updateKM(ChuongTrinhKhuyenMai km) // Thay đổi kiểu trả về thành string để trả về thông báo lỗi
        {
            try
            {
                string sql = @"UPDATE ChuongTrinhKhuyenMai
                                SET TenChuongTrinh = @1, MoTa = @2, NgayBatDau = @3, NgayKetThuc = @4, PhanTramGiam = @5, GiaTriGiamToiDa = @6, DieuKienApDung = @7, TrangThai = @8
                                WHERE MaKhuyenMai = @0";
                List<object> thamSo = new List<object>();
                thamSo.Add(km.MaKhuyenMai);
                thamSo.Add(km.TenChuongTrinh);
                thamSo.Add(string.IsNullOrEmpty(km.MoTa) ? (object)DBNull.Value : km.MoTa);
                thamSo.Add(km.NgayBatDau);
                thamSo.Add(km.NgayKetThuc);
                thamSo.Add(km.PhanTramGiam.HasValue ? (object)km.PhanTramGiam.Value : DBNull.Value);
                thamSo.Add(km.GiaTriGiamToiDa.HasValue ? (object)km.GiaTriGiamToiDa.Value : DBNull.Value);
                thamSo.Add(string.IsNullOrEmpty(km.DieuKienApDung) ? (object)DBNull.Value : km.DieuKienApDung);
                thamSo.Add(km.TrangThai);
                DBUtil.Update(sql, thamSo);
                return ""; // Thành công, trả về chuỗi rỗng
            }
            catch (Exception e)
            {
                return $"Đã xảy ra lỗi khi cập nhật chương trình khuyến mãi: {e.Message}";
            }
        }

        public string deleteKM(string maKM) // Thay đổi kiểu trả về thành string để trả về thông báo lỗi
        {
            try
            {
                string sql = "UPDATE ChuongTrinhKhuyenMai SET TrangThai = 0 WHERE MaKM = @0";
                List<object> thamSo = new List<object>();
                thamSo.Add(maKM);
                DBUtil.Update(sql, thamSo);
                return ""; // Thành công, trả về chuỗi rỗng
            }
            catch (Exception e)
            {
                return $"Đã xảy ra lỗi khi xóa chương trình khuyến mãi: {e.Message}";
            }
        }

        public string generateMaKhuyenMai()
        {
            string prefix = "KM";
            // Cần lấy phần số lớn nhất để đảm bảo thứ tự đúng, không chỉ là MAX theo chuỗi
            // Giả sử MaKhuyenMai luôn có dạng KM + 4 chữ số, ví dụ KM0001
            string sql = $"SELECT MAX(CAST(SUBSTRING(MaKhuyenMai, {prefix.Length + 1}, 4) AS INT)) FROM ChuongTrinhKhuyenMai WHERE MaKhuyenMai LIKE '{prefix}[0-9][0-9][0-9][0-9]'";

            List<object> thamSo = new List<object>();

            try
            {
                object result = DBUtil.ScalarQuery(sql, thamSo);
                int currentNumber = 0;

                if (result != DBNull.Value && result != null)
                {
                    int.TryParse(result.ToString(), out currentNumber);
                }

                int newNumber = currentNumber + 1;
                return $"{prefix}{newNumber:D4}"; // Format thành 4 chữ số (ví dụ KM0006)
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tạo mã khuyến mãi: " + ex.Message);
                return $"{prefix}0001";
            }
        }

        public ChuongTrinhKhuyenMai GetById(string maKM)
        {
            try
            {
                string sql = $"SELECT MaKhuyenMai, TenChuongTrinh, MoTa, NgayBatDau, NgayKetThuc, PhanTramGiam, GiaTriGiamToiDa, DieuKienApDung, TrangThai FROM ChuongTrinhKhuyenMai WHERE MaKhuyenMai = @0";
                List<object> parameters = new List<object> { maKM };
                List<ChuongTrinhKhuyenMai> list = SelectBySql(sql, parameters);
                return list.FirstOrDefault();
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi lấy chương trình khuyến mãi theo mã: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy chương trình khuyến mãi theo mã: " + ex.Message, ex);
            }
        }
    }
}
