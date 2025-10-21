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

namespace GUI_QuanLySiLe
{
    public partial class frmChiTietPhieuGiaoDichKho : Form
    {
        private string _maPhieuGiaoDich;
        private bool isReadOnly;
        private PhieuGiaoDichKho phieuGiaoDich;
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private BUSSanPham _busSanPham = new BUSSanPham();
        private BUSKhachHang _busKhachHang = new BUSKhachHang();
        private BUSChuongTrinhKhuyenMai _buskhuyenmai = new BUSChuongTrinhKhuyenMai();
        private BUSChiTietPhieuGiaoDichKho _busChiTiet = new BUSChiTietPhieuGiaoDichKho();
        private List<KhoHang> lstKho;
        private List<SanPham> lstSanPham;
        private List<ChuongTrinhKhuyenMai> chuongTrinhKhuyenMais;
        private KhachHang khachHang;
        private List<ChiTietPhieuGiaoDichKho> lstChiTiet;
        private SanPham _selectedProduct;
        private ScaleControls scaleControls = new ScaleControls();

        public frmChiTietPhieuGiaoDichKho(string maPhieuGiaoDichToPass, bool trangThai)
        {
            InitializeComponent();
            _maPhieuGiaoDich = maPhieuGiaoDichToPass;
            isReadOnly = trangThai;
            lstKho = new List<KhoHang>();
            lstSanPham = new List<SanPham>();
            lstChiTiet = new List<ChiTietPhieuGiaoDichKho>();
        }

        private void frmChiTietPhieuGiaoDichKho_Load(object sender, EventArgs e)
        {
            scaleControls.RegisterControls(this);
            LoadKhoHang();
            LoadInfo();
            LoadSanPhamInKho();
            LoadChiTiet();
            ActiveTransfer();
            loadkhuyenmai();
            cboKhuyenMai.SelectedIndexChanged += (s, ev) =>
            {
                var km = cboKhuyenMai.SelectedItem as ChuongTrinhKhuyenMai;
                if (km == null || string.IsNullOrEmpty(km.MaKhuyenMai))
                {
                    lblTongTienGiam.Text = "Không áp dụng KM";
                }
                else
                {
                    // Chuẩn bị chuỗi hiển thị: % hay cố định
                    string hienThi;
                    if (km.PhanTramGiam.HasValue)
                        hienThi = $"Giảm {km.PhanTramGiam.Value:P0}";
                    else
                        hienThi = $"Giảm tối đa {km.GiaTriGiamToiDa:N0} VNĐ";

                    lblTongTienGiam.Text = $"{km.TenChuongTrinh} - {hienThi}";
                }

                CalculateTotals();
            };
            }

        private void LoadKhoHang()
        {
            lstKho = _busKhoHang.GetAllKhoHang();
            cboLoc.DataSource = lstKho;
            cboLoc.DisplayMember = "TenKho";
            cboLoc.ValueMember = "MaKho";

            // Chọn kho mặc định của phiếu nếu có
            if (phieuGiaoDich != null && !string.IsNullOrEmpty(phieuGiaoDich.MaKho))
            {
                cboLoc.SelectedValue = phieuGiaoDich.MaKho;
                cboLoc.Enabled = false; // Không cho đổi kho khi đã có phiếu
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {

            LoadSanPhamInKho();
        }

        private void LoadSanPhamInKho()
        {
            var maKho = cboLoc.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maKho)) return;
            lstSanPham = _busSanPham.GetByKho(maKho);
            dgvSPKho.DataSource = lstSanPham;
            ConfigureSanPhamGrid();
        }

