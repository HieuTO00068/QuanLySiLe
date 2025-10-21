using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmMainNhanVien : Form
    {
        private bool isSubMenuVisible = false;
        private Size kichThuocBanDauHeThongSubMenu = new Size(323, 235);
        private Size kichThuocBanDauQuanLySubMenu = new Size(323, 233);
        private Size kichThuocBanDauHelpSubMenu = new Size(323, 155);
        public Form currentFromChill;
        public frmMainNhanVien()
        {
            InitializeComponent();
            InitializeMenuLogic();
        }

        private void openChildFrom(Form formChild)
        {
            if (currentFromChill != null)
            {
                currentFromChill.Close();
            }
            currentFromChill = formChild;
            formChild.TopLevel = false;
            formChild.FormBorderStyle = FormBorderStyle.None;
            formChild.Dock = DockStyle.Fill;
            panel_Main.Controls.Add(formChild);
            panel_Main.Tag = formChild;
            formChild.BringToFront();
            formChild.Show();
        }

        public void SetNhanVienInfo(NhanVien nv)
        {
            if (nv != null)
            {
                lbTenNhanVien.Text = nv.HoTen;
                lbVitriNhanVien.Text = nv.VaiTro ? "Quản lý" : "Nhân viên";
            }
        }

        private void InitializeMenuLogic()
        {
            foreach (Control control in pnlHeThongSubMenu.Controls)
            {
                if (control is Button button) // Kiểm tra nếu control là một Button
                {
                    button.Click += btnSubMenu_Click; // Gán cùng một phương thức xử lý Click
                }
            }
        }

        private void btnSubMenu_Click(object sender, EventArgs e)
        {
            Button clickedButton = (Button)sender;
            if (clickedButton.Name == "btnTrangChu")
            {
                MessageBox.Show("Clicked Trang Chủ");
                // Gọi phương thức hoặc hiển thị form Trang Chủ
            }
            else if (clickedButton.Name == "btnThongTinTaiKhoan")
            {
                MessageBox.Show("Clicked Thông Tin Tài Khoản");
                // Hiển thị form Thông Tin Tài Khoản
            }
            else if (clickedButton.Name == "btnThoat")
            {

            }
            else if (clickedButton.Name == "btnDangXuat")
            {

            }

            pnlHeThongSubMenu.Visible = false;
            pnlHelpSubMenu.Visible = false;
            pnlQuanLySubMenu.Visible = false;
        }

        private void btnHeThong_MouseEnter(object sender, EventArgs e)
        {
            HeThongSubTimer.Stop();
            pnlHeThongSubMenu.Visible = true;
            pnlHeThongSubMenu.Size = kichThuocBanDauHeThongSubMenu;
            pnlHeThongSubMenu.BringToFront();
        }

        private void btnHeThong_MouseLeave(object sender, EventArgs e)
        {
            HeThongSubTimer.Start();
            isSubMenuVisible = false;
        }

        private void HeThongSubTimer_Tick(object sender, EventArgs e)
        {
            HeThongSubTimer.Stop();
            bool isMouseOverBtnHeThong = btnHeThong.ClientRectangle.Contains(btnHeThong.PointToClient(Cursor.Position));
            bool isMouseOverSubMenuPanel = pnlHeThongSubMenu.ClientRectangle.Contains(pnlHeThongSubMenu.PointToClient(Cursor.Position));

            if (!isMouseOverBtnHeThong && !isMouseOverSubMenuPanel)
            {
                pnlHeThongSubMenu.Visible = false;
            }
        }

        private void btnQuanLy_MouseEnter(object sender, EventArgs e)
        {
            QuanLySubTimer.Stop();
            pnlQuanLySubMenu.Visible = true;
            pnlQuanLySubMenu.Size = kichThuocBanDauQuanLySubMenu;
            pnlQuanLySubMenu.BringToFront();
        }

        private void btnQuanLy_MouseLeave(object sender, EventArgs e)
        {
            QuanLySubTimer.Start();
            isSubMenuVisible = false;
        }

        private void QuanLySubTimer_Tick(object sender, EventArgs e)
        {
            QuanLySubTimer.Stop();
            bool isMouseOverBtnQuanLy = btnQuanLy.ClientRectangle.Contains(btnQuanLy.PointToClient(Cursor.Position));
            bool isMouseOverSubMenuPanel = pnlQuanLySubMenu.ClientRectangle.Contains(pnlQuanLySubMenu.PointToClient(Cursor.Position));

            if (!isMouseOverBtnQuanLy && !isMouseOverSubMenuPanel)
            {
                pnlQuanLySubMenu.Visible = false;
            }
        }

        private void btnHelp_MouseEnter(object sender, EventArgs e)
        {
            HelpSubTimer.Stop();
            pnlHelpSubMenu.Visible = true;
            pnlHelpSubMenu.Size = kichThuocBanDauHelpSubMenu;
            pnlHelpSubMenu.BringToFront();
        }

        private void btnHelp_MouseLeave(object sender, EventArgs e)
        {
            HelpSubTimer.Start();
            isSubMenuVisible = false;
        }

        private void HelpSubTimer_Tick(object sender, EventArgs e)
        {
            HelpSubTimer.Stop();
            bool isMouseOverBtnHelp = btnHelp.ClientRectangle.Contains(btnHelp.PointToClient(Cursor.Position));
            bool isMouseOverSubMenuPanel = pnlHelpSubMenu.ClientRectangle.Contains(pnlHelpSubMenu.PointToClient(Cursor.Position));

            if (!isMouseOverBtnHelp && !isMouseOverSubMenuPanel)
            {
                pnlHelpSubMenu.Visible = false;
            }
        }

        private void btnChuongTrinhKhuyenMai_Click(object sender, EventArgs e)
        {
            frmQLChuongTrinhKM frmChuongTrinhKM = new frmQLChuongTrinhKM();
            openChildFrom(frmChuongTrinhKM);
        }

        private void btnDonHang_Click(object sender, EventArgs e)
        {
            frmQLDonHang frmDonHang = new frmQLDonHang();
            openChildFrom(frmDonHang);
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            frmQLThanhToan frmThanhToan = new frmQLThanhToan();
            openChildFrom(frmThanhToan);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?",
                "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
                DialogResult.Yes ? DialogResult.OK : DialogResult.Cancel;
            if (DialogResult.OK == this.DialogResult)
            {
                Application.Exit();
            }
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            frmMainNhanVien frmTrangChu = new frmMainNhanVien();
            openChildFrom(frmTrangChu);
        }
    }
}
