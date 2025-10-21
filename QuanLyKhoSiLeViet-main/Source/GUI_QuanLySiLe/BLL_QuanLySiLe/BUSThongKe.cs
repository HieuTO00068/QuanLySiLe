using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QuanLySiLe
{
    public class BUSThongKe
    {
        public List<ThongKeTheoLoaiSP> GetThongKeLoaiSP(DateTime? startDate, DateTime? endDate, string? maLoaiSP)
        {
            try
            {
                DAL_QuanLySiLe.DALThongKe dalThongKe = new DAL_QuanLySiLe.DALThongKe();
                return dalThongKe.GetThongKeTheoLoaiSP(startDate, endDate, maLoaiSP);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thống kê theo loại sản phẩm: " + ex.Message);
            }
        }

        public List<ThongKeTheoNhanVien> GetThongKeNhanVien(DateTime? startDate, DateTime? endDate, string? maNhanVien)
        {
            try
            {
                DAL_QuanLySiLe.DALThongKe dalThongKe = new DAL_QuanLySiLe.DALThongKe();
                return dalThongKe.GetThongKeTheoNhanVien(startDate, endDate, maNhanVien);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thống kê theo nhân viên: " + ex.Message);
            }
        }

        public List<ThongKeTheoChiNhanh> GetThongKeChiNhanh(DateTime? startDate, DateTime? endDate, string? maChiNhanh)
        {
            try
            {
                DAL_QuanLySiLe.DALThongKe dalThongKe = new DAL_QuanLySiLe.DALThongKe();
                return dalThongKe.GetThongKeTheoChiNhanh(startDate, endDate, maChiNhanh);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thống kê theo khách hàng: " + ex.Message);
            }
        }
    }
}
