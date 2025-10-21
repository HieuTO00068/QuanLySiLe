using BLL_QuanLySiLe;
using DTO_QuanLySiLe;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UTIL_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmThemDonHang : Form
    {
        private BUSKhachHang _busKhachHang = new BUSKhachHang();
        private BUSChuongTrinhKhuyenMai _busChuongTrinhKhuyenMai = new BUSChuongTrinhKhuyenMai();
        private BUSDonHang _busDonHang = new BUSDonHang();
        private BUSNhanVien _busNhanVien = new BUSNhanVien(); // Khởi tạo BUSNhanVien
        private BUSKhoHang _busKhoHang = new BUSKhoHang();   // Khởi tạo BUSKhoHang
        public DonHang DonHangResult { get; private set; }
        private NhanVien nhanVien = AuthUtil.user;
        private DonHang dh;
        private bool _isFromBanHang = false;

        public frmThemDonHang(DonHang initialDonHang = null)
        {
            InitializeComponent();
            DonHangResult = initialDonHang ?? new DonHang();
            if (!string.IsNullOrEmpty(initialDonHang?.MaNhanVien) || initialDonHang?.TongTien > 0)
            {
                _isFromBanHang = true;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maKhachHang = cboMaKhachHang.SelectedValue?.ToString();
                string maKhuyenMai = cboMaKhuyenMai.SelectedValue?.ToString();
                string maKho = cboMaKho.SelectedValue?.ToString();

                string maNhanVien;
                if (_isFromBanHang)
                {
                    maNhanVien = nhanVien?.MaNhanVien;
                }
                else
                {
                    maNhanVien = cboMaNhanVien.SelectedValue?.ToString();
                }

                DateTime ngayTao = dtpNgayTao.Value;

                decimal tongTien;
                if (!decimal.TryParse(txtTongTien.Text.Trim(), out tongTien))
                {
                    MessageBox.Show("Tổng tiền không hợp lệ. Vui lòng nhập một số.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTongTien.Focus();
                    return;
                }

                bool trangThai = radHoatDong.Checked;

                // Kiểm tra các trường bắt buộc
                if (string.IsNullOrEmpty(maKhachHang))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cho đơn hàng!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaKhachHang.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(maNhanVien))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên tạo đơn hàng hoặc đảm bảo đã đăng nhập!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    if (!_isFromBanHang)
                    {
                        cboMaNhanVien.Focus();
                    }
                    return;
                }
                if (string.IsNullOrEmpty(maKho))
                {
                    MessageBox.Show("Vui lòng chọn kho hàng xuất sản phẩm!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaKho.Focus();
                    return;
                }

                if (tongTien < 0)
                {
                    MessageBox.Show("Tổng tiền không thể là số âm!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTongTien.Focus();
                    return;
                }

                // Gán dữ liệu vào đối tượng DonHangResult
                DonHangResult.MaKhachHang = maKhachHang;
                DonHangResult.MaKhuyenMai = string.IsNullOrEmpty(maKhuyenMai) ? null : maKhuyenMai;
                DonHangResult.MaNhanVien = maNhanVien;
                DonHangResult.MaKho = maKho;
                DonHangResult.NgayTao = ngayTao;
                DonHangResult.TongTien = tongTien;
                DonHangResult.TrangThai = trangThai;

                // ***** BƯỚC QUAN TRỌNG: GỌI HÀM THÊM ĐƠN HÀNG VÀO DATABASE *****
                string insertResult = _busDonHang.InsertDH(DonHangResult);

                if (string.IsNullOrEmpty(insertResult))
                {
                    // Thành công
                    MessageBox.Show("Thêm đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Thất bại
                    MessageBox.Show("Lỗi khi thêm đơn hàng vào cơ sở dữ liệu: " + insertResult, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi chuẩn bị thông tin đơn hàng: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearOrderFormControls()
        {
            cboMaKhachHang.SelectedIndex = -1;
            cboMaKhuyenMai.SelectedIndex = -1;
            cboMaKho.SelectedIndex = -1;
            dtpNgayTao.Value = DateTime.Now;
            txtTongTien.Clear();
            radHoatDong.Checked = true;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmThemDonHang_Load(object sender, EventArgs e)
        {
            try
            {
                LoadComboBoxData();
                PopulateFormBasedOnCaller();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxData()
        {
            try
            {
                // Load danh sách khách hàng
                List<KhachHang> dsKhachHang = _busKhachHang.GetKhachHang();
                cboMaKhachHang.DataSource = dsKhachHang;
                cboMaKhachHang.DisplayMember = "TenKhachHang";
                cboMaKhachHang.ValueMember = "MaKhachHang";
                cboMaKhachHang.Text = ""; // Đặt Text để không hiển thị giá trị mặc định

                // Load danh sách chương trình khuyến mãi
                List<ChuongTrinhKhuyenMai> dsChuongTrinhKM = _busChuongTrinhKhuyenMai.GetAllChuongTrinhKhuyenMai();
                cboMaKhuyenMai.DataSource = dsChuongTrinhKM;
                cboMaKhuyenMai.DisplayMember = "TenChuongTrinh";
                cboMaKhuyenMai.ValueMember = "MaKhuyenMai";
                cboMaKhuyenMai.Text = ""; // Đặt Text để không hiển thị giá trị mặc định

                // Load danh sách nhân viên
                List<NhanVien> dsNhanVien = _busNhanVien.GetNhanVien();
                cboMaNhanVien.DataSource = dsNhanVien;
                cboMaNhanVien.DisplayMember = "HoTen"; // Giả định NhanVien có thuộc tính HoTen
                cboMaNhanVien.ValueMember = "MaNhanVien";
                cboMaNhanVien.Text = ""; // Đặt Text để không hiển thị giá trị mặc định

                // Load danh sách kho hàng
                List<KhoHang> dsKhoHang = _busKhoHang.GetAllKhoHang();
                cboMaKho.DataSource = dsKhoHang;
                cboMaKho.DisplayMember = "TenKho"; // Giả định KhoHang có thuộc tính TenKho
                cboMaKho.ValueMember = "MaKho";
                cboMaKho.Text = ""; // Đặt Text để không hiển thị giá trị mặc định
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFormBasedOnCaller()
        {
            try
            {
                txtMaDonHang.Text = _busDonHang.GenerateMaDonHang();
                if (string.IsNullOrEmpty(txtMaDonHang.Text))
                {
                    throw new Exception("Không thể tạo mã đơn hàng tự động.");
                }
                txtMaDonHang.Enabled = false;

                if (_isFromBanHang)
                {
                    // Gán dữ liệu từ DonHangResult (đã được frmBanHang truyền vào)
                    dtpNgayTao.Value = DonHangResult.NgayTao;
                    txtTongTien.Text = DonHangResult.TongTien.ToString();
                    txtTongTien.Enabled = false; // Tổng tiền cố định từ frmBanHang

                    // Gán MaNhanVien từ NhanVienLoggedIn và vô hiệu hóa/ẩn ComboBox nhân viên
                    if (nhanVien != null && !string.IsNullOrEmpty(nhanVien.MaNhanVien))
                    {
                        cboMaNhanVien.SelectedValue = nhanVien.MaNhanVien;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thông tin nhân viên đăng nhập. Vui lòng kiểm tra AuthUtil.user.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        // Đảm bảo ComboBox vẫn hiển thị và cho phép chọn nếu thông tin đăng nhập không có
                        cboMaNhanVien.Enabled = true;
                    }
                    cboMaNhanVien.Enabled = false; // Luôn vô hiệu hóa combobox nhân viên nếu từ frmBanHang

                    radHoatDong.Checked = DonHangResult.TrangThai;
                    radKHoatDong.Checked = !DonHangResult.TrangThai;

                }
                else // Nếu là từ frmQLDonHang (thêm mới hoàn toàn)
                {
                    ClearOrderFormControls(); // Đảm bảo các trường trống
                    txtTongTien.Enabled = true; // Cho phép nhập tổng tiền
                    cboMaNhanVien.Enabled = true; // Cho phép chọn nhân viên
                    cboMaNhanVien.SelectedIndex = -1; // Đảm bảo không chọn gì mặc định
                }

                // Luôn gán lại các giá trị từ DonHangResult nếu có (ví dụ khi frmBanHang truyền vào)
                // Điều này áp dụng cho các trường mà người dùng có thể thay đổi hoặc đã được truyền vào
                if (DonHangResult != null)
                {
                    if (!string.IsNullOrEmpty(DonHangResult.MaKhachHang))
                    {
                        cboMaKhachHang.SelectedValue = DonHangResult.MaKhachHang;
                    }
                    if (!string.IsNullOrEmpty(DonHangResult.MaKhuyenMai))
                    {
                        cboMaKhuyenMai.SelectedValue = DonHangResult.MaKhuyenMai;
                    }
                    if (!string.IsNullOrEmpty(DonHangResult.MaKho))
                    {
                        cboMaKho.SelectedValue = DonHangResult.MaKho;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi điền thông tin form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
