using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QuanLySiLe
{
    public class BUSPhieuGiaoDichKho
    {
        private DALPhieuGiaoDichKho _dalPhieuGiaoDichKho = new DALPhieuGiaoDichKho();

        public List<PhieuGiaoDichKho> GetAllPhieuGiaoDichKho()
        {
            try
            {
                return _dalPhieuGiaoDichKho.SelectAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách phiếu giao dịch kho: " + ex.Message);
            }
        }

        public string GenerateMaPhieuGiaoDichKho()
        {
            try
            {
                return _dalPhieuGiaoDichKho.generateMaPhieuGiaoDichKho();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã phiếu giao dịch kho: " + ex.Message);
            }
        }

        public string InsertPhieuGiaoDichKho(PhieuGiaoDichKho phieu)
        {
            try
            {
                if (string.IsNullOrEmpty(phieu.MaPhieuGiaoDich))
                {
                    throw new Exception("Không thể tạo mã phiếu giao dịch kho.");
                }
                string result = _dalPhieuGiaoDichKho.insertPGDKH(phieu);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm phiếu giao dịch kho: " + ex.Message);
            }
        }

        public List<PhieuGiaoDichKho> Search(string keyword)
        {
            try
            {
                return _dalPhieuGiaoDichKho.Search(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm phiếu giao dịch kho: " + ex.Message);
            }
        }

        public string UpdatePhieuGiaoDichKho(PhieuGiaoDichKho phieu)
        {
            try
            {
                if (string.IsNullOrEmpty(phieu.MaPhieuGiaoDich))
                {
                    return "Mã phiếu giao dịch kho không hợp lệ.";
                }
                _dalPhieuGiaoDichKho.updatePGDKH(phieu);
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật phiếu giao dịch kho: " + ex.Message);
            }
        }

        public string DeletePhieuGiaoDichKho(string maPhieu)
        {
            try
            {
                if (string.IsNullOrEmpty(maPhieu))
                {
                    return "Mã phiếu giao dịch kho không hợp lệ.";
                }
                _dalPhieuGiaoDichKho.deletePGDKH(maPhieu);
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa phiếu giao dịch kho: " + ex.Message);
            }
        }

        public PhieuGiaoDichKho GetById(string maPDGK)
        {
            try
            {
                return _dalPhieuGiaoDichKho.GetById(maPDGK);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy phiếu giao dịch kho theo mã: " + ex.Message);
            }
        }
    }
}
