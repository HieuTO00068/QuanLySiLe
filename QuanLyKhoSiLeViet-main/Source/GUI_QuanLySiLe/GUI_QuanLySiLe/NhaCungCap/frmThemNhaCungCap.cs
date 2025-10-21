using BLL_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;
using System;
using System.Windows.Forms;

namespace GUI_QuanLySiLe
{
    public partial class frmThemNhaCungCap : Form
    {
        private readonly BUSNhaCungCap _busNhaCungCap = new BUSNhaCungCap();
        private NhaCungCap _ncc;
        private bool _isEditMode;

        public frmThemNhaCungCap(NhaCungCap ncc)
        {
            InitializeComponent();

            // Nếu ncc.MaNCC đã có, coi là Chỉnh sửa; ngược lại là Thêm mới
            _ncc = ncc ?? new NhaCungCap();
            _isEditMode = !string.IsNullOrEmpty(_ncc.MaNCC);
        }

        private void frmThemNhaCungCap_Load(object sender, EventArgs e)
        {
            // Khởi tạo tiêu đề và các trường
            if (_isEditMode)
            {
                this.Text = "Sửa Nhà Cung Cấp";
                txtMaNCC.Text = _ncc.MaNCC;
                txtTenNCC.Text = _ncc.TenNCC;
                txtDiaChi.Text = _ncc.DiaChi;
                txtSoDienThoai.Text = _ncc.SoDienThoai;
                btnThem.Text = "Lưu";
            }
            else
            {
                this.Text = "Thêm Nhà Cung Cấp";
                txtMaNCC.Text = _busNhaCungCap.GenerateMaNCC();
                btnThem.Text = "Thêm";
            }

            txtMaNCC.Enabled = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Validate bắt buộc
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNCC.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoDienThoai.Focus();
                return;
            }

            // Gán lại dữ liệu
            _ncc.MaNCC = txtMaNCC.Text;
            _ncc.TenNCC = txtTenNCC.Text.Trim();
            _ncc.DiaChi = txtDiaChi.Text.Trim();
            _ncc.SoDienThoai = txtSoDienThoai.Text.Trim();
            _ncc.TrangThai = radHoatDong.Checked;

            try
            {
                string result;
                if (_isEditMode)
                {
                    // Update
                    result = _busNhaCungCap.UpdateNCC(_ncc);
                    if (!string.IsNullOrEmpty(result))
                        throw new Exception(result);
                    MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Insert
                    result = _busNhaCungCap.InsertNCC(_ncc);
                    if (!string.IsNullOrEmpty(result))
                        throw new Exception(result);
                    MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtSoDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và phím điều khiển
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
