using DTO_QuanLySiLe;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace DAL_QuanLySiLe
{
    public class DALChiTietPhieuGiaoDichKho
    {
        private static readonly object _lockChiTietPhieuGiaoDichKho = new object();
        public string generateMaChiTietPhieuGiaoDichKho()
        {
            lock (_lockChiTietPhieuGiaoDichKho)
            {
                string prefix = "CTPGD";

                // Sửa câu truy vấn để sử dụng tham số @0 và @1
                string sql = "SELECT MAX(CAST(SUBSTRING(MaChiTietGiaoDich, @0, LEN(MaChiTietGiaoDich) - @0 + 1) AS INT)) " +
                             "FROM ChiTietPhieuGiaoDichKho WHERE MaChiTietGiaoDich LIKE @1";

                List<object> parameters = new List<object>
        {
            prefix.Length + 1, // Tham số @0
            prefix + "%"       // Tham số @1
        };

                int currentNumber = 0;
                try
                {
                    object result = DBUtil.ScalarQuery(sql, parameters);

                    if (result != DBNull.Value && result != null)
                    {
                        // Thay đổi này để xử lý lỗi khi không thể chuyển đổi kiểu dữ liệu
                        if (int.TryParse(result.ToString(), out currentNumber))
                        {
                            // Giá trị currentNumber đã được gán nếu Parse thành công
                        }
                        else
                        {
                            currentNumber = 0;
                        }
                    }
                    int newNumber = currentNumber + 1;

                    return $"{prefix}{newNumber}";
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi tạo mã chi tiết phiếu giao dịch kho: " + ex.Message);
                    return $"{prefix}1";
                }
            }
        }
        public List<ChiTietPhieuGiaoDichKho> SelectBySql(string sql, List<object> args, CommandType cmdType = CommandType.Text)
        {
            var list = new List<ChiTietPhieuGiaoDichKho>();
            using var reader = DBUtil.Query(sql, args, cmdType);
            while (reader.Read())
            {
                var e = new ChiTietPhieuGiaoDichKho
                {
                    MaChiTietGiaoDich = reader.GetString(reader.GetOrdinal("MaChiTietGiaoDich")),
                    MaPhieuGiaoDich = reader.GetString(reader.GetOrdinal("MaPhieuGiaoDich")),
                    MaSanPham = reader.GetString(reader.GetOrdinal("MaSanPham")),
                    SoLuong = reader.GetInt32(reader.GetOrdinal("SoLuong")),
                    DonGia = reader.GetDecimal(reader.GetOrdinal("DonGia"))
                };
                list.Add(e);
            }
            return list;
        }

        public List<ChiTietPhieuGiaoDichKho> SelectAll()
        {
            string sql = "SELECT MaChiTietGiaoDich, MaPhieuGiaoDich, MaSanPham, SoLuong, DonGia FROM ChiTietPhieuGiaoDichKho";
            return SelectBySql(sql, new List<object>());
        }

        public List<ChiTietPhieuGiaoDichKho> SelectByPhieu(string maPhieu)
        {
            string sql = @"
                SELECT MaChiTietGiaoDich, MaPhieuGiaoDich, MaSanPham, SoLuong, DonGia
                  FROM ChiTietPhieuGiaoDichKho
                 WHERE MaPhieuGiaoDich = @0";
            return SelectBySql(sql, new List<object> { maPhieu });
        }

        public void Insert(ChiTietPhieuGiaoDichKho ct)
        {
            string sql = @"
                INSERT INTO ChiTietPhieuGiaoDichKho
                    (MaChiTietGiaoDich, MaPhieuGiaoDich, MaSanPham, SoLuong, DonGia)
                VALUES (@0, @1, @2, @3, @4)";
            DBUtil.Update(sql, new List<object>
            {
                ct.MaChiTietGiaoDich,
                ct.MaPhieuGiaoDich,
                ct.MaSanPham,
                ct.SoLuong,
                ct.DonGia
            });
        }

        public void InsertMany(IEnumerable<ChiTietPhieuGiaoDichKho> items)
        {
            foreach (var ct in items)
                Insert(ct);
        }

        public void Update(ChiTietPhieuGiaoDichKho ct)
        {
            string sql = @"
                UPDATE ChiTietPhieuGiaoDichKho
                   SET SoLuong = @0, DonGia = @1
                 WHERE MaChiTietGiaoDich = @2";
            DBUtil.Update(sql, new List<object>
            {
                ct.SoLuong,
                ct.DonGia,
                ct.MaChiTietGiaoDich
            });
        }

        public void Delete(string id)
        {
            string sql = "DELETE FROM ChiTietPhieuGiaoDichKho WHERE MaChiTietGiaoDich = @0";
            DBUtil.Update(sql, new List<object> { id });
        }

        public List<ChiTietPhieuGiaoDichKho> Search(string maPhieu, string maSanPham)
        {
            string sql = @"
                SELECT MaChiTietGiaoDich, MaPhieuGiaoDich, MaSanPham, SoLuong, DonGia
                  FROM ChiTietPhieuGiaoDichKho
                 WHERE MaPhieuGiaoDich = @0
                   AND MaSanPham       = @1";
            return SelectBySql(sql, new List<object> { maPhieu, maSanPham });
        }
    }
}
