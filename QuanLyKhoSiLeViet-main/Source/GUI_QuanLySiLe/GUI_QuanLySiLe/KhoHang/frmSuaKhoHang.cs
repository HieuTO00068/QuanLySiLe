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
    public partial class frmSuaKhoHang : Form
    {
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private KhoHang KhoHang;
        private BUSSanPham _busSanPham = new BUSSanPham();
        public frmSuaKhoHang(KhoHang kh)
        {
            InitializeComponent();
            this.KhoHang = kh ?? new KhoHang();
        }

        private void loadinfo()
        {
            try
            {
                txtMaKho.Text = KhoHang.MaKho;
                txtTenKho.Text = KhoHang.TenKho;
                txtDiaChi.Text = KhoHang.DiaChi;
                txtSoLuong.Text = KhoHang.SoLuong.ToString();
                cboMaSanPham.SelectedValue = KhoHang.MaSanPham;

                dtpNgayCapNhat.Value = KhoHang.NgayCapNhat;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin kho hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string tenKho = txtTenKho.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                string maSanPham = cboMaSanPham.SelectedValue?.ToString() ?? string.Empty;
                string soLuong = txtSoLuong.Text.Trim();
                DateTime ngayCapNhat = dtpNgayCapNhat.Value;
                bool trangThai = radHoatDong.Checked;
                if (string.IsNullOrEmpty(tenKho))
                {
                    MessageBox.Show("Vui lòng điền tên kho hàng!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenKho.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(diaChi))
                {
                    MessageBox.Show("Vui lòng điền địa chỉ kho hàng!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiaChi.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(soLuong))
                {
                    MessageBox.Show("Vui lòng điền số lượng tồn kho!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiaChi.Focus();
                    return;
                }

                KhoHang.TenKho = tenKho;
                KhoHang.DiaChi = diaChi;
                KhoHang.MaSanPham = maSanPham;
                KhoHang.SoLuong = int.Parse(soLuong);
                KhoHang.NgayCapNhat = ngayCapNhat;
                KhoHang.TrangThai = trangThai;

                string result = _busKhoHang.UpdateKhoHang(KhoHang);

                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Cập nhật kho hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lỗi khi cập nhật kho hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmSuaKhoHang_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDSSanPham();
                loadinfo();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin kho hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
