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

namespace GUI_QuanLySiLe
{
    public partial class frmQLKhachHang : Form
    {
        private BUSKhachHang busKhachHang = new BUSKhachHang();
        private ScaleControls scaleControl = new ScaleControls();
        private List<KhachHang> lstKhachHang = new List<KhachHang>();

        public frmQLKhachHang()
        {
            InitializeComponent();
        }

        private void frmQLKhachHang_Load(object sender, EventArgs e)
        {
            LoadKhachHang(); // Gọi hàm LoadKhachHang khi form được tải
        }

        private void LoadKhachHang()
        {
            try
            {
                dgvKhachHang.DataSource = null; // Xóa dữ liệu cũ
                List<KhachHang> lstKhachHang = busKhachHang.GetKhachHang(); // Lấy danh sách khách hàng từ BLL

                if (lstKhachHang != null && lstKhachHang.Count > 0)
                {
                    // Sửa đoạn code này để chuyển đổi TrangThai từ bool sang string
                    var lstKhachHangHienThi = lstKhachHang.Select(kh => new
                    {
                        kh.MaKhachHang,
                        kh.TenKhachHang,
                        kh.LoaiKhachHang,
                        kh.SoDienThoai,
                        kh.Email,
                        kh.DiaChi,
                        // Chuyển đổi giá trị boolean thành chuỗi "Hoạt động" hoặc "Không hoạt động"
                        TrangThai = kh.TrangThai ? "Hoạt động" : "Không hoạt động"
                    }).ToList();

                    dgvKhachHang.DataSource = lstKhachHangHienThi; // Gán danh sách khách hàng đã được chuyển đổi vào DataGridView

                    // Định dạng tiêu đề cột
                    dgvKhachHang.Columns["MaKhachHang"].HeaderText = "Mã Khách Hàng";
                    dgvKhachHang.Columns["TenKhachHang"].HeaderText = "Tên Khách Hàng";
                    dgvKhachHang.Columns["LoaiKhachHang"].HeaderText = "Loại Khách Hàng";
                    dgvKhachHang.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                    dgvKhachHang.Columns["Email"].HeaderText = "Email";
                    dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    dgvKhachHang.Columns["TrangThai"].HeaderText = "Trạng Thái";

                    // Đặt thứ tự hiển thị cột
                    dgvKhachHang.Columns["MaKhachHang"].DisplayIndex = 0;
                    dgvKhachHang.Columns["TenKhachHang"].DisplayIndex = 1;
                    dgvKhachHang.Columns["LoaiKhachHang"].DisplayIndex = 2;
                    dgvKhachHang.Columns["SoDienThoai"].DisplayIndex = 3;
                    dgvKhachHang.Columns["Email"].DisplayIndex = 4;
                    dgvKhachHang.Columns["DiaChi"].DisplayIndex = 5;
                    dgvKhachHang.Columns["TrangThai"].DisplayIndex = 6;
                }
                else
                {
                    MessageBox.Show("Không có khách hàng nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            KhachHang kh = new KhachHang();
            using (frmThemKhachHang themKH = new frmThemKhachHang(kh))
            {
                DialogResult result = themKH.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadKhachHang(); // Tải lại danh sách khách hàng nếu thêm thành công
                }
                else if (result == DialogResult.Cancel)
                {
                    MessageBox.Show("Người dùng nhấn Cancel!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dgvKhachHang_DoubleClick(object sender, EventArgs e)
        {
            if (dgvKhachHang.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvKhachHang.SelectedRows[0]; // Lấy dòng được chọn
                string maKhachHang = selectedRow.Cells["MaKhachHang"].Value.ToString(); // Lấy mã khách hàng
                KhachHang kh = busKhachHang.GetKhachHangById(maKhachHang); // Tìm khách hàng theo mã
                if (kh != null)
                {
                    using (frmSuaKhachHang suaKH = new frmSuaKhachHang(kh)) // Mở form sửa khách hàng
                    {
                        DialogResult result = suaKH.ShowDialog();
                        if (result == DialogResult.OK)
                        {
                            LoadKhachHang(); // Tải lại danh sách khách hàng nếu sửa thành công
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Khách hàng không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khách hàng để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvKhachHang.SelectedRows[0]; // Lấy dòng được chọn
                string maKhachHang = selectedRow.Cells["MaKhachHang"].Value.ToString(); // Lấy mã khách hàng
                KhachHang kh = busKhachHang.GetKhachHangById(maKhachHang);
                if (kh != null)
                {
                    DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa khách hàng {kh.TenKhachHang}?",
                                                         "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        string deleteResult = busKhachHang.DeleteKhachHang(maKhachHang);
                        MessageBox.Show(deleteResult, "Thông báo", MessageBoxButtons.OK,
                                        deleteResult.Contains("thành công") ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                        LoadKhachHang(); // Tải lại danh sách khách hàng
                    }
                }
                else
                {
                    MessageBox.Show("Khách hàng không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khách hàng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void timkiem()
        {
            string keyword = txtTimKiem.Text.Trim(); // Lấy từ khóa từ TextBox
            if (!string.IsNullOrEmpty(keyword))
            {
                List<KhachHang> ketQua = busKhachHang.SearchByCriteria(keyword); // Gọi hàm tìm kiếm từ BLL
                if (ketQua.Count > 0)
                {
                    dgvKhachHang.DataSource = ketQua; // Cập nhật DataGridView với kết quả tìm kiếm
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadKhachHang(); // Tải lại danh sách khách hàng nếu không tìm thấy
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadKhachHang(); // Tải lại danh sách khách hàng
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            timkiem(); // Gọi hàm tìm kiếm khách hàng
        }

        private void clearForm()
        {
            dgvKhachHang.DataSource = null; // Làm mới DataGridView
            txtTimKiem.Text = string.Empty; // Xóa từ khóa tìm kiếm
        }



        private void frmQLKhachHang_Load_1(object sender, EventArgs e)
        {
            LoadKhachHang(); // Gọi hàm LoadKhachHang khi form được tải
            scaleControl.RegisterControls(this); 
        }

        private void btnXoa_Click_2(object sender, EventArgs e)
        {
            if (dgvKhachHang.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvKhachHang.SelectedRows[0]; // Lấy dòng được chọn
                string maKhachHang = selectedRow.Cells["MaKhachHang"].Value.ToString(); // Lấy mã khách hàng
                KhachHang kh = busKhachHang.GetKhachHangById(maKhachHang);
                if (kh != null)
                {
                    DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa khách hàng {kh.TenKhachHang}?",
                                                         "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        string deleteResult = busKhachHang.DeleteKhachHang(maKhachHang);
                        MessageBox.Show(deleteResult, "Thông báo", MessageBoxButtons.OK,
                                        deleteResult.Contains("thành công") ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                        LoadKhachHang(); // Tải lại danh sách khách hàng
                    }
                }
                else
                {
                    MessageBox.Show("Khách hàng không tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một khách hàng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            timkiem();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadKhachHang();
        }

        private void frmQLKhachHang_Resize(object sender, EventArgs e)
        {
            scaleControl.ScaleAllControls(this);
        }
    }
}