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
    public partial class frmSuaThanhToan : Form
    {
        private BUSThanhToan _busThanhToan = new BUSThanhToan();
        private BUSDonHang _busDonHang = new BUSDonHang();
        private ThanhToan thanhToan;
        public frmSuaThanhToan(ThanhToan tt)
        {
            InitializeComponent();
            this.thanhToan = tt ?? new ThanhToan();
        }

        private void LoadDonHang()
        {
            try
            {
                List<DonHang> dsDonHang = _busDonHang.GetAllDonHang();
                if (dsDonHang != null && dsDonHang.Count > 0)
                {
                    cboDonHang.DataSource = dsDonHang;
                    cboDonHang.DisplayMember = "MaDonHang";
                    cboDonHang.ValueMember = "MaDonHang";
                }
                else
                {
                    MessageBox.Show("Không có đơn hàng nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadInfo()
        {
            try
            {
                txtMaThanhToan.Text = thanhToan.MaThanhToan;
                txtMaThanhToan.Enabled = false;
                if (!string.IsNullOrEmpty(thanhToan.MaDonHang))
                {
                    cboDonHang.SelectedValue = thanhToan.MaDonHang;
                }
                else
                {
                    cboDonHang.SelectedIndex = -1;
                }
                txtPhuongThucThanhToan.Text = thanhToan.PhuongThucThanhToan;
                txtSoTienThanhToan.Text = thanhToan.SoTienThanhToan.ToString();
                dtpNgayThanhToan.Value = (DateTime)thanhToan.NgayThanhToan;
                txtGhiChu.Text = thanhToan.GhiChu;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmSuaThanhToan_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDonHang();
                LoadInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string maDonHang = cboDonHang.SelectedValue.ToString(); 
                string phuongThucThanhToan = txtPhuongThucThanhToan.Text.Trim();
                DateTime ngayThanhToan = dtpNgayThanhToan.Value;
                string ghiChu = txtGhiChu.Text.Trim();

                decimal soTienThanhToan;

                if (!decimal.TryParse(txtSoTienThanhToan.Text.Trim(), out soTienThanhToan))
                {
                    MessageBox.Show("Số tiền thanh toán không hợp lệ. Vui lòng nhập một số.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoTienThanhToan.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(phuongThucThanhToan))
                {
                    MessageBox.Show("Vui lòng điền phương thức thanh toán!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhuongThucThanhToan.Focus();
                    return;
                }

                if (soTienThanhToan <= 0)
                {
                    MessageBox.Show("Số tiền thanh toán phải lớn hơn 0.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoTienThanhToan.Focus();
                    return;
                }
                thanhToan.MaDonHang = maDonHang;
                thanhToan.PhuongThucThanhToan = phuongThucThanhToan;
                thanhToan.SoTienThanhToan = soTienThanhToan;
                thanhToan.NgayThanhToan = ngayThanhToan;
                thanhToan.GhiChu = string.IsNullOrEmpty(ghiChu) ? null : ghiChu;
                thanhToan.TrangThai = radHoatDong.Checked;

                string result = _busThanhToan.UpdateThanhToan(thanhToan); 

    
                if (string.IsNullOrEmpty(result)) 
                {
                    MessageBox.Show("Cập nhật thông tin thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lỗi khi cập nhật thông tin thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
