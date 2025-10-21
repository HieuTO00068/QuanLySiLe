using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BUS_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;

namespace GUI_QuanLySiLe
{
    public partial class frmQLLoaiSanPham : Form
    {
        private BUSLoaiSanPham busLoaiSP = new BUSLoaiSanPham();
        private ScaleControls scaleControls = new ScaleControls();

        public frmQLLoaiSanPham()
        {
            InitializeComponent();
        }

        private void LoadLoaiSanPham()
        {
            try
            {
                var loaiSanPhams = busLoaiSP.GetAllLoaiSanPham();
                if (loaiSanPhams != null && loaiSanPhams.Count > 0)
                {
                    // Sửa đổi để chuyển đổi thuộc tính TrangThai thành string
                    var loaiSPHienThi = loaiSanPhams.Select(lsp => new
                    {
                        lsp.MaLoaiSP,
                        lsp.TenLoai,
                        lsp.GhiChu,
                        // Chuyển đổi giá trị boolean thành chuỗi "Hoạt động" hoặc "Không hoạt động"
                        TrangThai = lsp.TrangThai ? "Đang Kinh Doanh" : "Ngừng Kinh Doanh"
                    }).ToList();

                    dgvLoaiSP.DataSource = loaiSPHienThi;
                }
                else
                {
                    dgvLoaiSP.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm ConfigureDataGridView không cần thay đổi
        // vì tên cột "TrangThai" vẫn được giữ nguyên
        private void ConfigureDataGridView()
        {
            try
            {
                // Đặt tên cột và tiêu đề hiển thị
                dgvLoaiSP.Columns["MaLoaiSP"].HeaderText = "Mã Loại SP";
                dgvLoaiSP.Columns["TenLoai"].HeaderText = "Tên Loại";
                dgvLoaiSP.Columns["GhiChu"].HeaderText = "Ghi Chú";
                dgvLoaiSP.Columns["TrangThai"].HeaderText = "Trạng Thái";

                // Tùy chỉnh kích thước cột
                dgvLoaiSP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cấu hình DataGridView: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                LoaiSanPham lsp = new LoaiSanPham();
                using (frmThemLoaiSanPham themLoaiSanPham = new frmThemLoaiSanPham(lsp))
                {
                    DialogResult result = themLoaiSanPham.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadLoaiSanPham();
                        MessageBox.Show("Thêm loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy thêm loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form thêm loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLoaiSP.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một loại sản phẩm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maLoaiSP = dgvLoaiSP.CurrentRow.Cells["MaLoaiSP"].Value?.ToString();
                if (string.IsNullOrEmpty(maLoaiSP))
                {
                    MessageBox.Show("Mã loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa loại sản phẩm {maLoaiSP}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = busLoaiSP.DeleteLoaiSanPham(maLoaiSP);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadLoaiSanPham();
                        MessageBox.Show("Xóa loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    List<LoaiSanPham> ketQua = busLoaiSP.Search(keyword); // Giả định BUSLoaiSanPham có phương thức Search
                    if (ketQua.Count > 0)
                    {
                        dgvLoaiSP.DataSource = ketQua;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy loại sản phẩm nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadLoaiSanPham();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadLoaiSanPham();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadLoaiSanPham();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void frmQLLoaiSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                LoadLoaiSanPham();
                ConfigureDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLoaiSP_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvLoaiSP.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một loại sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maLoaiSP = dgvLoaiSP.CurrentRow.Cells["MaLoaiSP"].Value?.ToString();
                if (string.IsNullOrEmpty(maLoaiSP))
                {
                    MessageBox.Show("Mã loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LoaiSanPham lsp = busLoaiSP.GetById(maLoaiSP); // Giả định BUSLoaiSanPham có phương thức GetById
                using (frmSuaLoaiSanPham suaLoaiSanPham = new frmSuaLoaiSanPham(lsp))
                {
                    DialogResult result = suaLoaiSanPham.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadLoaiSanPham();
                        MessageBox.Show("Cập nhật loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLoaiSP_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvLoaiSP.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một loại sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maLoaiSP = dgvLoaiSP.CurrentRow.Cells["MaLoaiSP"].Value?.ToString();
                if (string.IsNullOrEmpty(maLoaiSP))
                {
                    MessageBox.Show("Mã loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LoaiSanPham lsp = busLoaiSP.GetById(maLoaiSP); // Giả định BUSLoaiSanPham có phương thức GetById
                using (frmSuaLoaiSanPham suaLoaiSanPham = new frmSuaLoaiSanPham(lsp))
                {
                    DialogResult result = suaLoaiSanPham.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadLoaiSanPham();
                        MessageBox.Show("Cập nhật loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLoaiSP_CellDoubleClick_2(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvLoaiSP.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một loại sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maLoaiSP = dgvLoaiSP.CurrentRow.Cells["MaLoaiSP"].Value?.ToString();
                if (string.IsNullOrEmpty(maLoaiSP))
                {
                    MessageBox.Show("Mã loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LoaiSanPham lsp = busLoaiSP.GetById(maLoaiSP); // Giả định BUSLoaiSanPham có phương thức GetById
                using (frmSuaLoaiSanPham suaLoaiSanPham = new frmSuaLoaiSanPham(lsp))
                {
                    DialogResult result = suaLoaiSanPham.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadLoaiSanPham();
                        MessageBox.Show("Cập nhật loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void frmQLLoaiSanPham_Load_1(object sender, EventArgs e)
        {
            try
            {
                LoadLoaiSanPham();
                ConfigureDataGridView();
                scaleControls.RegisterControls(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvLoaiSP.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một loại sản phẩm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maLoaiSP = dgvLoaiSP.CurrentRow.Cells["MaLoaiSP"].Value?.ToString();
                if (string.IsNullOrEmpty(maLoaiSP))
                {
                    MessageBox.Show("Mã loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa loại sản phẩm {maLoaiSP}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = busLoaiSP.DeleteLoaiSanPham(maLoaiSP);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadLoaiSanPham();
                        MessageBox.Show("Xóa loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void dgvLoaiSP_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvLoaiSP.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một loại sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maLoaiSP = dgvLoaiSP.CurrentRow.Cells["MaLoaiSP"].Value?.ToString();
                if (string.IsNullOrEmpty(maLoaiSP))
                {
                    MessageBox.Show("Mã loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LoaiSanPham lsp = busLoaiSP.GetById(maLoaiSP); // Giả định BUSLoaiSanPham có phương thức GetById
                using (frmSuaLoaiSanPham suaLoaiSanPham = new frmSuaLoaiSanPham(lsp))
                {
                    DialogResult result = suaLoaiSanPham.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadLoaiSanPham();
                        MessageBox.Show("Cập nhật loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLoaiSP_CellDoubleClick_3(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvLoaiSP.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một loại sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maLoaiSP = dgvLoaiSP.CurrentRow.Cells["MaLoaiSP"].Value?.ToString();
                if (string.IsNullOrEmpty(maLoaiSP))
                {
                    MessageBox.Show("Mã loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LoaiSanPham lsp = busLoaiSP.GetById(maLoaiSP); // Giả định BUSLoaiSanPham có phương thức GetById
                using (frmSuaLoaiSanPham suaLoaiSanPham = new frmSuaLoaiSanPham(lsp))
                {
                    DialogResult result = suaLoaiSanPham.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadLoaiSanPham();
                        MessageBox.Show("Cập nhật loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadLoaiSanPham();
        }

        private void frmQLLoaiSanPham_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}