using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_QuanLySiLe;
using DAL_QuanLySiLe;
using System.ComponentModel;
using OfficeOpenXml;

namespace BLL_QuanLySiLe
{
    public class BUSSanPham
    {
        private DALSanPham dalSanPham = new DALSanPham();

        public List<SanPham> GetAll(int trangThai = -1)
        {
            try
            {
                return dalSanPham.SelectAll(trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách sản phẩm: " + ex.Message, ex);
            }
        }

        public List<SanPham> GetSanPhamForCBO(int trangThai = -1)
        {
            try
            {
                return dalSanPham.GetForCBO(trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách sản phẩm đang kinh doanh: " + ex.Message, ex);
            }
        }

        public List<SanPham> FilterByLoaiSanPham(string maLoai)
        {
            try
            {
                var sanPham = dalSanPham.SelectById(maLoai);
                if (sanPham == null)
                {
                    return new List<SanPham>(); 
                }
                return new List<SanPham> { sanPham }; 
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lọc sản phẩm theo loại: " + ex.Message, ex);
            }
        }

        public SanPham GetById(string maSanPham)
        {
            try
            {
                if (string.IsNullOrEmpty(maSanPham))
                {
                    throw new Exception("Mã sản phẩm không được để trống");
                }
                var sanPham = dalSanPham.SelectById(maSanPham);
                if (sanPham == null)
                {
                    throw new Exception("Không tìm thấy sản phẩm với mã: " + maSanPham);
                }
                return sanPham;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy sản phẩm theo mã: " + ex.Message, ex);
            }
        }

        public string Insert(SanPham sp)
        {
            try
            {
                // Kiểm tra dữ liệu đầu vào
                if (sp == null) return "Sản phẩm không được null";
                if (string.IsNullOrEmpty(sp.MaSanPham)) return "Mã sản phẩm không được để trống";
                if (string.IsNullOrEmpty(sp.TenSanPham)) return "Tên sản phẩm không được để trống";
                if (string.IsNullOrEmpty(sp.MaLoaiSP)) return "Loại sản phẩm không được để trống";
                if (sp.GiaSi <= 0 || sp.GiaSi > 1000000000) return "Giá sỉ phải lớn hơn 0 và không vượt quá 1,000,000,000";
                if (sp.GiaLe <= 0 || sp.GiaLe > 1000000000) return "Giá lẻ phải lớn hơn 0 và không vượt quá 1,000,000,000";
                if (string.IsNullOrEmpty(sp.DonVi)) return "Đơn vị không được để trống";

                // **Thêm kiểm tra số lượng tồn**
                if (sp.SoLuongTon < 0) return "Số lượng tồn không thể là số âm";

                // Lấy danh sách loại sản phẩm một lần
                var loaiSanPhams = dalSanPham.SelectLoaiSanPhams();
                if (!loaiSanPhams.Any(lsp => lsp.MaLoaiSP == sp.MaLoaiSP)) return "Loại sản phẩm không tồn tại";

                // Kiểm tra MaSanPham đã tồn tại
                if (dalSanPham.SelectById(sp.MaSanPham) != null) return "Mã sản phẩm đã tồn tại";

                // Thêm sản phẩm vào cơ sở dữ liệu
                dalSanPham.InsertSanPham(sp);

                return string.Empty; // Trả về chuỗi rỗng khi thành công
            }
            catch (Exception ex)
            {
                // Trả về lỗi chi tiết hơn
                return "Lỗi khi thêm sản phẩm: " + ex.Message;
            }
        }

        public string Update(SanPham sp)
        {
            try
            {
                // Kiểm tra dữ liệu đầu vào
                if (sp == null) return "Sản phẩm không được null";
                if (string.IsNullOrEmpty(sp.MaSanPham)) return "Mã sản phẩm không được để trống";
                if (string.IsNullOrEmpty(sp.TenSanPham)) return "Tên sản phẩm không được để trống";
                if (string.IsNullOrEmpty(sp.MaLoaiSP)) return "Loại sản phẩm không được để trống";
                if (sp.GiaSi <= 0 || sp.GiaSi > 1000000000) return "Giá sỉ phải lớn hơn 0 và không vượt quá 1,000,000,000";
                if (sp.GiaLe <= 0 || sp.GiaLe > 1000000000) return "Giá lẻ phải lớn hơn 0 và không vượt quá 1,000,000,000";
                if (string.IsNullOrEmpty(sp.DonVi)) return "Đơn vị không được để trống";

                // Lấy danh sách loại sản phẩm một lần
                var loaiSanPhams = dalSanPham.SelectLoaiSanPhams();
                if (!loaiSanPhams.Any(lsp => lsp.MaLoaiSP == sp.MaLoaiSP)) return "Loại sản phẩm không tồn tại";

                // Kiểm tra sản phẩm có tồn tại
                if (dalSanPham.SelectById(sp.MaSanPham) == null) return "Sản phẩm không tồn tại";

                dalSanPham.UpdateSanPham(sp);
                return string.Empty; // Thành công
            }
            catch (Exception ex)
            {
                return "Lỗi khi cập nhật sản phẩm: " + ex.Message;
            }
        }

        public string Delete(string maSanPham)
        {
            try
            {
                if (string.IsNullOrEmpty(maSanPham)) return "Mã sản phẩm không được để trống";

                // Kiểm tra sản phẩm có tồn tại
                if (dalSanPham.SelectById(maSanPham) == null) return "Sản phẩm không tồn tại";

                dalSanPham.DeleteSanPham(maSanPham);
                return string.Empty; // Thành công
            }
            catch (Exception ex)
            {
                return "Lỗi khi xóa sản phẩm: " + ex.Message;
            }
        }

        public string GenerateMaSanPham()
        {
            try
            {
                return dalSanPham.GenerateMaSanPham();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tạo mã sản phẩm: " + ex.Message, ex);
            }
        }

        public List<LoaiSanPham> GetLoaiSanPhams()
        {
            try
            {
                return dalSanPham.SelectLoaiSanPhams();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách loại sản phẩm: " + ex.Message, ex);
            }
        }

        public List<SanPham> Search(string keyword, string maLoaiSP = null, int trangThai = -1)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword) && string.IsNullOrWhiteSpace(maLoaiSP) && trangThai == -1)
                {
                    return dalSanPham.SelectAll(); // Nếu không có tiêu chí, trả về toàn bộ sản phẩm
                }

