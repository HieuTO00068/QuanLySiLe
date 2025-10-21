using BLL_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Windows.Forms;
using OfficeOpenXml;
using BUS_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmChiTietPhieuXuatKho : Form
    {
        private string _maPhieuGiaoDich;
        private bool isReadOnly;
        private PhieuGiaoDichKho phieuGiaoDich;
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private BUSLoaiSanPham _busLoaiSanPham = new BUSLoaiSanPham();
        private BUSSanPham _busSanPham = new BUSSanPham();
        private BUSNhaCungCap _busNhaCungCap = new BUSNhaCungCap();
        private BUSChuongTrinhKhuyenMai _buskhuyenmai = new BUSChuongTrinhKhuyenMai();
        private BUSChiTietPhieuGiaoDichKho _busChiTiet = new BUSChiTietPhieuGiaoDichKho();
        private BUSPhieuGiaoDichKho _busPhieuGiaoDich = new BUSPhieuGiaoDichKho();
        private List<SanPham> _allProductsFromExcel;
        private List<KhoHang> lstKho;
        private List<SanPham> lstSanPham;
        private List<ChuongTrinhKhuyenMai> chuongTrinhKhuyenMais;
        private NhaCungCap nhaCungCap;
        private List<ChiTietPhieuGiaoDichKho> lstChiTiet;
        private SanPham _selectedProduct;
        private ScaleControls scaleControls = new ScaleControls();

        public frmChiTietPhieuXuatKho(string maPhieuGiaoDichToPass, bool trangThai)
        {
            InitializeComponent();
            _maPhieuGiaoDich = maPhieuGiaoDichToPass;
            isReadOnly = trangThai;
            _allProductsFromExcel = new List<SanPham>();
            lstKho = new List<KhoHang>();
            lstSanPham = new List<SanPham>();
            lstChiTiet = new List<ChiTietPhieuGiaoDichKho>();
        }

        private void frmChiTietPhieuGiaoDichKho_Load(object sender, EventArgs e)
        {

            scaleControls.RegisterControls(this);
            LoadKhoHang();
            LoadInfo();
            //LoadSanPhamInKho();
            LoadChiTiet();
            ActiveTransfer();
            CalculateTotals();
        }

        private void LoadKhoHang()
        {
            var lstNhaCungCap = _busNhaCungCap.GetAllNhaCungCap().ToList();
            lstNhaCungCap.Insert(0, new NhaCungCap { MaNCC = "", TenNCC = "Tất cả nhà cung cấp" });

            cboLoc.DataSource = lstNhaCungCap;
            cboLoc.DisplayMember = "TenNCC";
            cboLoc.ValueMember = "MaNCC";

            if (phieuGiaoDich != null && !string.IsNullOrEmpty(phieuGiaoDich.MaNCC))
            {
                cboLoc.SelectedValue = phieuGiaoDich.MaNCC;
                cboLoc.Enabled = false;
            }
            else
            {
                cboLoc.SelectedIndex = 0; // Luôn chọn "Tất cả nhà cung cấp" ban đầu
            }
        }

        private void LoadInfo()
        {
            phieuGiaoDich = _busPhieuGiaoDich.GetById(_maPhieuGiaoDich);
            if (phieuGiaoDich == null)
            {
                MessageBox.Show("Không tìm thấy thông tin phiếu giao dịch kho.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            isReadOnly = phieuGiaoDich.TrangThai;

            lblMaPhieu.Text = phieuGiaoDich.MaPhieuGiaoDich;
            lblNgayLap.Text = phieuGiaoDich.NgayGiaoDich.ToString("dd/MM/yyyy HH:mm:ss");
            lblLoaiGD.Text = $"Loại GD: {phieuGiaoDich.LoaiGiaoDich}";

            string chuSoHuuText = "";
            if (!string.IsNullOrEmpty(phieuGiaoDich.MaNCC))
            {
                nhaCungCap = _busNhaCungCap.GetById(phieuGiaoDich.MaNCC);
                if (nhaCungCap != null)
                {
                    chuSoHuuText = $"Nhà Cung Cấp: {nhaCungCap.TenNCC} ({nhaCungCap.MaNCC})";
                }
                else
                {
                    MessageBox.Show($"Không tìm thấy thông tin nhà cung cấp với mã: {phieuGiaoDich.MaNCC}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    chuSoHuuText = $"Nhà Cung Cấp: Không rõ ({phieuGiaoDich.MaNCC})";
                }
            }
            else
            {
                chuSoHuuText = "Nhà Cung Cấp: Chưa có";
            }
            lblChuSoHuu.Text = chuSoHuuText;
        }

        private void ActiveTransfer()
        {
            btnThemChiTiet.Enabled = !isReadOnly;
            btnLuuPhieu.Enabled = !isReadOnly;
            btnThemFileExcel.Enabled = !isReadOnly;
            cboLoc.Enabled = !isReadOnly;
            dgvSPKho.Enabled = !isReadOnly;
        }

        private void LoadSanPhamInKho()
        {
            var maNCC = cboLoc.SelectedValue?.ToString();
            List<SanPham> sanPhams;

            if (string.IsNullOrEmpty(maNCC))
            {
                // Nếu maNCC là rỗng (tương ứng với "Tất cả nhà cung cấp"), 
                // thì lấy toàn bộ sản phẩm
                sanPhams = _busSanPham.GetAll();
            }
            else
            {
                // Ngược lại, lấy sản phẩm theo nhà cung cấp đã chọn
                sanPhams = _busSanPham.GetProductsBySupplier(maNCC);
            }

            // Lưu lại danh sách sản phẩm để sử dụng cho CellDoubleClick
            lstSanPham = sanPhams;

            var loaiSanPhams = _busLoaiSanPham.GetAllLoaiSanPham();

            var sanPhamsHienThi = sanPhams.Select(sp => new
            {
                sp.MaSanPham,
                sp.TenSanPham,
                TenLoaiSP = loaiSanPhams.FirstOrDefault(lsp => lsp.MaLoaiSP == sp.MaLoaiSP)?.TenLoai ?? "Không xác định",
                sp.MoTa,
                sp.SoLuongTon,
                sp.MaNCC,
                sp.HinhAnh,
                sp.GiaSi,
                sp.GiaLe,
                sp.DonVi,
                sp.TrangThai
            }).ToList();

            dgvSPKho.DataSource = sanPhamsHienThi;

            ConfigureSanPhamGrid();
        }

        private void ConfigureSanPhamGrid()
        {
            // Đảm bảo DataSource đã được gán trước khi cấu hình cột
            if (dgvSPKho.DataSource == null) return;

            // Đặt tên Header cho các cột
            if (dgvSPKho.Columns.Contains("MaSanPham")) dgvSPKho.Columns["MaSanPham"].HeaderText = "Mã SP";
            if (dgvSPKho.Columns.Contains("TenSanPham")) dgvSPKho.Columns["TenSanPham"].HeaderText = "Tên SP";
            if (dgvSPKho.Columns.Contains("TenLoaiSP")) dgvSPKho.Columns["TenLoaiSP"].HeaderText = "Tên Loại SP";
            if (dgvSPKho.Columns.Contains("SoLuongTon")) dgvSPKho.Columns["SoLuongTon"].HeaderText = "Số Lượng";
            if (dgvSPKho.Columns.Contains("MoTa")) dgvSPKho.Columns["MoTa"].HeaderText = "Mô Tả";

            // Ẩn các cột không cần thiết
            if (dgvSPKho.Columns.Contains("MaNCC")) dgvSPKho.Columns["MaNCC"].Visible = false;
            if (dgvSPKho.Columns.Contains("HinhAnh")) dgvSPKho.Columns["HinhAnh"].Visible = false;
            if (dgvSPKho.Columns.Contains("GiaSi")) dgvSPKho.Columns["GiaSi"].Visible = false;
            if (dgvSPKho.Columns.Contains("GiaLe")) dgvSPKho.Columns["GiaLe"].Visible = false;
            if (dgvSPKho.Columns.Contains("DonVi")) dgvSPKho.Columns["DonVi"].Visible = false;
            if (dgvSPKho.Columns.Contains("TrangThai")) dgvSPKho.Columns["TrangThai"].Visible = false;

            // Cấu hình cột MaLoaiSP (đã bị ẩn ở đây)
            // dgvSPKho.Columns.Contains("MaLoaiSP") kiểm tra nếu tồn tại
            if (dgvSPKho.Columns.Contains("MaLoaiSP")) dgvSPKho.Columns["MaLoaiSP"].Visible = false;

            dgvSPKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadChiTiet()
        {
            lstChiTiet = _busChiTiet.GetChiTietByMaPhieu(_maPhieuGiaoDich);
            CalculateTotals();
        }

        private void dgvSPKho_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Không làm gì nếu đang ở chế độ chỉ đọc
            if (isReadOnly)
                return;

            // Bỏ qua nếu click ngoài dòng dữ liệu
            if (e.RowIndex < 0 || e.RowIndex >= lstSanPham.Count)
                return;

            // Lấy sản phẩm được chọn
            _selectedProduct = lstSanPham[e.RowIndex];
            if (_selectedProduct == null)
                return;

            // Hỏi người dùng nhập số lượng
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Nhập số lượng cho sản phẩm {_selectedProduct.TenSanPham} (tồn {_selectedProduct.SoLuongTon}):",
                "Thêm chi tiết",
                "1");

            if (!int.TryParse(input, out int qty) || qty <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            try
            {
                // Tìm xem đã có chi tiết này hay chưa
                var existing = lstChiTiet
                    .FirstOrDefault(ct => ct.MaSanPham == _selectedProduct.MaSanPham);

                if (existing != null)
                {
                    // Cập nhật số lượng mới
                    existing.SoLuong += qty;
                    existing.DonGia = _selectedProduct.GiaSi; // Luôn dùng GiaSi cho nhập
                    string updResult = _busChiTiet.UpdateChiTietPhieuGiaoDichKho(existing);
                    if (!string.IsNullOrEmpty(updResult))
                    {
                        MessageBox.Show("Cập nhật chi tiết không thành công: " + updResult,
                                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    MessageBox.Show("Cập nhật số lượng thành công.",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Thêm mới chi tiết
                    string maCT = _busChiTiet.GenerateMaChiTietPhieuGiaoDichKho();
                    var newCT = new ChiTietPhieuGiaoDichKho
                    {
                        MaChiTietGiaoDich = maCT,
                        MaPhieuGiaoDich = _maPhieuGiaoDich,
                        MaSanPham = _selectedProduct.MaSanPham,
                        SoLuong = qty,
                        DonGia = _selectedProduct.GiaSi // Luôn dùng GiaSi cho nhập
                    };
                    string insResult = _busChiTiet.InsertChiTietPhieuGiaoDichKho(newCT);
                    if (!string.IsNullOrEmpty(insResult) && !insResult.StartsWith("CTPGD"))
                    {
                        MessageBox.Show("Thêm chi tiết không thành công: " + insResult,
                                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    MessageBox.Show("Thêm chi tiết thành công.",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Làm mới dữ liệu & tính lại tổng
                LoadChiTiet();
                LoadSanPhamInKho(); // Tải lại để cập nhật tồn kho hiển thị (nếu có trigger)

                // Reset form
                txtTenSP.Text = "";
                txtGiaGoc.Text = "";
                nudSoLuong.Value = 1;
                _selectedProduct = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm/cập nhật chi tiết: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (isReadOnly) return; // Không làm gì nếu đang ở chế độ chỉ đọc

            // Cập nhật tổng tiền vào đối tượng phieuGiaoDich trước khi lưu
            CalculateTotals();

            // Cập nhật trạng thái phiếu giao dịch chính thành đã hoàn thành
            phieuGiaoDich.TrangThai = true; // Đánh dấu phiếu đã hoàn thành/thanh toán
            string updatePhieuResult = _busPhieuGiaoDich.UpdatePhieuGiaoDichKho(phieuGiaoDich);
            if (!string.IsNullOrEmpty(updatePhieuResult))
            {
                MessageBox.Show("Lỗi cập nhật trạng thái phiếu giao dịch: " + updatePhieuResult, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Đã lưu phiếu giao dịch kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Sau khi lưu thành công, chuyển sang chế độ chỉ đọc
            isReadOnly = true;
            ActiveTransfer();
            // LoadSanPhamInKho(); // Có thể tải lại sản phẩm để hiển thị tồn kho mới nhất nếu dgvSPKho hiển thị sản phẩm từ DB
        }

        private void btnHuy_Click(object sender, EventArgs e)
            => this.Close();

        private void frmChiTietPhieuGiaoDichKho_Resize(object sender, EventArgs e)
        => scaleControls.ScaleAllControls(this);

        private void CalculateTotals()
        {
            decimal tongTienNhap = 0; // Đổi tên biến
            int totalSLSanPham = 0;

            foreach (ChiTietPhieuGiaoDichKho ct in lstChiTiet)
            {
                tongTienNhap += ct.SoLuong * ct.DonGia;
                totalSLSanPham += ct.SoLuong;
            }

            lblSLSanPham.Text = totalSLSanPham.ToString();
            lblTongTienHangTruocKM.Text = tongTienNhap.ToString("N0") + " VNĐ"; // Tổng tiền hàng nhập
            lblTongThanhToan.Text = tongTienNhap.ToString("N0") + " VNĐ"; // Tổng thanh toán = tổng tiền nhập
        }


        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            if (isReadOnly)
            {
                MessageBox.Show("Phiếu đã hoàn thành, không thể thêm chi tiết.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!_allProductsFromExcel.Any())
            {
                MessageBox.Show("Vui lòng tải file Excel chứa danh sách sản phẩm cần nhập trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmResult = MessageBox.Show(
                $"Bạn có chắc chắn muốn thêm tất cả {_allProductsFromExcel.Count} sản phẩm từ Excel vào phiếu này?",
                "Xác nhận nhập kho", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.No) return;

            int productsAdded = 0;
            int productsUpdated = 0;
            int detailsAdded = 0;
            int detailsUpdated = 0;

            // Lấy dữ liệu từ DB một lần duy nhất trước vòng lặp
            List<ChiTietPhieuGiaoDichKho> lstChiTiet = _busChiTiet.GetChiTietByMaPhieu(_maPhieuGiaoDich);
            List<SanPham> allProductsInDB = _busSanPham.GetAll();

            try
            {
                foreach (var productFromExcel in _allProductsFromExcel)
                {
                    // BƯỚC 1: Xử lý Sản Phẩm (Thêm mới hoặc Cập nhật)
                    string finalMaSanPham = string.Empty;
                    string productResult = string.Empty;

                    // Dựa vào TenSanPham để kiểm tra xem sản phẩm đã tồn tại trong DB chưa
                    SanPham existingProductInDB = allProductsInDB.FirstOrDefault(sp => sp.TenSanPham == productFromExcel.TenSanPham);

                    if (existingProductInDB != null)
                    {
                        // **Trường hợp 1: Sản phẩm đã tồn tại trong DB**
                        // Chỉ cập nhật số lượng tồn, không thay đổi bất kỳ thông tin nào khác
                        existingProductInDB.SoLuongTon += productFromExcel.SoLuongTon;
                        productResult = _busSanPham.Update(existingProductInDB);
                        if (string.IsNullOrEmpty(productResult))
                        {
                            finalMaSanPham = existingProductInDB.MaSanPham;
                            productsUpdated++;
                        }
                        else
                        {
                            MessageBox.Show($"Lỗi cập nhật sản phẩm '{productFromExcel.TenSanPham}': {productResult}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            continue; // Bỏ qua sản phẩm này
                        }
                    }
                    else
                    {
                        // **Trường hợp 2: Sản phẩm mới hoàn toàn**
                        // Thêm sản phẩm mới vào DB
                        // Gọi hàm sinh mã để tạo mã sản phẩm mới và gán vào đối tượng
                        string newMaSanPham = _busSanPham.GenerateMaSanPham();
                        productFromExcel.MaSanPham = newMaSanPham;

                        // Thêm sản phẩm vào database
                        productResult = _busSanPham.Insert(productFromExcel);
                        if (string.IsNullOrEmpty(productResult)) // Giả sử hàm Insert() trả về chuỗi rỗng khi thành công
                        {
                            finalMaSanPham = newMaSanPham;
                            productsAdded++;
                            // **Quan trọng:** Cập nhật lại danh sách sản phẩm trong bộ nhớ
                            // để các lần lặp tiếp theo có thể nhận diện đúng
                            allProductsInDB.Add(productFromExcel);
                        }
                        else
                        {
                            string errorMessage = string.IsNullOrEmpty(productResult) ? "Lỗi không xác định khi thêm sản phẩm." : productResult;
                            MessageBox.Show($"Lỗi thêm sản phẩm mới '{productFromExcel.TenSanPham}': {errorMessage}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            continue; // Bỏ qua sản phẩm này
                        }
                    }

                    // BƯỚC 2: Xử lý Chi tiết phiếu giao dịch kho
                    // Tìm chi tiết phiếu đã có cho sản phẩm này
                    var existingChiTiet = lstChiTiet.FirstOrDefault(ct => ct.MaSanPham == finalMaSanPham);

                    if (existingChiTiet != null)
                    {
                        // **Trường hợp 3: Chi tiết phiếu đã tồn tại**
                        // Cập nhật số lượng và đơn giá cho chi tiết phiếu
                        existingChiTiet.SoLuong += productFromExcel.SoLuongTon;
                        existingChiTiet.DonGia = productFromExcel.GiaSi;
                        string detailResult = _busChiTiet.UpdateChiTietPhieuGiaoDichKho(existingChiTiet);
                        if (string.IsNullOrEmpty(detailResult))
                        {
                            detailsUpdated++;
                        }
                        else
                        {
                            MessageBox.Show($"Lỗi cập nhật chi tiết phiếu cho SP '{productFromExcel.TenSanPham}': {detailResult}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            continue; // Bỏ qua sản phẩm này
                        }
                    }
                    else
                    {
                        // **Trường hợp 4: Chi tiết phiếu mới**
                        // Thêm một chi tiết phiếu mới
                        string maCT = _busChiTiet.GenerateMaChiTietPhieuGiaoDichKho();
                        var newCT = new ChiTietPhieuGiaoDichKho
                        {
                            MaChiTietGiaoDich = maCT,
                            MaPhieuGiaoDich = _maPhieuGiaoDich,
                            MaSanPham = finalMaSanPham,
                            SoLuong = productFromExcel.SoLuongTon,
                            DonGia = productFromExcel.GiaSi
                        };
                        string detailResult = _busChiTiet.InsertChiTietPhieuGiaoDichKho(newCT);

                        if (string.IsNullOrEmpty(detailResult))
                        {
                            detailsAdded++;
                            lstChiTiet.Add(newCT);
                        }
                        else
                        {
                            MessageBox.Show($"Lỗi thêm chi tiết phiếu mới cho SP '{productFromExcel.TenSanPham}': {detailResult}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            continue; // Bỏ qua sản phẩm này
                        }
                    }
                }

                // Hiển thị kết quả tổng hợp
                MessageBox.Show($"Hoàn tất nhập kho từ Excel:\n" +
                                $"- Sản phẩm mới thêm: {productsAdded}\n" +
                                $"- Sản phẩm cập nhật: {productsUpdated}\n" +
                                $"- Chi tiết phiếu thêm: {detailsAdded}\n" +
                                $"- Chi tiết phiếu cập nhật: {detailsUpdated}",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _allProductsFromExcel.Clear();
                LoadChiTiet();
                CalculateTotals();
                LoadSanPhamInKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xử lý nhập kho từ Excel: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void dgvSPKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSPKho.Rows.Count)
                return;

            var row = dgvSPKho.Rows[e.RowIndex];
            _selectedProduct = lstSanPham[e.RowIndex];
            if (_selectedProduct == null) return;

            // Lấy sản phẩm được chọn từ DataBoundItem
            _selectedProduct = row.DataBoundItem as SanPham;
            if (_selectedProduct == null) return;

            // 1. Tên SP
            txtTenSP.Text = _selectedProduct.TenSanPham;

            // 2. Giá gốc: dùng cột GiaSi cho phiếu nhập
            txtGiaGoc.Text = _selectedProduct.GiaSi.ToString("N0");

            // 3. Số lượng tối đa có thể chọn (đặt lại về 1 khi chọn sản phẩm mới)
            nudSoLuong.Value = nudSoLuong.Minimum;
        }

        private void LoadProductsFromExcelToDGV(string filePath)
        {
            _allProductsFromExcel.Clear(); // Xóa dữ liệu cũ từ Excel
            dgvSPKho.DataSource = null;
            lstSanPham.Clear(); // Xóa dữ liệu hiển thị trên dgvSPKho

            try
            {
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    foreach (ExcelWorksheet worksheet in package.Workbook.Worksheets)
                    {
                        if (worksheet == null || worksheet.Dimension == null)
                        {
                            continue;
                        }

                        var headerRow = worksheet.Cells[1, 1, 1, worksheet.Dimension.End.Column];
                        Dictionary<string, int> colMap = new Dictionary<string, int>();
                        for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                        {
                            string colName = headerRow[1, col].Text.Trim();
                            if (colName.Contains("("))
                            {
                                colName = colName.Substring(0, colName.IndexOf("(")).Trim();
                            }
                            if (!string.IsNullOrEmpty(colName))
                            {
                                colMap[colName] = col;
                            }
                        }

                        // Kiểm tra các cột bắt buộc. MaSanPham vẫn cần kiểm tra nếu bạn muốn dùng nó để UPDATE
                        // Nếu chỉ thêm mới và MaSanPham tự động tăng, bạn có thể loại bỏ "MaSanPham" khỏi danh sách này.
                        string[] requiredColumns = { "TenSanPham", "GiaSi", "SoLuongTon", "MaNCC" }; // Bỏ "MaSanPham" nếu chỉ thêm mới
                        foreach (var col in requiredColumns)
                        {
                            if (!colMap.ContainsKey(col))
                            {
                                MessageBox.Show($"Sheet '{worksheet.Name}' trong file Excel thiếu cột bắt buộc: '{col}'. Vui lòng kiểm tra lại cấu trúc file.", "Lỗi cấu trúc Excel", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Kiểm tra đặc biệt cho MaSanPham nếu có và dùng cho cập nhật
                        bool hasMaSanPhamColumn = colMap.ContainsKey("MaSanPham");

                        for (int rowNum = 2; rowNum <= worksheet.Dimension.End.Row; rowNum++)
                        {
                            // Nếu MaSanPham là tự động tăng và bạn chỉ thêm mới, thì không cần kiểm tra dòng trắng theo MaSanPham
                            // Thay vào đó, kiểm tra TenSanPham hoặc một trường bắt buộc khác
                            if (string.IsNullOrEmpty(worksheet.Cells[rowNum, colMap["TenSanPham"]].Text.Trim())) // Ví dụ kiểm tra TenSanPham
                            {
                                continue;
                            }

                            SanPham sp = new SanPham();
                            // Nếu MaSanPham tự động tăng, bạn KHÔNG GÁN giá trị cho sp.MaSanPham ở đây.
                            // Nếu cột MaSanPham có trong Excel và bạn muốn dùng nó để tìm sản phẩm cần cập nhật, thì gán:
                            if (hasMaSanPhamColumn)
                            {
                                sp.MaSanPham = worksheet.Cells[rowNum, colMap["MaSanPham"]].Text.Trim();
                            }

                            sp.TenSanPham = worksheet.Cells[rowNum, colMap["TenSanPham"]].Text.Trim();
                            sp.MaLoaiSP = colMap.ContainsKey("MaLoaiSP") ? worksheet.Cells[rowNum, colMap["MaLoaiSP"]].Text.Trim() : null;
                            sp.MoTa = colMap.ContainsKey("MoTa") ? worksheet.Cells[rowNum, colMap["MoTa"]].Text.Trim() : null;
                            sp.HinhAnh = colMap.ContainsKey("HinhAnh") ? worksheet.Cells[rowNum, colMap["HinhAnh"]].Text.Trim() : null;
                            sp.DonVi = colMap.ContainsKey("DonVi") ? worksheet.Cells[rowNum, colMap["DonVi"]].Text.Trim() : null;

                            string maNCCFromExcel = worksheet.Cells[rowNum, colMap["MaNCC"]].Text.Trim();

                            decimal giaSi, giaLe;
                            int soLuongTon;
                            bool trangThai;

                            if (decimal.TryParse(worksheet.Cells[rowNum, colMap["GiaSi"]].Text, out giaSi)) sp.GiaSi = giaSi; else sp.GiaSi = 0;
                            if (colMap.ContainsKey("GiaLe") && decimal.TryParse(worksheet.Cells[rowNum, colMap["GiaLe"]].Text, out giaLe)) sp.GiaLe = giaLe; else sp.GiaLe = 0;
                            if (int.TryParse(worksheet.Cells[rowNum, colMap["SoLuongTon"]].Text, out soLuongTon)) sp.SoLuongTon = soLuongTon; else sp.SoLuongTon = 0;
                            if (colMap.ContainsKey("TrangThai") && bool.TryParse(worksheet.Cells[rowNum, colMap["TrangThai"]].Text, out trangThai)) sp.TrangThai = trangThai; else sp.TrangThai = true;

                            sp.MaNCC = maNCCFromExcel;

                            _allProductsFromExcel.Add(sp);
                        }
                    }
                }

                lstSanPham = _allProductsFromExcel;

                var loaiSanPhams = _busLoaiSanPham.GetAllLoaiSanPham();
                var sanPhamsHienThi = lstSanPham.Select(sp => new
                {
                    sp.MaSanPham,
                    sp.TenSanPham,
                    TenLoaiSP = loaiSanPhams.FirstOrDefault(lsp => lsp.MaLoaiSP == sp.MaLoaiSP)?.TenLoai ?? "Không xác định",
                    sp.MoTa,
                    SoLuong = sp.SoLuongTon,
                    sp.MaNCC,
                    sp.HinhAnh,
                    sp.GiaSi,
                    sp.GiaLe,
                    sp.DonVi,
                    sp.TrangThai
                }).ToList();

                dgvSPKho.DataSource = sanPhamsHienThi;

                ConfigureSanPhamGrid();
                MessageBox.Show($"Đã tải {_allProductsFromExcel.Count} sản phẩm từ file Excel. Vui lòng chọn Nhà Cung Cấp để lọc.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đọc file Excel: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _allProductsFromExcel.Clear();
                lstSanPham.Clear();
                dgvSPKho.DataSource = null;
            }
        }

        private void FilterProductsBySelectedSupplier()
        {
            var maNCCSelected = cboLoc.SelectedValue?.ToString();

            // Kiểm tra xem _allProductsFromExcel có dữ liệu không
            if (_allProductsFromExcel.Count > 0)
            {
                List<SanPham> sourceList;
                if (string.IsNullOrEmpty(maNCCSelected))
                {
                    // Khi chọn "Tất cả", hiển thị tất cả sản phẩm từ Excel
                    sourceList = new List<SanPham>(_allProductsFromExcel);
                }
                else
                {
                    // Ngược lại, chỉ lọc theo nhà cung cấp đã chọn từ Excel
                    sourceList = _allProductsFromExcel.Where(sp => sp.MaNCC == maNCCSelected).ToList();
                }

                lstSanPham = sourceList;
                var loaiSanPhams = _busLoaiSanPham.GetAllLoaiSanPham();
                var sanPhamsHienThi = sourceList.Select(sp => new
                {
                    sp.MaSanPham,
                    sp.TenSanPham,
                    TenLoaiSP = loaiSanPhams.FirstOrDefault(lsp => lsp.MaLoaiSP == sp.MaLoaiSP)?.TenLoai ?? "Không xác định",
                    sp.MoTa,
                    SoLuong = sp.SoLuongTon,
                }).ToList();

                dgvSPKho.DataSource = sanPhamsHienThi;
            }
            else
            {
                // Khi chưa có file Excel, hiển thị sản phẩm từ database
                LoadSanPhamInKho();
            }

            ConfigureSanPhamGrid();
        }

        private void btnThemFileExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel Files|*.xls;*.xlsx;*.xlsm";
            openFileDialog.Title = "Chọn File Excel Sản Phẩm Nhà Cung Cấp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {

                LoadProductsFromExcelToDGV(openFileDialog.FileName);
            }
        }

        private void cboLoc_SelectedIndexChanged_1(object sender, EventArgs e)
        {
                FilterProductsBySelectedSupplier();
        }

        private void btnInPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                CalculateTotals();

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveFileDialog.Title = "Lưu Phiếu Nhập Kho PDF"; // Đổi tiêu đề
                saveFileDialog.FileName = $"PhieuNhapKho_{phieuGiaoDich.MaPhieuGiaoDich}.pdf"; // Đổi tên file

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;
                    Document doc = new Document(PageSize.A4);
                    PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                    doc.Open();
                    string fontPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
                    if (!System.IO.File.Exists(fontPath))
                    {
                        MessageBox.Show("Không tìm thấy font Times New Roman. Vui lòng đảm bảo font 'times.ttf' có sẵn trên hệ thống.", "Lỗi Font", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);

                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font normalFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL);
                    iTextSharp.text.Font boldFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.BOLD);

                    Paragraph title = new Paragraph("PHIẾU NHẬP KHO", titleFont); // Đổi tiêu đề
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    doc.Add(new Paragraph(" ", normalFont));

                    doc.Add(new Paragraph($"Mã Phiếu: {phieuGiaoDich.MaPhieuGiaoDich}", normalFont));
                    doc.Add(new Paragraph($"Ngày Lập: {phieuGiaoDich.NgayGiaoDich:dd/MM/yyyy HH:mm:ss}", normalFont));
                    doc.Add(new Paragraph($"Nhà Cung Cấp: {lblChuSoHuu.Text}", normalFont)); // Lấy thông tin NCC từ lblChuSoHuu
                    doc.Add(new Paragraph("---------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph("CHI TIẾT NHẬP HÀNG:", headerFont)); // Đổi tiêu đề
                    doc.Add(new Paragraph("---------------------------------------------------------------------------------------------", normalFont));

                    PdfPTable table = new PdfPTable(4); // 4 cột: Mã SP, Tên SP, SL Nhập, Đơn Giá Nhập
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 1.5f, 3f, 1f, 1.5f });

                    table.AddCell(new PdfPCell(new Phrase("Mã SP", boldFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Tên Sản Phẩm", boldFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("SL Nhập", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Đơn Giá Nhập", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });

                    foreach (var ct in lstChiTiet)
                    {
                        SanPham sp = _busSanPham.GetById(ct.MaSanPham);
                        string tenSP = sp != null ? sp.TenSanPham : "Không rõ";

                        table.AddCell(new PdfPCell(new Phrase(ct.MaSanPham, normalFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase(tenSP, normalFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase(ct.SoLuong.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase($"{ct.DonGia:N0}", normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    }
                    doc.Add(table);

                    doc.Add(new Paragraph("---------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph($"Tổng Số Lượng SP: {lblSLSanPham.Text}", normalFont));
                    doc.Add(new Paragraph($"Tổng Tiền Nhập: {lblTongThanhToan.Text}", boldFont)); // Đổi tên
                    doc.Add(new Paragraph("=============================================================================================", normalFont));
                    doc.Add(new Paragraph("Cảm ơn!", normalFont)); // Đổi lời cảm ơn

                    doc.Close();

                    MessageBox.Show($"Phiếu nhập kho đã được tạo thành công tại: {filePath}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo phiếu nhập kho PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

    }
}