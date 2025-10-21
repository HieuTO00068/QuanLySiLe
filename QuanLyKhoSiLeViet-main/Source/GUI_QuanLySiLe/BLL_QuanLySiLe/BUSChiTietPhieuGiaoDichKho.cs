using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;

namespace BLL_QuanLySiLe
{
    public class BUSChiTietPhieuGiaoDichKho
    {
        private readonly DALChiTietPhieuGiaoDichKho _dal;

        public BUSChiTietPhieuGiaoDichKho()
        {
            _dal = new DALChiTietPhieuGiaoDichKho();
        }

        /// <summary>
        /// Lấy danh sách chi tiết theo mã phiếu
        /// </summary>
        public List<ChiTietPhieuGiaoDichKho> GetChiTietByMaPhieu(string maPhieu)
        {
            if (string.IsNullOrWhiteSpace(maPhieu))
                throw new ArgumentException("Mã phiếu không được để trống.", nameof(maPhieu));

            return _dal.SelectByPhieu(maPhieu);
        }

        /// <summary>
        /// Sinh mã mới cho Chi Tiết Phiếu Giao Dịch Kho
        /// </summary>
        public string GenerateMaChiTietPhieuGiaoDichKho()
        {
            try
            {
                return _dal.generateMaChiTietPhieuGiaoDichKho();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã chi tiết phiếu giao dịch kho: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Thêm mới một chi tiết phiếu
        /// </summary>
        public string InsertChiTietPhieuGiaoDichKho(ChiTietPhieuGiaoDichKho chiTiet)
        {
            if (chiTiet == null || string.IsNullOrEmpty(chiTiet.MaChiTietGiaoDich))
                return "Mã chi tiết phiếu không được để trống hoặc đối tượng không hợp lệ.";

            try
            {
                _dal.Insert(chiTiet);
                return string.Empty; // Trả về chuỗi rỗng khi thành công
            }
            catch (Exception ex)
            {
                return "Lỗi khi thêm chi tiết phiếu giao dịch kho: " + ex.Message;
            }
        }

        public string UpdateChiTietPhieuGiaoDichKho(ChiTietPhieuGiaoDichKho chiTiet)
        {
            if (chiTiet == null || string.IsNullOrWhiteSpace(chiTiet.MaChiTietGiaoDich))
                return "Mã chi tiết phiếu giao dịch kho không hợp lệ.";

            try
            {
                _dal.Update(chiTiet);
                return string.Empty; // Trả về chuỗi rỗng khi thành công
            }
            catch (Exception ex)
            {
                return "Lỗi khi cập nhật chi tiết phiếu giao dịch kho: " + ex.Message;
            }
        }

        /// <summary>
        /// Xóa một chi tiết phiếu theo mã
        /// </summary>
        public string DeleteChiTietPhieuGiaoDichKho(string maChiTiet)
        {
            if (string.IsNullOrWhiteSpace(maChiTiet))
                return "Mã chi tiết phiếu giao dịch kho không hợp lệ.";

            try
            {
                _dal.Delete(maChiTiet);
                return "Xóa chi tiết phiếu giao dịch kho thành công.";
            }
            catch (Exception ex)
            {
                return "Lỗi khi xóa chi tiết phiếu giao dịch kho: " + ex.Message;
            }
        }
    }
}
