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
    public partial class frmThemKhoHang : Form
    {
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private KhoHang khoHang;
        private BUSSanPham _busSanPham = new BUSSanPham();
        public frmThemKhoHang(KhoHang kh)
        {
            InitializeComponent();
            this.khoHang = kh ?? new KhoHang();
        }

        private void loadinfo()
        {
            try
            {
                txtMaKho.Text = _busKhoHang.GenerateMaKhoHang();
                if (string.IsNullOrEmpty(txtMaKho.Text))
                {
                    throw new Exception("Không thể tạo mã kho hàng tự động.");
                }
                txtMaKho.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin kho hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void LoadDSSanPham()
        {
            try
            {
                List<SanPham> dsSanPham = _busSanPham.GetSanPhamForCBO();
                cboMaSanPham.DataSource = dsSanPham;
                cboMaSanPham.DisplayMember = "TenSanPham";
                cboMaSanPham.ValueMember = "MaSanPham";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string tenKho = txtTenKho.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                string maSanPham = string.Empty;
                if (cboMaSanPham.SelectedItem is SanPham selectedSp)
                {
                    maSanPham = selectedSp.MaSanPham;
                }
                else if (cboMaSanPham.SelectedValue != null) // Nếu DataSource là DataTable
                {
                    maSanPham = cboMaSanPham.SelectedValue.ToString();
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaSanPham.Focus();
                    return;
                }

                string soLuongText = txtSoLuong.Text.Trim(); // Đổi tên để dễ phân biệt
                DateTime ngayCapNhat = dtpNgayCapNhat.Value;
                bool trangThai = radHoatDong.Checked;

                // --- Kiểm tra nhập liệu ---
                if (string.IsNullOrEmpty(tenKho))
                {
                    MessageBox.Show("Vui lòng điền tên kho hàng!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenKho.Focus();
                    return;
                }

                // DiaChi có thể null trên DB, nhưng ở đây bạn bắt buộc nhập
                if (string.IsNullOrEmpty(diaChi))
                {
                    MessageBox.Show("Vui lòng điền địa chỉ kho hàng!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiaChi.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(soLuongText))
                {
                    MessageBox.Show("Vui lòng điền số lượng tồn kho!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoLuong.Focus(); // Sửa lỗi focus
                    return;
                }

                // Chuyển đổi số lượng sang int, nếu không thành công thì là 0
                if (!int.TryParse(soLuongText, out int soLuongInt))
                {
                    MessageBox.Show("Số lượng không hợp lệ. Vui lòng nhập số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoLuong.Focus();
                    return;
                }
                if (soLuongInt < 0) // Thêm kiểm tra số lượng >= 0 theo CHECK constraint
                {
                    MessageBox.Show("Số lượng phải là số không âm.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoLuong.Focus();
                    return;
                }


                KhoHang newKho = new KhoHang
                {
                    MaKho = txtMaKho.Text, // <--- THÊM DÒNG NÀY: GÁN MÃ KHO VÀO ĐỐI TƯỢNG
                    TenKho = tenKho,
                    DiaChi = diaChi,
                    MaSanPham = maSanPham,
                    SoLuong = soLuongInt, // Sử dụng giá trị đã parse
                    NgayCapNhat = ngayCapNhat,
                    TrangThai = trangThai
                };

                // Gọi phương thức InsertKhoHang của BUS và nhận kết quả trả về
                string result = _busKhoHang.InsertKhoHang(newKho);

                if (string.IsNullOrEmpty(result)) // Nếu chuỗi rỗng, nghĩa là thành công
                {
                    MessageBox.Show("Thêm kho hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearOrderFormControls();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Hiển thị thông báo lỗi từ DAL/BUS
                    MessageBox.Show(result, "Lỗi thêm kho hàng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi cố gắng thêm kho hàng: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmThemKhoHang_Load(object sender, EventArgs e)
        {
            try
            {
                loadinfo();
                ClearOrderFormControls();
                LoadDSSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearOrderFormControls()
        {
            txtTenKho.Clear();
            txtDiaChi.Clear();
            txtSoLuong.Clear();
            cboMaSanPham.SelectedIndex = -1;
            txtTenKho.Focus();
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }
        }
    }
}
