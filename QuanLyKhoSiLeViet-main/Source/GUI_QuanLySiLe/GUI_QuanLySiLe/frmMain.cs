using DTO_QuanLySiLe;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UTIL_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmMain : Form
    {
        private bool isSubMenuVisible = false;
        private Size kichThuocBanDauHeThongSubMenu = new Size(323, 226);
        private Size kichThuocBanDauQuanLySubMenu = new Size(323, 811);
        private Size kichThuocBanDauThongKeSubMenu = new Size(323, 227);
        private Size kichThuocBanDauHelpSubMenu = new Size(323, 156);
        private Image _selectedEmployeeImage = null;
        private Form currentFromChill;
        public frmMain()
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
            if (nv != null && !string.IsNullOrEmpty(nv.Email)) // Đảm bảo nv và email không rỗng
            {
                lbTenNhanVien.Text = nv.HoTen;
                lbVitriNhanVien.Text = nv.VaiTroText;
                LoadUserAvatar(nv.Email); // Gọi hàm tải ảnh với email từ DTO
            }
            else
            {
                // Xử lý trường hợp không có thông tin nhân viên
                lbTenNhanVien.Text = "Không xác định";
                lbVitriNhanVien.Text = "Không xác định";
                picMain.Image = Properties.Resources.default_image;
            }
        }

        private void InitializeMenuLogic()
        {
            foreach (Control control in pnlHeThongSubMenu.Controls)
            {
                if (control is Button button)
                {
                    button.Click += btnSubMenu_Click;
                }
            }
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
        }

        private void pnlHeThongSubMenu_MouseEnter(object sender, EventArgs e)
        {
            HeThongSubTimer.Stop();
            isSubMenuVisible = true;
        }


        private void btnQuanLy_MouseEnter(object sender, EventArgs e)
        {
            QuanLySubMenuTimer.Stop();
            pnlQuanLySubMenu.Visible = true;
            pnlQuanLySubMenu.Size = kichThuocBanDauQuanLySubMenu;
            pnlQuanLySubMenu.BringToFront();
        }

        private void btnQuanLy_MouseLeave(object sender, EventArgs e)
        {
            QuanLySubMenuTimer.Start();
            isSubMenuVisible = false;
        }

        private void pnlHeThongSubMenu_MouseLeave(object sender, EventArgs e)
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
            pnlThongKeSubMenu.Visible = false;
            pnlHelpSubMenu.Visible = false;
            pnlQuanLySubMenu.Visible = false;
        }

        private void btnThongKe_MouseEnter(object sender, EventArgs e)
        {
            ThongKeSubMenuTimer.Stop();
            pnlThongKeSubMenu.Visible = true;
            pnlThongKeSubMenu.Size = kichThuocBanDauThongKeSubMenu;
            pnlThongKeSubMenu.BringToFront();
        }

        private void btnThongKe_MouseLeave(object sender, EventArgs e)
        {
            ThongKeSubMenuTimer.Start();
            isSubMenuVisible = false;
        }

        private void btnHelp_MouseEnter(object sender, EventArgs e)
        {
            HelpSubMenuTimer.Stop();
            pnlHelpSubMenu.Visible = true;
            pnlHelpSubMenu.Size = kichThuocBanDauHelpSubMenu;
            pnlHelpSubMenu.BringToFront();
        }

        private void btnHelp_MouseLeave(object sender, EventArgs e)
        {
            HelpSubMenuTimer.Start();
            isSubMenuVisible = false;
        }

        private void pnlQuanLySubMenu_MouseEnter(object sender, EventArgs e)
        {
            QuanLySubMenuTimer.Stop();
        }

        private void pnlQuanLySubMenu_MouseLeave(object sender, EventArgs e)
        {
            QuanLySubMenuTimer.Start();
        }

        private void pnlThongKeSubMenu_MouseEnter(object sender, EventArgs e)
        {
            ThongKeSubMenuTimer.Stop();
        }

        private void pnlThongKeSubMenu_MouseLeave(object sender, EventArgs e)
        {
            ThongKeSubMenuTimer.Start();
        }

        private void pnlHelpSubMenu_MouseEnter(object sender, EventArgs e)
        {
            HelpSubMenuTimer.Stop();
        }

        private void pnlHelpSubMenu_MouseLeave(object sender, EventArgs e)
        {
            HelpSubMenuTimer.Start();
        }

        private void QuanLySubMenuTimer_Tick(object sender, EventArgs e)
        {
            QuanLySubMenuTimer.Stop();
            bool isMouseOverBtnQuanLy = btnQuanLy.ClientRectangle.Contains(btnQuanLy.PointToClient(Cursor.Position));
            bool isMouseOverSubMenuPanel = pnlQuanLySubMenu.ClientRectangle.Contains(pnlQuanLySubMenu.PointToClient(Cursor.Position));

            if (!isMouseOverBtnQuanLy && !isMouseOverSubMenuPanel)
            {
                pnlQuanLySubMenu.Visible = false;
            }
        }

        private void ThongKeSubMenuTimer_Tick(object sender, EventArgs e)
        {
            ThongKeSubMenuTimer.Stop();
            bool isMouseOverBtnThongKe = btnThongKe.ClientRectangle.Contains(btnThongKe.PointToClient(Cursor.Position));
            bool isMouseOverSubMenuPanel = pnlThongKeSubMenu.ClientRectangle.Contains(pnlThongKeSubMenu.PointToClient(Cursor.Position));

            if (!isMouseOverBtnThongKe && !isMouseOverSubMenuPanel)
            {
                pnlThongKeSubMenu.Visible = false;
            }
        }

        private void HelpSubMenuTimer_Tick(object sender, EventArgs e)
        {
            HelpSubMenuTimer.Stop();
            bool isMouseOverBtnHelp = btnHelp.ClientRectangle.Contains(btnHelp.PointToClient(Cursor.Position));
            bool isMouseOverSubMenuPanel = pnlHelpSubMenu.ClientRectangle.Contains(pnlHelpSubMenu.PointToClient(Cursor.Position));

            if (!isMouseOverBtnHelp && !isMouseOverSubMenuPanel)
            {
                pnlHelpSubMenu.Visible = false;
            }
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            frmQLNhanVien frmQLNhanVien = new frmQLNhanVien();
            openChildFrom(frmQLNhanVien);
        }

        private void btnKhoHang_Click(object sender, EventArgs e)
        {
            frmQLKhoHang frmQLKhoHang = new frmQLKhoHang();
            openChildFrom(frmQLKhoHang);
        }

        private void btnPhieuGiaoDichKho_Click(object sender, EventArgs e)
        {
            frmQLPhieuGiaoDichKho frmQLPhieuGiaoDichKho = new frmQLPhieuGiaoDichKho();
            openChildFrom(frmQLPhieuGiaoDichKho);
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            frmQLKhachHang frmQLKhachHang = new frmQLKhachHang();
            openChildFrom(frmQLKhachHang);
        }

        private void btnDonHang_Click(object sender, EventArgs e)
        {
            frmQLDonHang frmQLDonHang = new frmQLDonHang();
            openChildFrom(frmQLDonHang);
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            frmQLSanPham frmQLSanPham = new frmQLSanPham();
            openChildFrom(frmQLSanPham);
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            frmQLNhaCungCap frmQLNhaCungCap = new frmQLNhaCungCap();
            openChildFrom(frmQLNhaCungCap);
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            frmQLThanhToan frmQLThanhToan = new frmQLThanhToan();
            openChildFrom(frmQLThanhToan);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Bạn chắc chắn có muốn thoát không?",
    "Xác nhận thoát",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
    "Bạn chắc chắn có muốn đăng xuất không?",
    "Xác nhận đăng xuất",
    MessageBoxButtons.OK,
    MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                this.Hide();
                frmLOGIN loginForm = new frmLOGIN();
                loginForm.ShowDialog();
                this.Close();
            }
        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            frmQLLoaiSanPham frmQLLoaiSanPham = new frmQLLoaiSanPham();
            openChildFrom(frmQLLoaiSanPham);
        }

        private void picMain_Click(object sender, EventArgs e)
        {
            frmDoiMatKhauMain frmDoiMatKhauMain = new frmDoiMatKhauMain();
            frmDoiMatKhauMain.MaNhanVien = AuthUtil.user.MaNhanVien;
        }

        private void picMain_DoubleClick(object sender, EventArgs e)
        {
            if (AuthUtil.user == null || string.IsNullOrEmpty(AuthUtil.user.MaNhanVien))
            {
                MessageBox.Show("Vui lòng đăng nhập trước khi đổi mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                frmDoiMatKhauMain frmDoiMatKhau = new frmDoiMatKhauMain();
                frmDoiMatKhau.MaNhanVien = AuthUtil.user.MaNhanVien;
                frmDoiMatKhau.TenNhanVien = AuthUtil.user.HoTen;
                frmDoiMatKhau.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChuongTrinhKhuyenMai_Click(object sender, EventArgs e)
        {
            frmQLChuongTrinhKM frmQLChuongTrinhKM = new frmQLChuongTrinhKM();
            openChildFrom(frmQLChuongTrinhKM);
        }

        private void btnTKDoanhThuLSP_Click(object sender, EventArgs e)
        {
            frmThongKeTheoLoaiSP frmThongKeTheoLoaiSP = new frmThongKeTheoLoaiSP();
            openChildFrom(frmThongKeTheoLoaiSP);
        }

        private void btnTKDoanhThuNV_Click(object sender, EventArgs e)
        {
            frmThongKeTheoNhanVien frmThongKeTheoNhanVien = new frmThongKeTheoNhanVien();
            openChildFrom(frmThongKeTheoNhanVien);
        }

        private void btnThongKeChiNhanh_Click(object sender, EventArgs e)
        {
            frmThongKeChiNhanh frmThongKeChiNhanh = new frmThongKeChiNhanh();
            openChildFrom(frmThongKeChiNhanh);
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            if(currentFromChill != null)
            {
                currentFromChill.Close();
                currentFromChill = null;
            }
        }

        private void btnAnhNhanVien_Click(object sender, EventArgs e)
        {

            if (!AuthUtil.isLogin() || string.IsNullOrEmpty(AuthUtil.user.Email))
            {
                MessageBox.Show("Không thể thêm ảnh vì không xác định được Email của nhân viên đang đăng nhập. Vui lòng đăng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string userEmail = AuthUtil.user.Email; // Lấy email từ đối tượng user trong AuthUtil

            string selectedFilePath;
            if (imageUtil.SelectImageForPictureBox(picMain, out selectedFilePath))
            {
                try
                {
                    // Lấy ảnh từ PictureBox sau khi SelectImageForPictureBox đã cập nhật nó
                    Image imageToSave = picMain.Image;

                    // Lưu ảnh ngay lập tức với tên file dựa trên Gmail của người dùng đang đăng nhập
                    string savedPath = imageUtil.SaveEmployeeAvatar(imageToSave, userEmail);

                    MessageBox.Show($"Ảnh đại diện cho '{AuthUtil.user.HoTen}' đã được lưu thành công tại: {savedPath}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // Hiển thị lại ảnh cũ hoặc ảnh mặc định nếu có lỗi
                    LoadUserAvatar(userEmail); // Tải lại ảnh cũ (nếu có)
                }
            }
            else
            {
                MessageBox.Show("Bạn chưa chọn ảnh hoặc có lỗi xảy ra.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            guna2ShadowForm1.SetShadowForm(this);
        }

        private void LoadUserAvatar(string userEmail)
        {
            if (string.IsNullOrEmpty(userEmail))
            {
                picMain.Image = Properties.Resources.default_image;
                picMain.SizeMode = PictureBoxSizeMode.Zoom;
                return;
            }

            string avatarFolder = Path.Combine(Application.StartupPath, "EmployeeAvatars");
            string fileName = imageUtil.SanitizeFileName(userEmail) + ".jpg"; // Sử dụng imageUtil của bạn
            string expectedImagePath = Path.Combine(avatarFolder, fileName);

            picMain.Image = imageUtil.LoadImage(expectedImagePath); // Sử dụng imageUtil của bạn
            picMain.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            frmBanHang frmBanHang = new frmBanHang();
            openChildFrom(frmBanHang);
        }
    }
}
