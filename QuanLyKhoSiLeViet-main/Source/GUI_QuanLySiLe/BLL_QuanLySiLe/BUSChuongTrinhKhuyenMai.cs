using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QuanLySiLe
{
    public class BUSChuongTrinhKhuyenMai
    {
        private DALChuongTrinhKhuyenMai _dalChuongTrinhKhuyenMai = new DALChuongTrinhKhuyenMai();

        public List<ChuongTrinhKhuyenMai> GetAllChuongTrinhKhuyenMai(int trangThai = -1)
        {
            try
            {
                return _dalChuongTrinhKhuyenMai.SelectAll(trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách chương trình khuyến mãi: " + ex.Message);
            }
        }

        public string GenerateMaCTKM()
        {
            try
            {
                string maLoai = _dalChuongTrinhKhuyenMai.generateMaKhuyenMai();
                if (string.IsNullOrEmpty(maLoai))
                    throw new Exception("Không thể tạo mã chương trình khuyến mãi.");
                return maLoai;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo chương trình khuyến mãi: " + ex.Message);
            }
        }

        public string InsertKM(ChuongTrinhKhuyenMai km)
        {
            try
            {
                km.MaKhuyenMai = _dalChuongTrinhKhuyenMai.generateMaKhuyenMai();
                if (string.IsNullOrEmpty(km.MaKhuyenMai)) 
                {
                    throw new Exception("Không thể tạo mã khuyến mãi.");
                }

                _dalChuongTrinhKhuyenMai.insertKM(km);
                return ""; 
            }
            catch (Exception ex)
            {
                return "Lỗi khi thêm chương trình khuyến mãi: " + ex.Message;
            }
        }

        public string UpdateKM(ChuongTrinhKhuyenMai km)
        {
            try
            {
                if (string.IsNullOrEmpty(km.MaKhuyenMai))
                {
                    return "Mã khuyến mãi không hợp lệ.";
                }

                _dalChuongTrinhKhuyenMai.updateKM(km);
                return string.Empty;
            }
            catch (Exception ex)
            {
                //return "Cập nhật không thành công.";
                return "Lỗi khi thêm chương trình khuyến mãi: " + ex.Message;
            }
        }

        public List<ChuongTrinhKhuyenMai> Search(string keyword)
        {
            try
            {
                return _dalChuongTrinhKhuyenMai.Search(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm chương trình khuyến mãi: " + ex.Message);
            }
        }

        public string DeleteKM(string maKM)
        {
            try
            {
                if (string.IsNullOrEmpty(maKM))
                {
                    return "Mã khuyến mãi không hợp lệ.";
                }

                _dalChuongTrinhKhuyenMai.deleteKM(maKM);
                return string.Empty;
            }
            catch (Exception ex)
            {
                //return "Xóa không thành công.";
                return "Lỗi khi thêm chương trình khuyến mãi: " + ex.Message;
            }
        }

        public ChuongTrinhKhuyenMai GetById(string maKM)
        {
            try
            {
                return _dalChuongTrinhKhuyenMai.GetById(maKM);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy chương trình khuyến mãi theo mã: " + ex.Message);
            }
        }
    }
}
