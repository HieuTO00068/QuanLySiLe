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
using BLL_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;

namespace GUI_QuanLySiLe
{
    public partial class frmLOGIN : Form
    {
        BUSNhanVien BUSNhanVien = new BUSNhanVien();
        private ScaleControls scaleControls = new ScaleControls();
        public frmLOGIN()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string username = txtLogin.Text.Trim();
            string password = txtPassWord.Text.Trim();
            NhanVien nv = BUSNhanVien.DangNhap(username, password);
            if (nv == null)
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (nv.TrangThai == false)
                {
                    MessageBox.Show("Tài khoản đã bị khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                AuthUtil.user = nv;
                if (nv.VaiTro)
                {
                    frmMain main = new frmMain();
                    main.SetNhanVienInfo(nv);
                    main.Show();
                }
                else
                {
                    frmMainNhanVien mainNhanVien = new frmMainNhanVien();
                    mainNhanVien.SetNhanVienInfo(nv);
                    mainNhanVien.Show();
                }
                this.Hide();
            }
        }

        private void txtPassWord_TextChanged(object sender, EventArgs e)
        {
            txtPassWord.PasswordChar = '*';
        }

        private void checkPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassWord.PasswordChar = checkPassword.Checked ? '\0' : '*';
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát!",
                "Xác Nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (DialogResult.Yes == result)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void linklblDoiMK_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmDoiMatKhau frmDoiMatKhau = new frmDoiMatKhau();
            frmDoiMatKhau.ShowDialog();
        }

        private void frmLOGIN_Load(object sender, EventArgs e)
        {
            txtLogin.Text = "cuongdqtb01697@gmail.com";
            txtPassWord.Text = "11";
            scaleControls.RegisterControls(this);
        }

        private void frmLOGIN_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }


    }
}