        private void LoadInfo()
        {
            // Lấy đối tượng phiếu từ mã phiếu truyền vào
            var busPhieu = new BUSPhieuGiaoDichKho();
            phieuGiaoDich = busPhieu.GetById(_maPhieuGiaoDich);
            if (phieuGiaoDich == null)
            {
                MessageBox.Show("Không tìm thấy thông tin phiếu giao dịch kho.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Hiển thị Mã phiếu và ngày lập
            lblMaPhieu.Text = phieuGiaoDich.MaPhieuGiaoDich;
            lblNgayLap.Text = phieuGiaoDich.NgayGiaoDich.ToString("dd/MM/yyyy HH:mm:ss");
            lblLoaiGD.Text = $"Loại GD: {phieuGiaoDich.LoaiGiaoDich}";

            // Xác định nội dung hiển thị cho lblChuSoHuu dựa trên loại giao dịch
            string chuSoHuuText = "";

            // Luôn hiển thị kho nguồn
            var khoNguon = _busKhoHang.GetById(phieuGiaoDich.MaKho);
            string khoNguonInfo = (khoNguon != null) ? $"{khoNguon.MaKho} - {khoNguon.TenKho}" : phieuGiaoDich.MaKho;
            // lblChuSoHuu sẽ hiển thị thông tin đối tác
            switch (phieuGiaoDich.LoaiGiaoDich)
            {
                case "Xuất":
                    if (!string.IsNullOrEmpty(phieuGiaoDich.MaKhachHang))
                    {
                        khachHang = _busKhachHang.GetKhachHangById(phieuGiaoDich.MaKhachHang);
                        if (khachHang != null)
                        {
                            chuSoHuuText = $"Khách Hàng: {khachHang.TenKhachHang} ({khachHang.MaKhachHang})";
                        }
                        else
                        {
                            MessageBox.Show($"Không tìm thấy thông tin khách hàng với mã: {phieuGiaoDich.MaKhachHang}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            chuSoHuuText = $"Khách Hàng: Không rõ ({phieuGiaoDich.MaKhachHang})";
                        }
                    }
                    else
                    {
                        chuSoHuuText = "Khách Hàng: Chưa có";
                    }
                    break;
                case "Điều chuyển":
                    // Giả định MaNCC được dùng để lưu MaKhoDen trong DTO/DB
                    if (!string.IsNullOrEmpty(phieuGiaoDich.MaNCC))
                    {
                        var khoDen = _busKhoHang.GetById(phieuGiaoDich.MaNCC);
                        if (khoDen != null)
                        {
                            chuSoHuuText = $"Kho Đến: {khoDen.TenKho} ({khoDen.MaKho})";
                        }
                        else
                        {
                            MessageBox.Show($"Không tìm thấy thông tin kho đích với mã: {phieuGiaoDich.MaNCC}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            chuSoHuuText = $"Kho Đến: Không rõ ({phieuGiaoDich.MaNCC})";
                        }
                    }
                    else
                    {
                        chuSoHuuText = "Kho Đến: Chưa có";
                    }
                    break;
                case "Điều chỉnh":
                    chuSoHuuText = $"Ghi Chú: {phieuGiaoDich.GhiChu}";
                    break;
                default:
                    chuSoHuuText = $"Kho Nguồn: {khoNguonInfo}"; // Mặc định hiển thị kho nguồn
                    break;
            }
            lblChuSoHuu.Text = chuSoHuuText;
        }

        private void ActiveTransfer()
        {
            btnThemChiTiet.Enabled = !isReadOnly;
            btnXoaChiTiet.Enabled = !isReadOnly;
            dgvChiTietGiaoDich.ReadOnly = isReadOnly;
        }



        private void ConfigureSanPhamGrid()
        {
            dgvSPKho.Columns["MaSanPham"].HeaderText = "Mã SP";
            dgvSPKho.Columns["TenSanPham"].HeaderText = "Tên SP";
            dgvSPKho.Columns["SoLuongTon"].HeaderText = "Tồn Kho";
            dgvSPKho.Columns["HinhAnh"].Visible = false;
            dgvSPKho.Columns["MaLoaiSP"].HeaderText = "Mã Loại SP";
            dgvSPKho.Columns["MoTa"].HeaderText = "mô Tả";
            dgvSPKho.Columns["TrangThai"].Visible = false;
            dgvSPKho.Columns["TrangThaiText"].Visible = false;
            dgvSPKho.Columns["GiaSi"].Visible = false;
            dgvSPKho.Columns["GiaLe"].Visible = false;
            dgvSPKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadChiTiet()
        {
            lstChiTiet = _busChiTiet.GetChiTietByMaPhieu(_maPhieuGiaoDich);
            dgvChiTietGiaoDich.DataSource = lstChiTiet;
            ConfigureChiTietGrid();
            CalculateTotals();
        }

        private void ConfigureChiTietGrid()
        {
            dgvChiTietGiaoDich.Columns["MaChiTietGiaoDich"].Visible = false;
            dgvChiTietGiaoDich.Columns["MaPhieuGiaoDich"].Visible = false;
            dgvChiTietGiaoDich.Columns["MaSanPham"].HeaderText = "Mã SP";
            dgvChiTietGiaoDich.Columns["SoLuong"].HeaderText = "SL";
            dgvChiTietGiaoDich.Columns["DonGia"].HeaderText = "Đơn Giá";
            dgvChiTietGiaoDich.Columns["GiamGia"].Visible = false;
            dgvChiTietGiaoDich.Columns["ThanhTien"].Visible = false;
            dgvChiTietGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
            => LoadSanPhamInKho();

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

            if (qty > _selectedProduct.SoLuongTon)
            {
                MessageBox.Show($"Số lượng yêu cầu ({qty}) vượt quá tồn kho ({_selectedProduct.SoLuongTon}).", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tạo chi tiết mới
            var newCt = new ChiTietPhieuGiaoDichKho
            {
                MaChiTietGiaoDich = _busChiTiet.GenerateMaChiTietPhieuGiaoDichKho(),
                MaPhieuGiaoDich = _maPhieuGiaoDich,
                MaSanPham = _selectedProduct.MaSanPham,
                SoLuong = qty,
                DonGia = _selectedProduct.GiaLe // hoặc GiaSi tùy logic nhập/xuất
            };

            // Gọi BUS để insert
            string result = _busChiTiet.InsertChiTietPhieuGiaoDichKho(newCt);
            if (!string.IsNullOrEmpty(result) && !result.StartsWith("CTPGD"))
            {
                // nếu result bắt đầu bằng mã mới CTPGDxxx thì thành công
                MessageBox.Show("Lỗi khi thêm chi tiết: " + result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Reload lại cả chi tiết lẫn tồn kho
            LoadChiTiet();
            LoadSanPhamInKho();

            MessageBox.Show("Đã thêm chi tiết thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnXoaChiTiet_Click(object sender, EventArgs e)
        {
            if (isReadOnly) return;
            if (dgvChiTietGiaoDich.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Xóa chi tiết này?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            foreach (DataGridViewRow row in dgvChiTietGiaoDich.SelectedRows)
            {
                var ct = row.DataBoundItem as ChiTietPhieuGiaoDichKho;
                if (ct != null)
                    _busChiTiet.DeleteChiTietPhieuGiaoDichKho(ct.MaChiTietGiaoDich);
            }
            LoadChiTiet();
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã lưu phiếu giao dịch kho.", "Thông báo", MessageBoxButtons.OK);
        }

        private void btnHuy_Click(object sender, EventArgs e)
            => this.Close();

        private void btnInPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                CalculateTotals();

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveFileDialog.Title = "Lưu Phiếu Giao Dịch PDF";
                saveFileDialog.FileName = $"PhieuGiaoDich_{phieuGiaoDich.MaPhieuGiaoDich}.pdf";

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

                    // TẠO BASEFONT VÀ FONT CỦA ITEXTSHARP
                    BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED); // <- Dòng này đúng cho iTextSharp 5

                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font normalFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL);
                    iTextSharp.text.Font boldFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.BOLD);

                    Paragraph title = new Paragraph("Phiếu Giao Dịch Kho Hàng", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    doc.Add(new Paragraph(" ", normalFont));

                    doc.Add(new Paragraph($"Mã Đơn Hàng: {phieuGiaoDich.MaPhieuGiaoDich}", normalFont));
                    doc.Add(new Paragraph($"Ngày Lập: {phieuGiaoDich.NgayGiaoDich:dd/MM/yyyy HH:mm:ss}", normalFont));
                    doc.Add(new Paragraph($"Khách Hàng: {khachHang.TenKhachHang} ({khachHang.MaKhachHang})", normalFont));
                    doc.Add(new Paragraph($"Địa Chỉ: {khachHang.DiaChi}", normalFont));
                    doc.Add(new Paragraph($"Điện Thoại: {khachHang.SoDienThoai}", normalFont));
                    doc.Add(new Paragraph("---------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph("CHI TIẾT PHIẾU GIAO DỊCH KHO HÀNG:", headerFont));
                    doc.Add(new Paragraph("---------------------------------------------------------------------------------------------", normalFont));

                    // SỬA LỖI CS1503 - Đảm bảo các giá trị trong SetWidths là float
                    PdfPTable table = new PdfPTable(6);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 1.5f, 3f, 1f, 1.5f, 1.5f, 1.5f }); // <-- Đảm bảo có 'f' sau mỗi số

                    table.AddCell(new PdfPCell(new Phrase("Mã SP", boldFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Tên Sản Phẩm", boldFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("SL", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Đơn Giá", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Giảm Giá", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Thành Tiền", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });

                    foreach (var ct in lstChiTiet)
                    {
                        SanPham sp = _busSanPham.GetById(ct.MaSanPham);
                        string tenSP = sp != null ? sp.TenSanPham : "Không rõ";

                        table.AddCell(new PdfPCell(new Phrase(ct.MaSanPham, normalFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase(tenSP, normalFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase(ct.SoLuong.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase($"{ct.DonGia:N0}", normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase($"{ct.GiamGia:N0}", normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase($"{ct.ThanhTien:N0}", normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    }
                    doc.Add(table);

                    doc.Add(new Paragraph("---------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph($"Tổng Số Lượng SP: {lblSLSanPham.Text}", normalFont));
                    doc.Add(new Paragraph($"Tổng Tiền Hàng (Trước KM): {lblTongTienHangTruocKM.Text}", normalFont));
                    doc.Add(new Paragraph($"Tổng Tiền Giảm: {lblTongTienGiam.Text}", normalFont));
                    doc.Add(new Paragraph($"Mã Khuyến Mãi: {phieuGiaoDich. MaKhuyenMai ?? "Không có"}", normalFont));
                    doc.Add(new Paragraph("---------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph($"TỔNG THANH TOÁN: {lblTongThanhToan.Text}", boldFont));
                    doc.Add(new Paragraph("=============================================================================================", normalFont));
                    doc.Add(new Paragraph("Cảm ơn quý khách và hẹn gặp lại!", normalFont));

                    doc.Close();

                    MessageBox.Show($"Hóa đơn đã được tạo thành công tại: {filePath}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //System.Diagnostics.Process.Start(filePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo hóa đơn PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmChiTietPhieuGiaoDichKho_Resize(object sender, EventArgs e)
            => scaleControls.ScaleAllControls(this);

        private void CalculateTotals()
        {
            decimal tongTienHangTruocKM = 0;
            decimal tongTienGiamTuChiTiet = 0; // Đổi tên biến để phân biệt
            int totalSLSanPham = 0;

            foreach (ChiTietPhieuGiaoDichKho ct in lstChiTiet)
            {
                tongTienHangTruocKM += ct.SoLuong * ct.DonGia;
                tongTienGiamTuChiTiet += ct.GiamGia; // Giảm giá đã có trên từng chi tiết sản phẩm
                totalSLSanPham += ct.SoLuong; // Tổng số lượng sản phẩm
            }

            // Tính tổng tiền tạm thời trước khi áp dụng khuyến mãi tổng
            decimal tongTienSauGiamGiaChiTiet = tongTienHangTruocKM - tongTienGiamTuChiTiet;

            // --- Bắt đầu phần Cần Sửa/Thêm để áp dụng khuyến mãi tổng từ ComboBox ---
            decimal tongTienGiamTuChuongTrinhKM = 0;
            ChuongTrinhKhuyenMai selectedKM = cboKhuyenMai.SelectedItem as ChuongTrinhKhuyenMai;

            if (selectedKM != null && !string.IsNullOrEmpty(selectedKM.MaKhuyenMai))
            {
                // Áp dụng khuyến mãi theo phần trăm
                if (selectedKM.PhanTramGiam.HasValue && selectedKM.PhanTramGiam.Value > 0)
                {
                    decimal luongGiam = tongTienSauGiamGiaChiTiet * (selectedKM.PhanTramGiam.Value / 100m);
                    // Giới hạn giảm giá theo GiaTriGiamToiDa (nếu có)
                    if (selectedKM.GiaTriGiamToiDa > 0 && luongGiam > selectedKM.GiaTriGiamToiDa)
                    {
                        tongTienGiamTuChuongTrinhKM = (decimal)selectedKM.GiaTriGiamToiDa;
                    }
                    else
                    {
                        tongTienGiamTuChuongTrinhKM = luongGiam;
                    }
                }
                // Áp dụng khuyến mãi theo giá trị cố định
                else if (selectedKM.GiaTriGiamToiDa > 0) // Có thể đổi tên thành GiaTriGiamCoDinh nếu chỉ là giảm cố định
                {
                    tongTienGiamTuChuongTrinhKM = (decimal)selectedKM.GiaTriGiamToiDa;
                }

                // Đảm bảo số tiền giảm không làm cho tổng tiền âm
                if (tongTienGiamTuChuongTrinhKM > tongTienSauGiamGiaChiTiet)
                {
                    tongTienGiamTuChuongTrinhKM = tongTienSauGiamGiaChiTiet;
                }

                // Cập nhật mã khuyến mãi đã chọn vào đối tượng đơn hàng
                phieuGiaoDich.MaKhuyenMai = selectedKM.MaKhuyenMai;
            }
            else
            {
                // Nếu không có khuyến mãi nào được chọn, hoặc chọn "Không áp dụng"
                phieuGiaoDich.MaKhuyenMai = null; // Hoặc gán một giá trị mặc định cho "không có KM"
            }

            // Tổng giảm giá cuối cùng là tổng của giảm giá từng chi tiết và giảm giá từ chương trình khuyến mãi
            decimal tongGiamGiaCuoiCung = tongTienGiamTuChiTiet + tongTienGiamTuChuongTrinhKM;

            // Tổng tiền thanh toán cuối cùng
            decimal tongThanhToan = tongTienHangTruocKM - tongGiamGiaCuoiCung;
            // --- Kết thúc phần Cần Sửa/Thêm ---


            lblSLSanPham.Text = totalSLSanPham.ToString(); // Hiển thị tổng số lượng sản phẩm
            lblTongTienHangTruocKM.Text = tongTienHangTruocKM.ToString("N0") + " VNĐ";
            // Hiển thị tổng tiền giảm giá (bao gồm cả giảm giá chi tiết và khuyến mãi tổng)
            lblTongTienGiam.Text = tongGiamGiaCuoiCung.ToString("N0") + " VNĐ";
            lblTongThanhToan.Text = tongThanhToan.ToString("N0") + " VNĐ";

            // Cập nhật tổng tiền vào đối tượng donHang
            phieuGiaoDich.TongTien = tongThanhToan;
        }




        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            // 1) Không cho sửa nếu chỉ đọc
            if (isReadOnly)
                return;

            // 2) Phải chọn sản phẩm
            if (_selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để thêm vào chi tiết giao dịch.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3) Lấy số lượng muốn thêm từ NumericUpDown
            int soLuongThem = (int)nudSoLuong.Value;
            if (soLuongThem <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudSoLuong.Focus();
                return;
            }

            // 4) Kiểm tra tồn kho
            if (soLuongThem > _selectedProduct.SoLuongTon)
            {
                MessageBox.Show(
                    $"Số lượng yêu cầu ({soLuongThem}) vượt quá tồn kho ({_selectedProduct.SoLuongTon}).",
                    "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudSoLuong.Focus();
                return;
            }

            try
            {
                // 5) Tìm xem đã có chi tiết này hay chưa
                var existing = lstChiTiet
                    .FirstOrDefault(ct => ct.MaSanPham == _selectedProduct.MaSanPham);

                if (existing != null)
                {
                    // Cập nhật số lượng mới
                    int newTotal = existing.SoLuong + soLuongThem;
                    if (newTotal > _selectedProduct.SoLuongTon)
                    {
                        MessageBox.Show(
                            $"Cập nhật tổng SL ({newTotal}) sẽ vượt quá tồn kho ({_selectedProduct.SoLuongTon}).",
                            "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    existing.SoLuong = newTotal;
                    // giữ nguyên DonGia cũ (hoặc có thể thay đổi tuỳ logic)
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
                        SoLuong = soLuongThem,
                        DonGia = _selectedProduct.GiaLe // hoặc GiaSi tuỳ loại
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

                // 6) Làm mới dữ liệu & tính lại tổng
                LoadChiTiet();
                LoadSanPhamInKho();

                // 7) Reset form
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

        private void dgvSPKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSPKho.Rows.Count)
                return;

            var row = dgvSPKho.Rows[e.RowIndex];

            // 1. Tên SP
            txtTenSP.Text = row.Cells["TenSanPham"].Value?.ToString() ?? "";

            // 2. Giá gốc: dùng cột GiaLe (bạn có thể đổi thành GiaSi nếu cần)
            if (dgvSPKho.Columns.Contains("GiaLe") &&
                decimal.TryParse(row.Cells["GiaLe"].Value?.ToString(), out decimal gia))
            {
                // format có dấu phân nghìn
                txtGiaGoc.Text = gia.ToString("N0");
            }
            else
            {
                txtGiaGoc.Text = "";
            }

            // 3. Số lượng tối đa có thể chọn
            if (int.TryParse(row.Cells["SoLuongTon"].Value?.ToString(), out int soLuong))
            {
                nudSoLuong.Value = Math.Min(nudSoLuong.Maximum, soLuong);
            }
            else
            {
                nudSoLuong.Value = 1;
            }

            // 4. Gán khuyến mãi (nếu grid chứa cột TenKhuyenMai)
            if (dgvSPKho.Columns.Contains("TenKhuyenMai"))
            {
                var tenKM = row.Cells["TenKhuyenMai"].Value?.ToString();
                if (!string.IsNullOrEmpty(tenKM))
                {
                    for (int i = 0; i < cboKhuyenMai.Items.Count; i++)
                    {
                        // so sánh với DisplayMember của combo
                        if ((cboKhuyenMai.GetItemText(cboKhuyenMai.Items[i]) == tenKM))
                        {
                            cboKhuyenMai.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    cboKhuyenMai.SelectedIndex = 0;  // “Không áp dụng”
                }
            }
            else
            {
                // nếu không có cột nào, chọn về “Không áp dụng”
                cboKhuyenMai.SelectedIndex = 0;
            }
        }

        private void loadkhuyenmai()
        {
            chuongTrinhKhuyenMais = _buskhuyenmai.GetAllChuongTrinhKhuyenMai();

            // Thêm mục “Không áp dụng” ở đầu
            chuongTrinhKhuyenMais.Insert(0, new ChuongTrinhKhuyenMai
            {
                MaKhuyenMai = "",
                TenChuongTrinh = "Không áp dụng",
                PhanTramGiam = null,
                GiaTriGiamToiDa = 0m,
                TrangThai = true
            });

            cboKhuyenMai.DataSource = chuongTrinhKhuyenMais;
            cboKhuyenMai.DisplayMember = "TenChuongTrinh";
            cboKhuyenMai.ValueMember = "MaKhuyenMai";
            cboKhuyenMai.SelectedIndex = 0;
        }
    }
}