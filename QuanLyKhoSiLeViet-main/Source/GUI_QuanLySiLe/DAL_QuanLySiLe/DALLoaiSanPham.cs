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
    public class DALLoaiSanPham
    {
        private const string TableName = "LoaiSanPham";

        public List<LoaiSanPham> SelectBySql(string sql, List<object> args)
        {
            List<LoaiSanPham> list = new List<LoaiSanPham>();
            SqlDataReader reader = null;
            try
            {
                reader = DBUtil.Query(sql, args);
                if (reader == null) throw new Exception("Không thể truy vấn dữ liệu từ cơ sở dữ liệu.");
                while (reader.Read())
                {
                    LoaiSanPham entity = new LoaiSanPham();
                    if (reader.HasColumn("MaLoaiSP") && !reader.IsDBNull(reader.GetOrdinal("MaLoaiSP")))
                        entity.MaLoaiSP = reader.GetString(reader.GetOrdinal("MaLoaiSP")) ?? string.Empty;
                    if (reader.HasColumn("TenLoai") && !reader.IsDBNull(reader.GetOrdinal("TenLoai")))
                        entity.TenLoai = reader.GetString(reader.GetOrdinal("TenLoai")) ?? string.Empty;
                    if (reader.HasColumn("GhiChu") && !reader.IsDBNull(reader.GetOrdinal("GhiChu")))
                        entity.GhiChu = reader.GetString(reader.GetOrdinal("GhiChu")) ?? string.Empty;
                    if (reader.HasColumn("TrangThai") && !reader.IsDBNull(reader.GetOrdinal("TrangThai")))
                        entity.TrangThai = reader.GetBoolean(reader.GetOrdinal("TrangThai"));
                    list.Add(entity);
                }
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi truy vấn danh sách loại sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn danh sách loại sản phẩm: " + ex.Message, ex);
            }
            finally
            {
                reader?.Close();
            }
            return list;
        }

        public List<LoaiSanPham> SelectAll()
        {
            string sql = $"SELECT MaLoaiSP, TenLoai, GhiChu, TrangThai FROM {TableName}";
            return SelectBySql(sql, new List<object>());
        }

        public string GenerateMaLoaiSanPham()
        {
            try
            {
                string prefix = "LSP";
                string sql = $"SELECT MAX(MaLoaiSP) FROM {TableName}";
                List<object> parameters = new List<object>();
                object result = DBUtil.ScalarQuery(sql, parameters);
                if (result != null && result != DBNull.Value && result.ToString().StartsWith(prefix))
                {
                    string maxCode = result.ToString().Substring(3);
                    if (int.TryParse(maxCode, out int maxNumber))
                    {
                        int newNumber = maxNumber + 1;
                        return $"{prefix}{newNumber:D3}";
                    }
                }
                return $"{prefix}001";
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi tạo mã loại sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã loại sản phẩm: " + ex.Message, ex);
            }
        }

        public void InsertLoaiSanPham(LoaiSanPham loaiSP)
        {
            if (loaiSP == null) throw new ArgumentNullException(nameof(loaiSP), "Loại sản phẩm không được null");
            if (string.IsNullOrEmpty(loaiSP.MaLoaiSP)) throw new ArgumentException("Mã loại sản phẩm không được để trống", nameof(loaiSP.MaLoaiSP));
            if (string.IsNullOrEmpty(loaiSP.TenLoai)) throw new ArgumentException("Tên loại sản phẩm không được để trống", nameof(loaiSP.TenLoai));
            try
            {
                string sql = $"INSERT INTO {TableName} (MaLoaiSP, TenLoai, GhiChu, TrangThai) VALUES (@0, @1, @2, @3)";
                List<object> parameters = new List<object>
                {
                    loaiSP.MaLoaiSP,
                    loaiSP.TenLoai,
                    loaiSP.GhiChu ?? (object)DBNull.Value,
                    loaiSP.TrangThai
                };
                DBUtil.Update(sql, parameters);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi thêm loại sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm loại sản phẩm: " + ex.Message, ex);
            }
        }

        public void UpdateLoaiSanPham(LoaiSanPham loaiSP)
        {
            if (loaiSP == null) throw new ArgumentNullException(nameof(loaiSP), "Loại sản phẩm không được null");
            if (string.IsNullOrEmpty(loaiSP.MaLoaiSP)) throw new ArgumentException("Mã loại sản phẩm không được để trống", nameof(loaiSP.MaLoaiSP));
            if (string.IsNullOrEmpty(loaiSP.TenLoai)) throw new ArgumentException("Tên loại sản phẩm không được để trống", nameof(loaiSP.TenLoai));
            try
            {
                string sql = $"UPDATE {TableName} SET TenLoai = @1, GhiChu = @2, TrangThai = @3 WHERE MaLoaiSP = @0";
                List<object> parameters = new List<object>
                {
                    loaiSP.MaLoaiSP,
                    loaiSP.TenLoai,
                    loaiSP.GhiChu ?? (object)DBNull.Value,
                    loaiSP.TrangThai
                };
                DBUtil.Update(sql, parameters);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi cập nhật loại sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật loại sản phẩm: " + ex.Message, ex);
            }
        }

        public void DeleteLoaiSanPham(string maLoai)
        {
            if (string.IsNullOrEmpty(maLoai)) throw new ArgumentException("Mã loại sản phẩm không được để trống", nameof(maLoai));
            try
            {
                string sql = $"DELETE FROM {TableName} WHERE MaLoaiSP = @0";
                List<object> parameters = new List<object> { maLoai };
                DBUtil.Update(sql, parameters);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi xóa loại sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa loại sản phẩm: " + ex.Message, ex);
            }
        }

        public List<LoaiSanPham> Search(string keyword)
        {
            try
            {
                string sql = $"SELECT MaLoaiSP, TenLoai, GhiChu, TrangThai FROM {TableName} WHERE TenLoai LIKE @0";
                List<object> parameters = new List<object> { "%" + keyword + "%" };
                return SelectBySql(sql, parameters);
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi tìm kiếm loại sản phẩm: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm loại sản phẩm: " + ex.Message, ex);
            }
        }

        public LoaiSanPham GetById(string maLoai)
        {
            try
            {
                string sql = $"SELECT MaLoaiSP, TenLoai, GhiChu, TrangThai FROM {TableName} WHERE MaLoaiSP = @0";
                List<object> parameters = new List<object> { maLoai };
                List<LoaiSanPham> list = SelectBySql(sql, parameters);
                return list.FirstOrDefault();
            }
            catch (SqlException sqlEx)
            {
                throw new Exception($"Lỗi SQL khi lấy loại sản phẩm theo mã: {sqlEx.Message} (Mã lỗi: {sqlEx.Number})", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy loại sản phẩm theo mã: " + ex.Message, ex);
            }
        }
    }
}