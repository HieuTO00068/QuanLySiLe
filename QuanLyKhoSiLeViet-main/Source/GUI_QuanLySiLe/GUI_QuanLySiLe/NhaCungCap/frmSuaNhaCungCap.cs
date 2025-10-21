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
    public partial class frmSuaNhaCungCap : Form
    {
        private BUSNhaCungCap _busNhaCungCap = new BUSNhaCungCap();
        private NhaCungCap nhaCungCap;
        public frmSuaNhaCungCap(NhaCungCap ncc)
        {
            InitializeComponent();
            this.nhaCungCap = ncc ?? new NhaCungCap();
        }

        public void LoadInfo()
        {
            try
            {
                txtMaNhaCungCap.Text = nhaCungCap.MaNCC;
                txtMaNhaCungCap.Enabled = false;
                txtTenNhaCungCap.Text = nhaCungCap.TenNCC;
                txtSoDienThoai.Text = nhaCungCap.SoDienThoai;
                txtDiaChi.Text = nhaCungCap.DiaChi;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmSuaNhaCungCap_Load(object sender, EventArgs e)
        {
            try
            {
                LoadInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string tenNhaCungCap = txtTenNhaCungCap.Text.Trim();
                string soDienThoai = txtSoDienThoai.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                bool trangThai = radHoatDong.Checked;

                if (string.IsNullOrEmpty(tenNhaCungCap))
                {
                    MessageBox.Show("Vui lòng điền tên nhà cung cấp!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenNhaCungCap.Focus();
                    return;
                }


                if (string.IsNullOrEmpty(diaChi))
                {
                    MessageBox.Show("Vui lòng điền địa chỉ nhà cung cấp!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiaChi.Focus();
                    return;
                }
                nhaCungCap.TenNCC = tenNhaCungCap;
                nhaCungCap.SoDienThoai = soDienThoai;
                nhaCungCap.DiaChi = diaChi;
                nhaCungCap.TrangThai = trangThai; 

                string result = _busNhaCungCap.UpdateNCC(nhaCungCap);

                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lỗi khi cập nhật nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSoDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; 
            }
        }
    }
}
