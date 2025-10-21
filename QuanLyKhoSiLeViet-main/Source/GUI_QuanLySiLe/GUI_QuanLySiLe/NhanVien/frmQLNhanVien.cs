using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;
using Microsoft.Data.SqlClient; // Ensure you have the Microsoft.Data.SqlClient package installed

namespace GUI_QuanLySiLe
{
    public partial class frmQLNhanVien : Form
    {
        public delegate void NhanVienAddedHandler(NhanVien nhanVien);
        public event NhanVienAddedHandler NhanVienAdded;
        private ScaleControls scaleControls = new ScaleControls();
        private BUSNhanVien busNhanVien = new BUSNhanVien();
        private List<NhanVien> lstNhanVien = new List<NhanVien>();

        public frmQLNhanVien()
        {
            InitializeComponent();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien();
            using (frmThemNhanVien themNV = new frmThemNhanVien(nv))
            {
                themNV.NhanVienAdded += ThemNV_NhanVienAdded; // Đăng ký event
                DialogResult result = themNV.ShowDialog();

                if (result == DialogResult.OK)
                {
                    // Không cần gọi LoadNhanVien nữa, vì đã xử lý trong event
                }
                else if (result == DialogResult.Cancel)
                {
                    MessageBox.Show("Người dùng nhấn Cancel!");
                }
            }
        }

        private void dgvNhanVien_DoubleClick(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvNhanVien.SelectedRows[0]; // Lấy dòng được chọn
                string maNhanVien = selectedRow.Cells["MaNhanVien"].Value.ToString(); // Lấy mã nhân viên từ dòng được chọn
                NhanVien nv = busNhanVien.GetNhanVien().FirstOrDefault(n => n.MaNhanVien == maNhanVien); // Tìm nhân viên theo mã
                if (nv != null)
                {
                    using (frmSuaNhanVien suaNV = new frmSuaNhanVien(nv)) // Mở form sửa nhân viên
                    {
                        DialogResult result = suaNV.ShowDialog(); // Hiển thị form sửa nhân viên
                        if (result == DialogResult.OK)
                        {
                            LoadNhanVien(); // Tải lại danh sách nhân viên nếu sửa thành công
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Nhân viên không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadNhanVien()
        {
            dgvNhanVien.DataSource = null; // Xóa dữ liệu cũ
            lstNhanVien = busNhanVien.GetNhanVien(); // Lấy danh sách nhân viên từ BLL

            if (lstNhanVien != null && lstNhanVien.Count > 0)
            {
                // Chuyển đổi dữ liệu sang đối tượng ẩn danh để hiển thị text thay vì bool/int
                var lstNhanVienHienThi = lstNhanVien.Select(nv => new
                {
                    nv.MaNhanVien,
                    nv.HoTen,
                    nv.SoDienThoai,
                    nv.MatKhau,
                    nv.Email,
                    // Chuyển đổi giá trị int của VaiTro thành chuỗi
                    VaiTroText = nv.VaiTro ? "Quản lý" : "Nhân viên",
                    // Chuyển đổi giá trị bool của TrangThai thành chuỗi
                    TrangThaiText = nv.TrangThai ? "Hoạt động" : "Không hoạt động",
                    // Chuyển đổi giá trị bool của GioiTinh thành chuỗi
                    GioiTinhText = nv.GioiTinh ? "Nam" : "Nữ"
                }).ToList();

                dgvNhanVien.DataSource = lstNhanVienHienThi; // Gán danh sách mới vào DataGridView

                // Hiển thị tên cột đầy đủ
                dgvNhanVien.Columns["MaNhanVien"].HeaderText = "Mã Nhân Viên";
                dgvNhanVien.Columns["HoTen"].HeaderText = "Họ Tên";
                dgvNhanVien.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                dgvNhanVien.Columns["MatKhau"].HeaderText = "Mật Khẩu";
                dgvNhanVien.Columns["Email"].HeaderText = "Email";
                dgvNhanVien.Columns["VaiTroText"].HeaderText = "Vai Trò";
                dgvNhanVien.Columns["TrangThaiText"].HeaderText = "Trạng Thái";
                dgvNhanVien.Columns["GioiTinhText"].HeaderText = "Giới Tính";

                // Ẩn cột mật khẩu (vì không nên hiển thị)
                dgvNhanVien.Columns["MatKhau"].Visible = false;

                // Đặt vị trí cột
                dgvNhanVien.Columns["MaNhanVien"].DisplayIndex = 0;
                dgvNhanVien.Columns["HoTen"].DisplayIndex = 1;
                dgvNhanVien.Columns["SoDienThoai"].DisplayIndex = 2;
                dgvNhanVien.Columns["GioiTinhText"].DisplayIndex = 3;
                dgvNhanVien.Columns["VaiTroText"].DisplayIndex = 4;
                dgvNhanVien.Columns["TrangThaiText"].DisplayIndex = 5;
                dgvNhanVien.Columns["Email"].DisplayIndex = 6;
            }
            else
            {
                MessageBox.Show("Không có nhân viên nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void clearForm()
        {
            dgvNhanVien.DataSource = null;
        }

        private void timkiemNhanVien()
        {
            string keyword = txtTimKiem.Text.Trim(); // Lấy từ khóa từ TextBox
            if (!string.IsNullOrEmpty(keyword))
            {
                List<NhanVien> ketQua = busNhanVien.SearchByCriteria(keyword); // Gọi hàm tìm kiếm từ BLL
                if (ketQua.Count > 0)
                {
                    dgvNhanVien.DataSource = ketQua; // Cập nhật DataGridView với kết quả tìm kiếm
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadNhanVien(); // Tải lại danh sách nhân viên nếu không tìm thấy
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void frmQLNhanVien_Load(object sender, EventArgs e)
        {
            LoadNhanVien(); // Gọi hàm LoadNhanVien khi form được tải
            scaleControls.RegisterControls(this);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvNhanVien.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = dgvNhanVien.SelectedRows[0];
                    string maNhanVien = selectedRow.Cells["MaNhanVien"].Value.ToString();
                    NhanVien nv = busNhanVien.GetNhanVien().FirstOrDefault(n => n.MaNhanVien == maNhanVien);
                    if (nv != null)
                    {
                        DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân viên {nv.HoTen}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (result == DialogResult.Yes)
                        {
                            busNhanVien.DeleteNhanVien(maNhanVien); // Gọi hàm xóa nhân viên từ BLL
                            LoadNhanVien(); // Tải lại danh sách nhân viên
                            MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Nhân viên không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhân viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
         }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            timkiemNhanVien(); // Gọi hàm tìm kiếm nhân viên
        }

        // Xử lý event khi nhân viên mới được thêm
        private void ThemNV_NhanVienAdded(NhanVien nhanVien)
        {
            // Load lại danh sách từ cơ sở dữ liệu để đảm bảo đồng bộ
            LoadNhanVien();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadNhanVien();
        }

        private void frmQLNhanVien_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}