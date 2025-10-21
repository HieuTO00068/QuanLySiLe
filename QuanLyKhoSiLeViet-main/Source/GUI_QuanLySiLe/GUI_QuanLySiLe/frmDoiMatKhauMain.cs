using BLL_QuanLySiLe;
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
    public partial class frmDoiMatKhauMain : Form
    {
        public frmDoiMatKhauMain()
        {
            InitializeComponent();
        }
        private BUSNhanVien busNhanVien = new BUSNhanVien();


        public string MaNhanVien
        {
            get { return txtMaNV.Text; }
            set { txtMaNV.Text = value; }
        }

        public string TenNhanVien
        {
            get { return txtTenNV.Text; }
            set { txtTenNV.Text = value; }
        }





        private void checkPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhauCu.UseSystemPasswordChar = !checkPassword.Checked; // Hiện/ẩn mật khẩu cũ
        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhauMoi.UseSystemPasswordChar = !checkMKMoi.Checked; // Hiện/ẩn mật khẩu mới
        }

        private void guna2ToggleSwitch2_CheckedChanged(object sender, EventArgs e)
        {
            txtXacNhanMatKhau.UseSystemPasswordChar = !checkXacNhanMK.Checked; // Hiện/ẩn xác nhận mật khẩu
        }

        private void txtMatKhauCu_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtMatKhauMoi_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtXacNhanMatKhau_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            

        }

        private void guna2GradientButton1_Click_1(object sender, EventArgs e)
        {
            this.Close(); // Đóng form khi nhấn nút (giả định là nút Cancel)

        }
        private void frmDoiMatKhauMain_Load(object sender, EventArgs e)
        {

        }

        private void txtMatKhauCu_TextChanged_1(object sender, EventArgs e)
        {
            txtMatKhauCu.PasswordChar = '*';
        }

        private void checkPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            txtMatKhauCu.PasswordChar = checkPassword.Checked ? '\0' : '*';
        }

        private void txtMatKhauMoi_TextChanged_1(object sender, EventArgs e)
        {
            txtMatKhauMoi.PasswordChar = '*';
        }

        private void checkMKMoi_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhauMoi.PasswordChar = checkMKMoi.Checked ? '\0' : '*';
        }

        private void txtXacNhanMatKhau_TextChanged_1(object sender, EventArgs e)
        {
            txtXacNhanMatKhau.PasswordChar = '*';
        }

        private void checkXacNhanMK_CheckedChanged(object sender, EventArgs e)
        {
            txtXacNhanMatKhau.PasswordChar = checkXacNhanMK.Checked ? '\0' : '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!AuthUtil.isLogin())
            {
                MessageBox.Show("Vui lòng đăng nhập trước khi đổi mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = txtMaNV.Text.Trim();
            string tenNV = txtTenNV.Text.Trim();
            string matKhauCu = txtMatKhauCu.Text.Trim();
            string matKhauMoi = txtMatKhauMoi.Text.Trim();
            string xacNhanMatKhau = txtXacNhanMatKhau.Text.Trim();

            // Kiểm tra thông tin người dùng
            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(tenNV))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã nhân viên và tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (AuthUtil.user.MaNhanVien != maNV || AuthUtil.user.HoTen != tenNV)
            {
                MessageBox.Show("Thông tin nhân viên không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra mật khẩu cũ
            if (AuthUtil.user.MatKhau != matKhauCu)
            {
                MessageBox.Show("Mật khẩu cũ không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra mật khẩu mới
            if (string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhanMatKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới và xác nhận mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (matKhauMoi == matKhauCu)
            {
                MessageBox.Show("Mật khẩu mới phải khác mật khẩu cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cập nhật mật khẩu vào cơ sở dữ liệu
            try
            {
                busNhanVien.UpdateMatKhau(AuthUtil.user.MaNhanVien, matKhauMoi); // Sử dụng MaNhanVien
                AuthUtil.user.MatKhau = matKhauMoi; // Cập nhật tạm thời trong AuthUtil.user
                AuthUtil.ReloadUser(AuthUtil.user.MaNhanVien); // Reload thông tin từ cơ sở dữ liệu
                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