                if (!string.IsNullOrWhiteSpace(maLoaiSP))
                {
                    var loaiSanPhams = dalSanPham.SelectLoaiSanPhams();
                    if (!loaiSanPhams.Any(lsp => lsp.MaLoaiSP == maLoaiSP))
                    {
                        return new List<SanPham>(); // Trả về danh sách rỗng nếu loại sản phẩm không tồn tại
                    }
                }

                return dalSanPham.SearchSanPham(keyword, maLoaiSP, trangThai);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm sản phẩm: " + ex.Message, ex);
            }
        }

        public string UpdateSoLuongTon(string maSanPham, string maKho,int luongThayDoi)
        {
            try
            {
                return dalSanPham.UpdateSoLuongTon(maSanPham, maKho,luongThayDoi);
            }
            catch (Exception ex)
            {
                return $"Lỗi BUS khi cập nhật số lượng tồn: {ex.Message}";
            }
        }

        public int GetSoLuongTon(string maSanPham, string maKho)
        {
            return dalSanPham.GetSoLuongTon(maSanPham, maKho);
        }

        public List<SanPham> SelectAllActiveProducts(bool trangThai)
        {
            try
            {
                var activeProducts = dalSanPham.SelectProductsByTrangThai(trangThai);
                if (activeProducts == null || !activeProducts.Any())
                {
                    return new List<SanPham>();
                }
                return activeProducts;
            }
            catch (Exception ex)
            {
                return new List<SanPham>();
        
            }
        }
        public List<SanPham> GetByKho(string maKho)
        {
            return dalSanPham.SelectByKho(maKho);
        }

        public List<SanPham> GetProductsBySupplier(string maNCC)
        {
            try
            {
                // Gọi phương thức GetProductsBySupplier trong DALSanPham
                return dalSanPham.GetProductsBySupplier(maNCC);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy sản phẩm theo nhà cung cấp: " + ex.Message, ex);
            }
        }

        public bool ImportSanPhamFromExcel(string filePath)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            var danhSachSanPhamTuExcel = new List<SanPham>();

            try
            {
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null) return false;

                    // Lặp qua các dòng trong Excel, bắt đầu từ hàng thứ 2 (bỏ qua tiêu đề)
                    for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                    {
                        danhSachSanPhamTuExcel.Add(new SanPham
                        {
                            // Đọc các cột từ Excel theo thứ tự
                            TenSanPham = worksheet.Cells[row, 2].GetValue<string>(), // Giả sử cột TênSP là cột thứ 2
                            MaLoaiSP = worksheet.Cells[row, 3].GetValue<string>(),  // Giả sử cột Mã Loại SP là cột thứ 3
                            MoTa = worksheet.Cells[row, 4].GetValue<string>(),
                            HinhAnh = worksheet.Cells[row, 5].GetValue<string>(),
                            GiaSi = worksheet.Cells[row, 6].GetValue<decimal>(),
                            GiaLe = worksheet.Cells[row, 7].GetValue<decimal>(),
                            DonVi = worksheet.Cells[row, 8].GetValue<string>(),
                            SoLuongTon = worksheet.Cells[row, 9].GetValue<int>(),
                            TrangThai = worksheet.Cells[row, 10].GetValue<bool>(),
                            // MaSanPham và MaNCC sẽ không được đọc từ Excel để xử lý sau
                        });
                    }
                }

                // Tách sản phẩm thành 2 danh sách: sản phẩm mới và sản phẩm cần cập nhật
                List<SanPham> sanPhamCanInsert = new List<SanPham>();
                List<SanPham> sanPhamCanUpdate = new List<SanPham>();
                
                string lastMaSanPham = dalSanPham.GenerateMaSanPham();

                foreach (var spExcel in danhSachSanPhamTuExcel)
                {
                    // Kiểm tra xem sản phẩm đã tồn tại trong database chưa
                    var sanPhamTrongDB = dalSanPham.FindSanPhamByNameAndLoai(spExcel.TenSanPham, spExcel.MaLoaiSP);

                    if (sanPhamTrongDB != null)
                    {
                        // Sản phẩm đã tồn tại, thêm vào danh sách cập nhật
                        sanPhamTrongDB.SoLuongTon = spExcel.SoLuongTon; // Lấy số lượng từ Excel
                        sanPhamCanUpdate.Add(sanPhamTrongDB);
                    }
                    else
                    {
                        // Sản phẩm mới, thêm vào danh sách chèn và gán mã tự động
                        spExcel.MaSanPham = GenerateNewMaSanPham(lastMaSanPham);
                        sanPhamCanInsert.Add(spExcel);
                        lastMaSanPham = spExcel.MaSanPham; // Cập nhật mã cuối cùng
                    }
                }

                // Thực hiện các thao tác vào database
                if (sanPhamCanInsert.Any())
                {
                    // Chèn các sản phẩm mới
                    dalSanPham.InsertRange(sanPhamCanInsert);
                }

                if (sanPhamCanUpdate.Any())
                {
                    // Cập nhật số lượng tồn kho
                    foreach (var spUpdate in sanPhamCanUpdate)
                    {
                        // Giả sử bạn có hàm UpdateSoLuongTon trong DALSanPham
                        dalSanPham.UpdateSoLuongTon(spUpdate.MaSanPham, "ma_kho_mac_dinh", spUpdate.SoLuongTon);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                // Xử lý lỗi
                return false;
            }
        }

        // Hàm này giúp tạo mã sản phẩm mới, bạn có thể gọi hàm này từ BLL
        public string GenerateNewMaSanPham(string lastCode)
        {
            string prefix = "SP";
            if (lastCode != null && lastCode.StartsWith(prefix))
            {
                string maxCode = lastCode.Substring(prefix.Length);
                if (int.TryParse(maxCode, out int number))
                {
                    return $"{prefix}{(number + 1):D4}";
                }
            }
            return $"{prefix}0001";
        }
    }
}