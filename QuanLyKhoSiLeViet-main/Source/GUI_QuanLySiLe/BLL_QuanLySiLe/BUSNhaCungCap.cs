using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QuanLySiLe
{
    public class BUSNhaCungCap
    {
        private DALNhaCungCap _dalNhaCungCap = new DALNhaCungCap();

        public List<NhaCungCap> GetAllNhaCungCap()
        {
            try
            {
                return _dalNhaCungCap.SelectAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách nhà cung cấp: " + ex.Message);
            }
        }

        public string GenerateMaNCC()
        {
            try
            {
                return _dalNhaCungCap.GenerateMaNCC();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã nhà cung cấp: " + ex.Message);
            }
        }

        public string InsertNCC(NhaCungCap ncc)
        {
            try
            {
                if (string.IsNullOrEmpty(ncc.MaNCC))
                {
                    ncc.MaNCC = _dalNhaCungCap.GenerateMaNCC();
                }
                _dalNhaCungCap.Insert(ncc);
                return "";
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm nhà cung cấp: " + ex.Message);
            }
        }

        public string UpdateNCC(NhaCungCap ncc)
        {
            try
            {
                if (string.IsNullOrEmpty(ncc.MaNCC))
                {
                    return "Mã nhà cung cấp không hợp lệ.";
                }
                _dalNhaCungCap.Update(ncc);
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật nhà cung cấp: " + ex.Message);
            }
        }

        public List<NhaCungCap> Search(string keyword)
        {
            try
            {
                return _dalNhaCungCap.Search(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm nhà cung cấp: " + ex.Message);
            }
        }

        public string DeleteNCC(string maNhaCungCap)
        {
            try
            {
                if (string.IsNullOrEmpty(maNhaCungCap))
                {
                    return "Mã nhà cung cấp không hợp lệ.";
                }
                _dalNhaCungCap.Delete(maNhaCungCap);
                return string.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa nhà cung cấp: " + ex.Message);
            }
        }

        public NhaCungCap GetById(string maNCC)
        {
            try
            {
                return _dalNhaCungCap.GetById(maNCC);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy nhà cung cấp theo mã: " + ex.Message);
            }
        }
    }
}
