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

namespace GUI_QuanLySiLe
{
    public partial class frmSuaDonHang : Form
    {
        private BUSKhachHang _busKhachHang = new BUSKhachHang();
        private BUSChuongTrinhKhuyenMai _busChuongTrinhKhuyenMai = new BUSChuongTrinhKhuyenMai();
        private BUSDonHang _busDonHang = new BUSDonHang();
        private BUSNhanVien _busNhanVien = new BUSNhanVien(); // Khởi tạo BUSNhanVien
        private BUSKhoHang _busKhoHang = new BUSKhoHang();   // Khởi tạo BUSKhoHang

        private DonHang dh;

        public frmSuaDonHang(DonHang dh)
        {
            InitializeComponent();
            this.dh = dh ?? new DonHang();
        }

        private void loadinfo()
        {
            try
            {
                txtMaDonHang.Text = dh.MaDonHang;
                txtMaDonHang.Enabled = false;

                // Gán SelectedValue để ComboBox tự động chọn mục tương ứng
                if (dh.MaKhachHang != null) cboMaKhachHang.SelectedValue = dh.MaKhachHang;
                else cboMaKhachHang.SelectedIndex = -1;

                if (dh.MaKhuyenMai != null) cboMaKhuyenMai.SelectedValue = dh.MaKhuyenMai;
                else cboMaKhuyenMai.SelectedIndex = -1;

                if (dh.MaNhanVien != null) cboMaNhanVien.SelectedValue = dh.MaNhanVien;
                else cboMaNhanVien.SelectedIndex = -1;

                if (dh.MaKho != null) cboMaKho.SelectedValue = dh.MaKho;
                else cboMaKho.SelectedIndex = -1;

                dtpNgayTao.Value = dh.NgayTao;
                txtTongTien.Text = dh.TongTien.ToString();

                // Kiểm tra và vô hiệu hóa RadioButton nếu đơn hàng đã hoàn thành
                radHoatDong.Checked = dh.TrangThai;
                radKHoatDong.Checked = !dh.TrangThai;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy thông tin từ các control
                string maKhachHang = cboMaKhachHang.SelectedValue?.ToString();
                string maKhuyenMai = cboMaKhuyenMai.SelectedValue?.ToString();
                string maNhanVien = cboMaNhanVien.SelectedValue?.ToString();
                string maKho = cboMaKho.SelectedValue?.ToString();
                DateTime ngayTao = dtpNgayTao.Value;
                bool trangThai = radHoatDong.Checked;

                // --- BƯỚC 1: KIỂM TRA DỮ LIỆU ĐẦU VÀO ---
                if (string.IsNullOrEmpty(maKhachHang) || string.IsNullOrEmpty(maNhanVien) || string.IsNullOrEmpty(maKho))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các trường thông tin bắt buộc.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtTongTien.Text.Trim(), out decimal tongTien) || tongTien < 0)
                {
                    MessageBox.Show("Tổng tiền không hợp lệ. Vui lòng nhập một số dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTongTien.Focus();
                    return;
                }

                // --- BƯỚC 2: GÁN GIÁ TRỊ MỚI VÀO ĐỐI TƯỢNG ---
                // Gán các giá trị mới vào đối tượng dh
                dh.MaKhachHang = maKhachHang;
                dh.MaKhuyenMai = string.IsNullOrEmpty(maKhuyenMai) ? null : maKhuyenMai;
                dh.MaNhanVien = maNhanVien;
                dh.MaKho = maKho;
                dh.NgayTao = ngayTao;
                dh.TongTien = tongTien;
                dh.TrangThai = trangThai; // Cập nhật trạng thái

                // --- BƯỚC 3: GỌI HÀM CẬP NHẬT TỪ BUS ---
                string result = _busDonHang.UpdateDH(dh);

                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Cập nhật đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                // Không đặt cboMaKhachHang.Text = "" ở đây để nó có thể hiển thị giá trị đã chọn từ dh

                // Load danh sách chương trình khuyến mãi
                List<ChuongTrinhKhuyenMai> dsChuongTrinhKM = _busChuongTrinhKhuyenMai.GetAllChuongTrinhKhuyenMai();
                cboMaKhuyenMai.DataSource = dsChuongTrinhKM;
                cboMaKhuyenMai.DisplayMember = "TenChuongTrinh";
                cboMaKhuyenMai.ValueMember = "MaKhuyenMai";
                // Không đặt cboMaKhuyenMai.Text = "" ở đây

                // Load danh sách nhân viên
                List<NhanVien> dsNhanVien = _busNhanVien.GetNhanVien();
                cboMaNhanVien.DataSource = dsNhanVien;
                cboMaNhanVien.DisplayMember = "HoTen"; // Giả định NhanVien có thuộc tính HoTen
                cboMaNhanVien.ValueMember = "MaNhanVien";
                // Không đặt cboMaNhanVien.Text = "" ở đây

                // Load danh sách kho hàng
                List<KhoHang> dsKhoHang = _busKhoHang.GetAllKhoHang();
                cboMaKho.DataSource = dsKhoHang;
                cboMaKho.DisplayMember = "TenKho"; // Giả định KhoHang có thuộc tính TenKho
                cboMaKho.ValueMember = "MaKho";
                // Không đặt cboMaKho.Text = "" ở đây
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmSuaDonHang_Load(object sender, EventArgs e)
        {
            try
            {
                LoadComboBoxData(); // Tải dữ liệu cho tất cả ComboBox trước
                loadinfo();         
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
