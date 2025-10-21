using System;
using System.Windows.Forms;
using BLL_QuanLySiLe;
using DTO_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmThemNhanVien : Form
    {
        public delegate void NhanVienAddedHandler(NhanVien nhanVien);
        public event NhanVienAddedHandler NhanVienAdded;

        private NhanVien nhanvien;
        private BUSNhanVien BUSNhanVien = new BUSNhanVien();
        private string text = "Thêm Nhân Viên";
        private string btnText = "Thêm";

        public frmThemNhanVien(NhanVien nv)
        {
            InitializeComponent();
            nhanvien = nv ?? new NhanVien(); // Khởi tạo nếu null
        }

        private void Loadinfo()
        {
            try
            {
                if (string.IsNullOrEmpty(nhanvien.MaNhanVien))
                {
                    text = "Thêm Nhân Viên";
                    btnText = "Thêm";
                    txtMaNV.Text = BUSNhanVien.GenerateMaNhanVien(); // Sinh mã tự động
                    txtMaNV.Enabled = false; // Không cho chỉnh sửa mã
                }
                else
                {
                    text = "Sửa Nhân Viên";
                    btnText = "Sửa";
                    txtMaNV.Text = nhanvien.MaNhanVien;
                    txtMaNV.Enabled = false; // Không cho chỉnh sửa mã
                    txtHoTen.Text = nhanvien.HoTen;
                    txtSoDienThoai.Text = nhanvien.SoDienThoai;
                    txtMatKhau.Text = nhanvien.MatKhau;
                    txtEmail.Text = nhanvien.Email;
                    cboVaiTro.SelectedItem = nhanvien.VaiTro ? "Quản lý" : "Nhân viên";
                    radNam.Checked = nhanvien.GioiTinh;
                    radNu.Checked = !nhanvien.GioiTinh;
                    radHoatDong.Checked = nhanvien.TrangThai;
                    radKHoatDong.Checked = !nhanvien.TrangThai;
                }
                this.Text = text;
                btnThem.Text = btnText;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(nhanvien.MaNhanVien))
            {
                ThemNhanVien(); // Thêm nhân viên mới
            }
            else
            {
                CapNhatNhanVien(); // Cập nhật nhân viên hiện có
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmThemNhanVien_Load(object sender, EventArgs e)
        {
            Loadinfo();
            loadvaiTro();
        }

        private void loadvaiTro()
        {
            cboVaiTro.Items.Clear();
            cboVaiTro.Items.Add("Quản lý");
            cboVaiTro.Items.Add("Nhân viên");
            cboVaiTro.SelectedIndex = 0;
        }

        private void ThemNhanVien()
        {
            try
            {
                string hoTen = txtHoTen.Text.Trim();
                string soDienThoai = txtSoDienThoai.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string email = txtEmail.Text.Trim();
                bool gioiTinh = radNam.Checked;
                bool vaiTro = cboVaiTro.SelectedItem.ToString() == "Quản lý";
                bool trangThai = radHoatDong.Checked; // Lấy trạng thái từ RadioButton

                // Đảm bảo nhân viên mới luôn có TrangThai = true nếu cần
                if (!trangThai) // Nếu người dùng chọn không hoạt động
                {
                    MessageBox.Show("Nhân viên mới phải được đặt trạng thái Hoạt động!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(soDienThoai) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (soDienThoai.Length != 10 || !soDienThoai.All(char.IsDigit))
                {
                    MessageBox.Show("Số điện thoại phải có 10 chữ số và chỉ chứa số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo đối tượng NhanVien mới
                nhanvien.MaNhanVien = txtMaNV.Text; // Mã đã được sinh tự động
                nhanvien.HoTen = hoTen;
                nhanvien.SoDienThoai = soDienThoai;
                nhanvien.MatKhau = matKhau;
                nhanvien.Email = email;
                nhanvien.GioiTinh = gioiTinh;
                nhanvien.VaiTro = vaiTro;
                nhanvien.TrangThai = trangThai;

                // Gọi BUS để thêm nhân viên
                BUSNhanVien.InsertNhanVien(nhanvien);
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kích hoạt event để thông báo cho frmQLNhanVien
                NhanVienAdded?.Invoke(nhanvien);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatNhanVien()
        {
            try
            {
                string hoTen = txtHoTen.Text.Trim();
                string soDienThoai = txtSoDienThoai.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string email = txtEmail.Text.Trim();
                bool gioiTinh = radNam.Checked;
                bool vaiTro = cboVaiTro.SelectedItem.ToString() == "Quản lý";
                bool trangThai = radHoatDong.Checked;

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(soDienThoai) || string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (soDienThoai.Length != 10 || !soDienThoai.All(char.IsDigit))
                {
                    MessageBox.Show("Số điện thoại phải có 10 chữ số và chỉ chứa số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Cập nhật đối tượng nhanvien
                nhanvien.HoTen = hoTen;
                nhanvien.SoDienThoai = soDienThoai;
                nhanvien.MatKhau = matKhau;
                nhanvien.Email = email;
                nhanvien.GioiTinh = gioiTinh;
                nhanvien.VaiTro = vaiTro;
                nhanvien.TrangThai = trangThai;

                // Gọi BUS để cập nhật nhân viên
                BUSNhanVien.UpdateNhanVien(nhanvien);
                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}