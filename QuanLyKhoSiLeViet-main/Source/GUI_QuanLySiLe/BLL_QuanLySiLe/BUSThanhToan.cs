using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QuanLySiLe
{
    public class BUSThanhToan
    {
        private DALThanhToan _dalThanhToan = new DALThanhToan();

        public List<ThanhToan> GetAllThanhToan()
        {
            try
            {
                return _dalThanhToan.SelectAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách thanh toán: " + ex.Message);
            }
        }

        public string GenerateMaThanhToan()
        {
            try
            {
                return _dalThanhToan.generateMaThanhToan();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã thanh toán: " + ex.Message);
            }
        }

        public string InsertThanhToan(ThanhToan thanhToan)
        {
            try
            {

                if (string.IsNullOrEmpty(thanhToan.MaThanhToan))
                {
                    thanhToan.MaThanhToan = _dalThanhToan.generateMaThanhToan();
                }

                // --- PROBLEM AREA 4: Call to DAL.insertTT ---
                string dalResult = _dalThanhToan.insertTT(thanhToan);
                if (!string.IsNullOrEmpty(dalResult))
                {
                    return dalResult; // Propagates error message from DAL
                }
                return string.Empty; // Success (empty string)
            }
            catch (Exception ex)
            {
                // --- PROBLEM AREA 5: Catching general exception from DAL ---
                throw new Exception("Lỗi khi thêm thanh toán: " + ex.Message, ex);
            }
        }

        public List<ThanhToan> Search(string keyword)
        {
            try
            {
                return _dalThanhToan.Search(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm thanh toán: " + ex.Message);
            }
        }

        public string UpdateThanhToan(ThanhToan thanhToan)
        {
            try
            {
                if (string.IsNullOrEmpty(thanhToan.MaThanhToan))
                {
                    return "Mã thanh toán không hợp lệ.";
                }
                _dalThanhToan.updateTT(thanhToan);
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật thanh toán: " + ex.Message);
            }
        }

        public string DeleteThanhToan(string maThanhToan)
        {
            try
            {
                if (string.IsNullOrEmpty(maThanhToan))
                {
                    return "Mã thanh toán không hợp lệ.";
                }
                _dalThanhToan.deleteTT(maThanhToan);
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa thanh toán: " + ex.Message);
            }
        }

        public ThanhToan GetById(string maTT)
        {
            try
            {
                return _dalThanhToan.GetById(maTT);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thanh toán theo mã: " + ex.Message);
            }
        }
    }
}
