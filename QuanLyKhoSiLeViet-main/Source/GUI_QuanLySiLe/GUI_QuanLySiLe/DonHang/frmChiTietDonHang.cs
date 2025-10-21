using BLL_QuanLySiLe;
using BUS_QuanLySiLe;
using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;
using System;
using System.Collections.Generic;
using System.IO;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_QuanLySiLe
{
    public partial class frmChiTietDonHang : Form
    {
        private KhachHang khachHang;
        private DonHang donHang;
        private BUSLoaiSanPham _busLoaiSanPham = new BUSLoaiSanPham();
        private BUSSanPham _busSanPham = new BUSSanPham();
        private BUSChuongTrinhKhuyenMai _busChuongTrinhKhuyenMai = new BUSChuongTrinhKhuyenMai();
        private List<SanPham> lstSanPham;
        private List<ChiTietDonHang> lstChiTietDonHang;
        private SanPham _selectedProductForAdd;
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private BUSChiTietDonHang _busChiTietDonHang = new BUSChiTietDonHang();
        List<ChuongTrinhKhuyenMai> chuongTrinhKhuyenMais = new List<ChuongTrinhKhuyenMai>();
        private ChuongTrinhKhuyenMai khuyenMai;
        private BUSDonHang _busDonHang = new BUSDonHang();
        private bool isActive = true;
        private KhoHang khoHang = new KhoHang();
        private string _maDonHang;
        private bool _maSanPham;
        private ScaleControls scaleControls = new ScaleControls();

        public frmChiTietDonHang(string maDonHang, KhachHang kh, DonHang dh, ChuongTrinhKhuyenMai km)
        {
            InitializeComponent();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            _maDonHang = maDonHang;
            khachHang = kh;
            donHang = dh;
            khuyenMai = km;
            lstChiTietDonHang = new List<ChiTietDonHang>();
            lstSanPham = new List<SanPham>();
            isActive = dh.TrangThai; 
        }

        private void ActiveTransfer()
        {
            // Nếu đơn hàng đã hoàn thành (isActive = true), vô hiệu hóa các nút chỉnh sửa
            if (isActive)
            {
                btnThemChiTiet.Enabled = false;
                btnXoaChiTiet.Enabled = false;
                dgvChiTietDH.ReadOnly = true; // Ngăn chặn chỉnh sửa trực tiếp trên DataGridView
                // Có thể ẩn hoặc vô hiệu hóa thêm các control khác nếu cần
            }
            else
            {
                btnThemChiTiet.Enabled = true;
                btnXoaChiTiet.Enabled = true;
                dgvChiTietDH.ReadOnly = false; // Cho phép chỉnh sửa số lượng trên DataGridView
            }
        }

        private void LoadInfo()
        {
            lblChuSoHuu.Text = $"{khachHang.MaKhachHang} - {khachHang.TenKhachHang}"; // Hiển thị thông tin khách hàng
            lblMaPhieu.Text = donHang.MaDonHang;
            lblNgayLap.Text = donHang.NgayTao.ToString("dd/MM/yyyy HH:mm:ss"); // Format thời gian đầy đủ hơn
        }

        private void frmChiTietDonHang_Load(object sender, EventArgs e)
        {
            LoadLoaiSanPham();
            LoadInfo();
            LoadSanPham(donHang.TrangThai);
            LoadChiTietDonHang(donHang.MaDonHang);
            CalculateTotals();
            loadkhuyenmai(); 
            LoadThanhToanFields(); // Khởi tạo các trường thanh toán
            ActiveTransfer(); // Kích hoạt/vô hiệu hóa các điều khiển dựa trên trạng thái đơn hàng
            scaleControls.RegisterControls(this);
            if (khuyenMai != null && !string.IsNullOrEmpty(khuyenMai.MaKhuyenMai))
            {
                // Tìm đối tượng khuyến mãi trong danh sách 'chuongTrinhKhuyenMais'
                // Đây là danh sách mà cboKhuyenMai đang sử dụng làm DataSource
                var promoToSelect = chuongTrinhKhuyenMais.FirstOrDefault(kmItem => kmItem.MaKhuyenMai == khuyenMai.MaKhuyenMai);

                if (promoToSelect != null)
                {
                    cboKhuyenMai.SelectedItem = promoToSelect; // Gán đối tượng tìm được vào SelectedItem
                }
                else
                {
                    // Trường hợp khuyến mãi không tìm thấy trong danh sách (có thể không hoạt động nữa)
                    cboKhuyenMai.SelectedIndex = -1; // Bỏ chọn
                    lblTongTienGiam.Text = "Không áp dụng KM (Khuyến mãi không tồn tại hoặc đã hết hạn)";
                }
            }
            else
            {
                // Trường hợp đơn hàng không có khuyến mãi
                cboKhuyenMai.SelectedIndex = -1; // Bỏ chọn
                lblTongTienGiam.Text = "Không áp dụng KM";
            }
            CalculateTotals();
        }

        private void LoadSanPham(bool trangThai)
        {
            try
            {
                lstSanPham = _busSanPham.GetAll();
                if (lstSanPham == null || lstSanPham.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm nào đang bán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvChonSanPham.DataSource = null;
                    return;
                }
                lstSanPham = _busSanPham.SelectAllActiveProducts(trangThai);
                dgvChonSanPham.DataSource = lstSanPham;

                // Cấu hình DataGridView
                dgvChonSanPham.Columns["MaSanPham"].HeaderText = "Mã SP";
                dgvChonSanPham.Columns["TenSanPham"].HeaderText = "Tên SP";
                dgvChonSanPham.Columns["GiaSi"].HeaderText = "Giá Sỉ";
                dgvChonSanPham.Columns["GiaLe"].HeaderText = "Giá Lẻ";
                dgvChonSanPham.Columns["SoLuongTon"].HeaderText = "Tồn Kho";
                dgvChonSanPham.Columns["MaLoaiSP"].Visible = false;
                dgvChonSanPham.Columns["MoTa"].Visible = false;
                dgvChonSanPham.Columns["HinhAnh"].Visible = false;
                dgvChonSanPham.Columns["DonVi"].Visible = false;
                dgvChonSanPham.Columns["TrangThai"].Visible = false;
                dgvChonSanPham.Columns["TrangThaiText"].Visible = false;

                dgvChonSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       private void LoadChiTietDonHang(string maDonHang)
{
    try
    {
        lstChiTietDonHang = _busChiTietDonHang.GetChiTietByMaDonHang(maDonHang); 
        if (lstChiTietDonHang == null || lstChiTietDonHang.Count == 0)
        {
            dgvChiTietDH.DataSource = null;
            return; 
        }

        dgvChiTietDH.DataSource = null; 
        dgvChiTietDH.DataSource = lstChiTietDonHang;

        dgvChiTietDH.Columns["MaChiTietDH"].Visible = false;
        dgvChiTietDH.Columns["MaDonHang"].Visible = false;
        dgvChiTietDH.Columns["MaSanPham"].HeaderText = "Mã SP";
        dgvChiTietDH.Columns["SoLuong"].HeaderText = "Số Lượng";
        dgvChiTietDH.Columns["DonGia"].HeaderText = "Đơn Giá";
        dgvChiTietDH.Columns["ThanhTien"].HeaderText = "Thành Tiền";
        dgvChiTietDH.Columns["GiamGia"].HeaderText = "Giảm Giá";
        dgvChiTietDH.Columns["DonGia"].DefaultCellStyle.Format = "N0";
        dgvChiTietDH.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
        dgvChiTietDH.Columns["GiamGia"].DefaultCellStyle.Format = "N0";

        dgvChiTietDH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        if (!isActive)
        {
            dgvChiTietDH.Columns["SoLuong"].ReadOnly = false;
            dgvChiTietDH.Columns["GiamGia"].ReadOnly = false;
        }
        else
        {
            dgvChiTietDH.Columns["SoLuong"].ReadOnly = true;
            dgvChiTietDH.Columns["GiamGia"].ReadOnly = true;
        }

        // 4. Recalculate totals after loading details
        CalculateTotals();
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error loading order details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

        private void LoadThanhToanFields()
        {
            // Đặt giá trị ban đầu cho các trường thanh toán
            txtSPChon.Text = "";
            nudSoLuong.Value = 0; // Đặt về 0 thay vì chuỗi "0"
            txtDonGiaGoc.Text = "0";
        }

        private void dgvChonSanPham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (isActive)
            {
                MessageBox.Show("Đơn hàng đã hoàn thành, không thể thêm sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (e.RowIndex >= 0 && e.RowIndex < dgvChonSanPham.Rows.Count)
            {
                _selectedProductForAdd = dgvChonSanPham.Rows[e.RowIndex].DataBoundItem as SanPham;

                if (_selectedProductForAdd != null)
                {
                    txtSPChon.Text = _selectedProductForAdd.TenSanPham;
                    decimal giaHienThi = _selectedProductForAdd.GiaLe;
                    if (khachHang != null && khachHang.LoaiKhachHang == "Sỉ")
                    {
                        giaHienThi = _selectedProductForAdd.GiaSi;
                    }
                    txtDonGiaGoc.Text = giaHienThi.ToString("N0");
                    nudSoLuong.Value = 1;
                    nudSoLuong.Focus();
                }
            }
        }

        private void dgvChiTietDH_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (isActive)
            {
                // Không cần messagebox ở đây vì ActiveTransfer đã vô hiệu hóa chỉnh sửa
                return;
            }

            if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "SoLuong" || dgvChiTietDH.Columns[e.ColumnIndex].Name == "GiamGia")
            {
                try
                {
                    ChiTietDonHang editedItem = dgvChiTietDH.Rows[e.RowIndex].DataBoundItem as ChiTietDonHang;
                    if (editedItem == null) return;

                    // Lấy giá trị mới từ cell
                    int newSoLuong = editedItem.SoLuong; // Giữ giá trị cũ phòng trường hợp lỗi
                    decimal newGiamGia = (decimal)editedItem.GiamGia; // Giữ giá trị cũ phòng trường hợp lỗi

                    if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "SoLuong")
                    {
                        if (!int.TryParse(dgvChiTietDH.Rows[e.RowIndex].Cells["SoLuong"].Value?.ToString(), out newSoLuong) || newSoLuong <= 0)
                        {
                            MessageBox.Show("Số lượng phải là một số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            dgvChiTietDH.Rows[e.RowIndex].Cells["SoLuong"].Value = editedItem.SoLuong; // Khôi phục giá trị cũ
                            return;
                        }
                    }
                    else if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "GiamGia")
                    {
                        if (!decimal.TryParse(dgvChiTietDH.Rows[e.RowIndex].Cells["GiamGia"].Value?.ToString(), out newGiamGia) || newGiamGia < 0)
                        {
                            MessageBox.Show("Giảm giá phải là một số không âm.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            dgvChiTietDH.Rows[e.RowIndex].Cells["GiamGia"].Value = editedItem.GiamGia; // Khôi phục giá trị cũ
                            return;
                        }
                    }

                    SanPham currentProduct = _busSanPham.GetById(editedItem.MaSanPham); // Lấy thông tin sản phẩm từ BUS

                    if (currentProduct != null)
                    {
                        // Nếu là chỉnh sửa số lượng, kiểm tra số lượng tồn
                        if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "SoLuong")
                        {
                            if (newSoLuong > currentProduct.SoLuongTon)
                            {
                                MessageBox.Show($"Số lượng yêu cầu '{newSoLuong}' vượt quá số lượng tồn kho '{currentProduct.SoLuongTon}' cho sản phẩm '{currentProduct.TenSanPham}'.", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                dgvChiTietDH.Rows[e.RowIndex].Cells["SoLuong"].Value = editedItem.SoLuong; // Khôi phục giá trị cũ
                                return;
                            }
                            editedItem.SoLuong = newSoLuong;
                        }
                        else if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "GiamGia")
                        {
                            // Kiểm tra giảm giá không vượt quá tổng tiền của chi tiết đó
                            if (newGiamGia > (editedItem.SoLuong * editedItem.DonGia))
                            {
                                MessageBox.Show("Số tiền giảm giá không thể lớn hơn thành tiền của sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                dgvChiTietDH.Rows[e.RowIndex].Cells["GiamGia"].Value = editedItem.GiamGia; // Khôi phục giá trị cũ
                                return;
                            }
                            editedItem.GiamGia = newGiamGia;
                        }

                        // Cập nhật chi tiết đơn hàng trong database
                        string result = _busChiTietDonHang.UpdateChiTietDonHang(editedItem);

                        if (string.IsNullOrEmpty(result))
                        {
                            // Cập nhật lại dgv và tính tổng tiền
                            LoadChiTietDonHang(_maDonHang); // Tải lại chi tiết đơn hàng để cập nhật hiển thị và tính toán Thành Tiền trong DTO
                            CalculateTotals();
                            MessageBox.Show("Cập nhật chi tiết đơn hàng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Lỗi cập nhật chi tiết đơn hàng: " + result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            // Khôi phục giá trị cũ nếu có lỗi
                            if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "SoLuong")
                                dgvChiTietDH.Rows[e.RowIndex].Cells["SoLuong"].Value = editedItem.SoLuong;
                            else if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "GiamGia")
                                dgvChiTietDH.Rows[e.RowIndex].Cells["GiamGia"].Value = editedItem.GiamGia;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thông tin sản phẩm để kiểm tra tồn kho.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // Khôi phục giá trị cũ
                        if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "SoLuong")
                            dgvChiTietDH.Rows[e.RowIndex].Cells["SoLuong"].Value = editedItem.SoLuong;
                        else if (dgvChiTietDH.Columns[e.ColumnIndex].Name == "GiamGia")
                            dgvChiTietDH.Rows[e.RowIndex].Cells["GiamGia"].Value = editedItem.GiamGia;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi chỉnh sửa chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            if (isActive)
            {
                MessageBox.Show("Đơn hàng đã hoàn thành, không thể thêm chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_selectedProductForAdd == null)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm từ danh sách để thêm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuongThem = (int)nudSoLuong.Value;
            if (soLuongThem <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudSoLuong.Focus();
                return;
            }

            try
            {
                decimal donGiaApDung = khachHang != null && khachHang.LoaiKhachHang == "Sỉ" ? _selectedProductForAdd.GiaSi : _selectedProductForAdd.GiaLe;

                ChiTietDonHang existingChiTiet = lstChiTietDonHang.FirstOrDefault(ct => ct.MaSanPham == _selectedProductForAdd.MaSanPham);

                if (existingChiTiet != null)
                {
                    // Trường hợp cập nhật số lượng cho sản phẩm đã có
                    int newTotalSoLuong = existingChiTiet.SoLuong + soLuongThem;

                    if (newTotalSoLuong > _selectedProductForAdd.SoLuongTon)
                    {
                        MessageBox.Show($"Tổng số lượng sản phẩm '{_selectedProductForAdd.TenSanPham}' trong đơn hàng ({newTotalSoLuong}) sẽ vượt quá số lượng tồn ({_selectedProductForAdd.SoLuongTon}).", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    existingChiTiet.SoLuong = newTotalSoLuong;
                    // Giữ nguyên Đơn Giá và Giảm Giá nếu không có logic đặc biệt để thay đổi chúng khi tăng số lượng
                    // Nếu giá có thể thay đổi (ví dụ: áp dụng khuyến mãi mới), cần xem xét lại
                    string result = _busChiTietDonHang.UpdateChiTietDonHang(existingChiTiet);

                    if (!string.IsNullOrEmpty(result))
                    {
                        MessageBox.Show("Cập nhật số lượng chi tiết đơn hàng không thành công: " + result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    MessageBox.Show("Cập nhật số lượng sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    // Trường hợp thêm sản phẩm mới vào chi tiết đơn hàng
                    if (soLuongThem > _selectedProductForAdd.SoLuongTon)
                    {
                        MessageBox.Show($"Sản phẩm '{_selectedProductForAdd.TenSanPham}' chỉ còn {_selectedProductForAdd.SoLuongTon} sản phẩm. Không đủ số lượng yêu cầu.", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        nudSoLuong.Focus();
                        return;
                    }

                    ChiTietDonHang newChiTiet = new ChiTietDonHang
                    {
                        MaChiTietDH = _busChiTietDonHang.GenerateMaChiTietDonHang(), // Sinh mã mới
                        MaDonHang = _maDonHang,
                        MaSanPham = _selectedProductForAdd.MaSanPham,
                        SoLuong = soLuongThem,
                        DonGia = donGiaApDung,
                        GiamGia = 0 // Mặc định không giảm giá khi thêm mới
                    };

                    string result = _busChiTietDonHang.InsertChiTietDonHang(newChiTiet);

                    if (!string.IsNullOrEmpty(result))
                    {
                        MessageBox.Show("Thêm chi tiết đơn hàng không thành công: " + result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    MessageBox.Show("Thêm sản phẩm vào đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Luôn cập nhật lại DataGridView và tính tổng tiền sau mọi thao tác thêm/cập nhật
                LoadChiTietDonHang(_maDonHang);
                CalculateTotals();

                // Clear các trường sau khi thêm thành công
                txtSPChon.Text = "";
                txtDonGiaGoc.Text = "0";
                nudSoLuong.Value = 0;
                _selectedProductForAdd = null; // Xóa sản phẩm đã chọn
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm/cập nhật chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaChiTiet_Click(object sender, EventArgs e)
        {
            if (isActive)
            {
                MessageBox.Show("Đơn hàng đã hoàn thành, không thể xóa chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgvChiTietDH.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một chi tiết đơn hàng để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa chi tiết đơn hàng đã chọn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                bool hasError = false;
                foreach (DataGridViewRow row in dgvChiTietDH.SelectedRows)
                {
                    ChiTietDonHang selectedChiTiet = row.DataBoundItem as ChiTietDonHang;
                    if (selectedChiTiet != null)
                    {
                        string result = _busChiTietDonHang.DeleteChiTietDonHang(selectedChiTiet.MaChiTietDH);
                        if (!string.IsNullOrEmpty(result))
                        {
                            MessageBox.Show($"Xóa chi tiết đơn hàng '{selectedChiTiet.MaChiTietDH}' không thành công: {result}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            hasError = true;
                            // Không return ở đây để tiếp tục xóa các chi tiết khác nếu có
                        }
                    }
                }

                if (!hasError)
                {
                    MessageBox.Show("Xóa chi tiết đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadChiTietDonHang(_maDonHang); // Tải lại dgv sau khi xóa
                CalculateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateTotals()
        {
            decimal tongTienHangTruocKM = 0;
            decimal tongTienGiamTuChiTiet = 0; // Đổi tên biến để phân biệt
            int totalSLSanPham = 0;

            foreach (ChiTietDonHang ct in lstChiTietDonHang)
            {
                tongTienHangTruocKM += (decimal)(ct.SoLuong * ct.DonGia);
                tongTienGiamTuChiTiet += (decimal)ct.GiamGia; // Giảm giá đã có trên từng chi tiết sản phẩm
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
                donHang.MaKhuyenMai = selectedKM.MaKhuyenMai;
            }
            else
            {
                // Nếu không có khuyến mãi nào được chọn, hoặc chọn "Không áp dụng"
                donHang.MaKhuyenMai = null; // Hoặc gán một giá trị mặc định cho "không có KM"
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
            donHang.TongTien = tongThanhToan;
            //donHang.MaKhuyenMai đã được cập nhật ở trên
        }

        private void LoadLoaiSanPham()
        {
            try
            {
                List<LoaiSanPham> dsLoaiSP = _busLoaiSanPham.GetAllLoaiSanPham();
                LoaiSanPham tatCa = new LoaiSanPham { MaLoaiSP = "", TenLoai = "Tất cả Loại Sản Phẩm" };
                dsLoaiSP.Insert(0, tatCa);

                cboLoc.DataSource = dsLoaiSP;
                cboLoc.DisplayMember = "TenLoai";
                cboLoc.ValueMember = "MaLoaiSP";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadkhuyenmai()
        {
            chuongTrinhKhuyenMais = _busChuongTrinhKhuyenMai.GetAllChuongTrinhKhuyenMai();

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

        private void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedMaLoai = cboLoc.SelectedValue?.ToString();

                List<SanPham> ketQuaLoc;
                if (string.IsNullOrEmpty(selectedMaLoai))
                {
                    ketQuaLoc = _busSanPham.GetAll(); // Lấy tất cả sản phẩm đang bán
                }
                else
                {
                    ketQuaLoc = _busSanPham.FilterByLoaiSanPham(selectedMaLoai);
                    ketQuaLoc = ketQuaLoc.Where(sp => sp.TrangThai == true).ToList(); // Đảm bảo chỉ hiển thị sản phẩm đang bán
                }

                if (ketQuaLoc != null && ketQuaLoc.Count > 0)
                {
                    dgvChonSanPham.DataSource = ketQuaLoc;
                    // Đảm bảo cấu hình cột được giữ nguyên hoặc cấu hình lại nếu DataSource thay đổi hoàn toàn
                    ConfigureDgvChonSanPhamColumns();
                }
                else
                {
                    dgvChonSanPham.DataSource = null;
                    MessageBox.Show("Không tìm thấy sản phẩm nào với loại đã chọn hoặc đang bán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm riêng để cấu hình cột cho dgvChonSanPham để tránh trùng lặp code
        private void ConfigureDgvChonSanPhamColumns()
        {
            dgvChonSanPham.Columns["MaSanPham"].HeaderText = "Mã SP";
            dgvChonSanPham.Columns["TenSanPham"].HeaderText = "Tên SP";
            dgvChonSanPham.Columns["GiaSi"].HeaderText = "Giá Sỉ";
            dgvChonSanPham.Columns["GiaLe"].HeaderText = "Giá Lẻ";
            dgvChonSanPham.Columns["SoLuongTon"].HeaderText = "Tồn Kho";

            dgvChonSanPham.Columns["MaLoaiSP"].Visible = false;
            dgvChonSanPham.Columns["MoTa"].Visible = false;
            dgvChonSanPham.Columns["HinhAnh"].Visible = false;
            dgvChonSanPham.Columns["DonVi"].Visible = false;
            dgvChonSanPham.Columns["TrangThai"].Visible = false;

            dgvChonSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                // Chỉ lưu phiếu nếu trạng thái chưa hoàn thành
                if (!donHang.TrangThai)
                {
                    // Kiểm tra xem đơn hàng có chi tiết nào không
                    if (lstChiTietDonHang == null || lstChiTietDonHang.Count == 0)
                    {
                        MessageBox.Show("Đơn hàng không có sản phẩm nào. Vui lòng thêm sản phẩm trước khi lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // --- BƯỚC 1: GIẢM TỒN KHO CHO TỪNG SẢN PHẨM ---
                    bool hasInventoryError = false;

                    // Giả định bạn có một biến để lưu trữ mã kho, ví dụ: "KH001"
                    // Bạn cần thay thế "KH001" bằng mã kho thực tế của đơn hàng.
                    KhoHang khoHang = _busKhoHang.GetById(donHang.MaKho); 
                    string maKho = khoHang.MaKho;

                    foreach (ChiTietDonHang chiTiet in lstChiTietDonHang)
                    {
                        // Gọi phương thức UpdateSoLuongTon với 3 tham số
                        // `luongThayDoi` sẽ là số lượng sản phẩm trong chi tiết đơn hàng, và nó là số âm để giảm tồn kho.
                        int luongThayDoi = -chiTiet.SoLuong;

                        string result = _busSanPham.UpdateSoLuongTon(chiTiet.MaSanPham, maKho, luongThayDoi);

                        if (!string.IsNullOrEmpty(result))
                        {
                            MessageBox.Show($"Lỗi giảm tồn kho sản phẩm '{chiTiet.MaSanPham}': {result}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            hasInventoryError = true;
                            // Nếu có lỗi, có thể bạn muốn dừng toàn bộ quá trình và rollback
                            return;
                        }
                    }

                    // Nếu có lỗi tồn kho, không cập nhật trạng thái đơn hàng
                    if (hasInventoryError)
                    {
                        MessageBox.Show("Có lỗi xảy ra khi cập nhật tồn kho. Vui lòng kiểm tra lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // --- BƯỚC 2: CẬP NHẬT TRẠNG THÁI ĐƠN HÀNG VÀ TỔNG TIỀN CUỐI CÙNG ---
                    // Cập nhật lại tổng tiền một lần nữa để đảm bảo chính xác
                    CalculateTotals();

                    donHang.TrangThai = true;
                    string updateOrderResult = _busDonHang.UpdateDH(donHang);

                    if (!string.IsNullOrEmpty(updateOrderResult))
                    {
                        MessageBox.Show("Lỗi khi cập nhật trạng thái đơn hàng: " + updateOrderResult, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // Nếu cập nhật đơn hàng thất bại, bạn nên xem xét việc rollback lại tồn kho đã giảm ở bước 1
                        return;
                    }

                    MessageBox.Show("Đơn hàng đã được hoàn thành và tồn kho đã được cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đơn hàng đã hoàn thành trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hoàn thành đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnInPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                CalculateTotals();

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveFileDialog.Title = "Lưu Hóa Đơn PDF";
                saveFileDialog.FileName = $"HoaDon_{donHang.MaDonHang}.pdf";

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

                    Paragraph title = new Paragraph("HÓA ĐƠN BÁN HÀNG", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    doc.Add(new Paragraph(" ", normalFont));

                    doc.Add(new Paragraph($"Mã Đơn Hàng: {donHang.MaDonHang}", normalFont));
                    doc.Add(new Paragraph($"Ngày Lập: {donHang.NgayTao:dd/MM/yyyy HH:mm:ss}", normalFont));
                    doc.Add(new Paragraph($"Khách Hàng: {khachHang.TenKhachHang} ({khachHang.MaKhachHang})", normalFont));
                    doc.Add(new Paragraph($"Địa Chỉ: {khachHang.DiaChi}", normalFont));
                    doc.Add(new Paragraph($"Điện Thoại: {khachHang.SoDienThoai}", normalFont));
                    doc.Add(new Paragraph("----------------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph("CHI TIẾT ĐƠN HÀNG:", headerFont));
                    doc.Add(new Paragraph("----------------------------------------------------------------------------------------------------", normalFont));

                    PdfPTable table = new PdfPTable(6);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 1.5f, 3f, 1f, 1.5f, 1.5f, 1.5f }); 

                    table.AddCell(new PdfPCell(new Phrase("Mã SP", boldFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Tên Sản Phẩm", boldFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("SL", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Đơn Giá", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Giảm Giá", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Thành Tiền", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });

                    foreach (var ct in lstChiTietDonHang)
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

                    doc.Add(new Paragraph("----------------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph($"Tổng Số Lượng SP: {lblSLSanPham.Text}", normalFont));
                    doc.Add(new Paragraph($"Tổng Tiền Hàng (Trước KM): {lblTongTienHangTruocKM.Text}", normalFont));
                    doc.Add(new Paragraph($"Tổng Tiền Giảm: {lblTongTienGiam.Text}", normalFont));
                    doc.Add(new Paragraph($"Mã Khuyến Mãi: {donHang.MaKhuyenMai ?? "Không có"}", normalFont));
                    doc.Add(new Paragraph("----------------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph($"TỔNG THANH TOÁN: {lblTongThanhToan.Text}", boldFont));
                    doc.Add(new Paragraph("====================================================================================================", normalFont));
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

        private void txtMaKhuyenMai_TextChanged(object sender, EventArgs e)
        {
        }

        private void nudSoLuong_ValueChanged_1(object sender, EventArgs e)
        {
            if (_selectedProductForAdd != null)
            {
                if (nudSoLuong.Value > _selectedProductForAdd.SoLuongTon)
                {
                    MessageBox.Show($"Sản phẩm '{_selectedProductForAdd.TenSanPham}' chỉ còn {_selectedProductForAdd.SoLuongTon} sản phẩm. Vui lòng nhập số lượng nhỏ hơn hoặc bằng số lượng tồn.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudSoLuong.Value = _selectedProductForAdd.SoLuongTon; // Đặt lại về số lượng tồn tối đa
                }
            }
        }

        private void dgvChonSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmChiTietDonHang_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this); 
        }


    }
}


