using BLL_QuanLySiLe;
using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GUI_QuanLySiLe
{
    public partial class frmQLPhieuGiaoDichKho : Form
    {
        private BUSPhieuGiaoDichKho _busPhieuGiaoDichKho = new BUSPhieuGiaoDichKho();
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private BUSNhanVien _busNhanVien = new BUSNhanVien();
        private BUSNhaCungCap _busNhaCungCap = new BUSNhaCungCap();
        private ScaleControls scaleControls = new ScaleControls();

        public frmQLPhieuGiaoDichKho()
        {
            InitializeComponent();
        }

        private void frmQLPhieuGiaoDichKho_Load(object sender, EventArgs e)
        {
            LoadDSPhieuGiaoDichKho();
            scaleControls.RegisterControls(this);
        }

        private void LoadDSPhieuGiaoDichKho()
        {
            try
            {
                var ds = _busPhieuGiaoDichKho.GetAllPhieuGiaoDichKho();

                // Lấy tất cả dữ liệu từ các bảng liên quan
                var dsKho = _busKhoHang.GetAllKhoHang(); // Giả sử có hàm GetAllKho()
                var dsNhanVien = _busNhanVien.GetNhanVien(); // Giả sử có hàm GetNhanVien()
                var dsNhaCungCap = _busNhaCungCap.GetAllNhaCungCap(); // Giả sử có hàm GetAllNhaCungCap()

                var display = ds.Select(pg => new
                {
                    pg.MaPhieuGiaoDich,
                    // Thay MaKho bằng TenKho
                    TenKho = dsKho.FirstOrDefault(k => k.MaKho == pg.MaKho)?.TenKho ?? "Không tìm thấy",
                    // Thay MaNhanVien bằng HoTen
                    TenNhanVien = dsNhanVien.FirstOrDefault(nv => nv.MaNhanVien == pg.MaNhanVien)?.HoTen ?? "Không tìm thấy",
                    // Thay MaNCC bằng TenNCC
                    TenNCC = dsNhaCungCap.FirstOrDefault(ncc => ncc.MaNCC == pg.MaNCC)?.TenNCC ?? "Không có",
                    pg.LoaiGiaoDich,
                    Ngay = pg.NgayGiaoDich.ToString("dd/MM/yyyy"),
                    pg.GhiChu,
                    TrangThai = pg.TrangThai ? "Đã Thanh Toán" : "Chưa Thanh Toán"
                }).ToList();

                dgvPhieuGiaoDichKho.DataSource = display;

                // Cập nhật HeaderText cho các cột đã được đổi tên
                dgvPhieuGiaoDichKho.Columns["MaPhieuGiaoDich"].HeaderText = "Mã Phiếu";
                dgvPhieuGiaoDichKho.Columns["TenKho"].HeaderText = "Kho";
                dgvPhieuGiaoDichKho.Columns["TenNhanVien"].HeaderText = "Nhân Viên";
                dgvPhieuGiaoDichKho.Columns["TenNCC"].HeaderText = "Nhà Cung Cấp";
                dgvPhieuGiaoDichKho.Columns["LoaiGiaoDich"].HeaderText = "Loại";
                dgvPhieuGiaoDichKho.Columns["Ngay"].HeaderText = "Ngày";
                dgvPhieuGiaoDichKho.Columns["GhiChu"].HeaderText = "Ghi Chú";
                dgvPhieuGiaoDichKho.Columns["TrangThai"].HeaderText = "Trạng Thái";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải phiếu giao dịch kho: " + ex.Message);
            }
        }

        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có dòng nào được chọn trong DataGridView không
            if (dgvPhieuGiaoDichKho.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu giao dịch để xem chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Lấy mã phiếu giao dịch từ dòng được chọn
            string maPhieu = dgvPhieuGiaoDichKho.CurrentRow.Cells["MaPhieuGiaoDich"].Value?.ToString();
            if (string.IsNullOrEmpty(maPhieu))
            {
                MessageBox.Show("Không lấy được mã phiếu giao dịch từ dòng đã chọn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            PhieuGiaoDichKho phieu = _busPhieuGiaoDichKho.GetById(maPhieu);
            if (phieu == null)
            {
                MessageBox.Show("Phiếu giao dịch không tồn tại trong hệ thống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Xác định trạng thái chỉ đọc (readOnly) của form chi tiết
            bool isReadOnly = phieu.LoaiGiaoDich != "Nhập";

            // Mở form chi tiết tương ứng dựa vào LoaiGiaoDich
            Form detailForm = null;

            // Sửa lại logic ánh xạ form
            switch (phieu.LoaiGiaoDich)
            {
                case "Nhập":
                    detailForm = new frmChiTietPhieuXuatKho(maPhieu, !isReadOnly);
                    break;
                case "Điều chỉnh":
                case "Điều chuyển":
                case "Xuất":
                    // Mở form chi tiết phiếu XUẤT KHO
                    detailForm = new frmChiTietPhieuGiaoDichKho(maPhieu, !isReadOnly);
                    break;
                default:
                    MessageBox.Show($"Loại giao dịch '{phieu.LoaiGiaoDich}' không được hỗ trợ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            // 6. Hiển thị form chi tiết và xử lý kết quả
            if (detailForm != null)
            {
                using (detailForm) // Đảm bảo form được giải phóng tài nguyên khi đóng
                {
                    if (detailForm.ShowDialog() == DialogResult.OK)
                    {
                        MessageBox.Show("Cập nhật phiếu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDSPhieuGiaoDichKho(); // Tải lại danh sách phiếu sau khi cập nhật
                    }
                    else
                    {
                        // Người dùng đóng form mà không nhấn OK (ví dụ: nhấn Cancel hoặc nút X)
                        MessageBox.Show("Thao tác trên phiếu đã bị hủy hoặc không có thay đổi được lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string key = txtTimKiem.Text.Trim();
                if (string.IsNullOrEmpty(key))
                {
                    LoadDSPhieuGiaoDichKho();
                    return;
                }
                var result = _busPhieuGiaoDichKho.Search(key);
                if (result.Any()) dgvPhieuGiaoDichKho.DataSource = result;
                else MessageBox.Show("Không tìm thấy.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            using (var frm = new frmThemPhieuGiaoDichKho(new PhieuGiaoDichKho()))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadDSPhieuGiaoDichKho();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieuGiaoDichKho.CurrentRow == null) return;
            string ma = dgvPhieuGiaoDichKho.CurrentRow.Cells["MaPhieuGiaoDich"].Value?.ToString();
            if (string.IsNullOrEmpty(ma)) return;
            if (MessageBox.Show("Xóa phiếu?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var err = _busPhieuGiaoDichKho.DeletePhieuGiaoDichKho(ma);
                if (string.IsNullOrEmpty(err)) LoadDSPhieuGiaoDichKho();
                else MessageBox.Show(err);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => LoadDSPhieuGiaoDichKho();

        private void dgvPhieuGiaoDichKho_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvPhieuGiaoDichKho.CurrentRow == null) return;
            string ma = dgvPhieuGiaoDichKho.CurrentRow.Cells["MaPhieuGiaoDich"].Value?.ToString();
            if (string.IsNullOrEmpty(ma)) return;
            var pg = _busPhieuGiaoDichKho.GetById(ma);
            using (var frm = new frmSuaPhieuGiaoDichKho(pg))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadDSPhieuGiaoDichKho();
            }
        }

        private void frmQLPhieuGiaoDichKho_Resize(object sender, EventArgs e)
            => scaleControls.ScaleAllControls(this);
    }
}
