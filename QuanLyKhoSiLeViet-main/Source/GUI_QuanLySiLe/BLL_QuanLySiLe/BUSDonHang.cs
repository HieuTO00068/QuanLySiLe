using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QuanLySiLe
{
    public class BUSDonHang
    {
        private DALDonHang _dalDonHang = new DALDonHang();

        public List<DonHang> GetAllDonHang(int trangThai = -1)
        {
            try
            {
                return _dalDonHang.SelectAll(trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách đơn hàng: " + ex.Message);
            }
        }

        public string GenerateMaDonHang()
        {
            try
            {
                return _dalDonHang.generateMaDonHang();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã đơn hàng: " + ex.Message);
            }
        }

        public string InsertDH(DonHang dh)
        {
            try
            {
                dh.MaDonHang = _dalDonHang.generateMaDonHang();
                if (string.IsNullOrEmpty(dh.MaDonHang))
                {
                    throw new Exception("Không thể tạo mã đơn hàng.");
                }

                _dalDonHang.insertDH(dh);
                return "";
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách đơn hàng: " + ex.Message);
            }
        }

        public List<DonHang> Search(string keyword)
        {
            try
            {
                return _dalDonHang.Search(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm đơn hàng: " + ex.Message);
            }
        }
        public string UpdateDH(DonHang dh)
        {
            try
            {
                if (string.IsNullOrEmpty(dh.MaDonHang))
                {
                    return "Mã đơn hàng không hợp lệ.";
                }

                _dalDonHang.updateDH(dh);
                return string.Empty;
            }
            catch (Exception ex)
            {
                //return "Cập nhật không thành công.";
                throw new Exception("Lỗi khi lấy danh sách đơn hàng: " + ex.Message);
            }
        }

        public string DeleteDH(string maDH)
        {
            try
            {
                if (string.IsNullOrEmpty(maDH))
                {
                    return "Mã đơn hàng không hợp lệ.";
                }

                _dalDonHang.deleteDH(maDH);
                return string.Empty;
            }
            catch (Exception ex)
            {
                //return "Xóa không thành công.";
                throw new Exception("Lỗi khi lấy danh sách đơn hàng: " + ex.Message);
            }
        }

        public DonHang GetById(string maDH)
        {
            try
            {
                return _dalDonHang.GetById(maDH);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy đơn hàng theo mã: " + ex.Message);
            }
        }
    }
}
