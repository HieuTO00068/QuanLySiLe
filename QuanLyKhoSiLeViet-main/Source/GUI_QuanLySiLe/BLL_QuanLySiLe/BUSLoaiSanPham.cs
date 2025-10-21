using System;
using System.Collections.Generic;
using DAL_QuanLySiLe;
using DTO_QuanLySiLe;

namespace BUS_QuanLySiLe
{
    public class BUSLoaiSanPham
    {
        private readonly DALLoaiSanPham _dalLoaiSanPham = new DALLoaiSanPham();

        public List<LoaiSanPham> GetAllLoaiSanPham()
        {
            try
            {
                return _dalLoaiSanPham.SelectAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách loại sản phẩm: " + ex.Message);
            }
        }

        public string GenerateMaLoaiSanPham()
        {
            try
            {
                string maLoai = _dalLoaiSanPham.GenerateMaLoaiSanPham();
                if (string.IsNullOrEmpty(maLoai))
                    throw new Exception("Không thể tạo mã loại sản phẩm.");
                return maLoai;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã loại sản phẩm: " + ex.Message);
            }
        }

        public string AddLoaiSanPham(LoaiSanPham loaiSP)
        {
            if (loaiSP == null) return "Loại sản phẩm không được null";
            if (string.IsNullOrEmpty(loaiSP.MaLoaiSP)) return "Mã loại sản phẩm không được để trống";
            if (string.IsNullOrEmpty(loaiSP.TenLoai)) return "Tên loại sản phẩm không được để trống";
            if (loaiSP.TenLoai.Length > 100) return "Tên loại sản phẩm không được vượt quá 100 ký tự";
            if (!loaiSP.MaLoaiSP.StartsWith("LSP")) return "Mã loại sản phẩm phải bắt đầu bằng 'LSP'";

            try
            {
                _dalLoaiSanPham.InsertLoaiSanPham(loaiSP);
                return string.Empty; // Thành công
            }
            catch (Exception ex)
            {
                return "Lỗi khi thêm loại sản phẩm: " + ex.Message;
            }
        }

        public string UpdateLoaiSanPham(LoaiSanPham loaiSP)
        {
            if (loaiSP == null) return "Loại sản phẩm không được null";
            if (string.IsNullOrEmpty(loaiSP.MaLoaiSP)) return "Mã loại sản phẩm không được để trống";
            if (string.IsNullOrEmpty(loaiSP.TenLoai)) return "Tên loại sản phẩm không được để trống";
            if (loaiSP.TenLoai.Length > 100) return "Tên loại sản phẩm không được vượt quá 100 ký tự";
            if (!loaiSP.MaLoaiSP.StartsWith("LSP")) return "Mã loại sản phẩm phải bắt đầu bằng 'LSP'";

            try
            {
                _dalLoaiSanPham.UpdateLoaiSanPham(loaiSP);
                return string.Empty; // Thành công
            }
            catch (Exception ex)
            {
                return "Lỗi khi cập nhật loại sản phẩm: " + ex.Message;
            }
        }

        public string DeleteLoaiSanPham(string maLoai)
        {
            if (string.IsNullOrEmpty(maLoai)) return "Mã loại sản phẩm không được để trống";
            if (!maLoai.StartsWith("LSP")) return "Mã loại sản phẩm phải bắt đầu bằng 'LSP'";

            try
            {
                _dalLoaiSanPham.DeleteLoaiSanPham(maLoai);
                return string.Empty; // Thành công
            }
            catch (Exception ex)
            {
                return "Lỗi khi xóa loại sản phẩm: " + ex.Message;
            }
        }

        public List<LoaiSanPham> Search(string keyword)
        {
            try
            {
                return _dalLoaiSanPham.Search(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm loại sản phẩm: " + ex.Message);
            }
        }

        public LoaiSanPham GetById(string maLoai)
        {
            try
            {
                return _dalLoaiSanPham.GetById(maLoai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy loại sản phẩm theo mã: " + ex.Message);
            }
        }
    }
}