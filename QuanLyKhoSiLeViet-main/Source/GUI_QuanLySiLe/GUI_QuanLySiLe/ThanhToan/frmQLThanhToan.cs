using BLL_QuanLySiLe;
using DAL_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;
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
    public partial class frmQLThanhToan : Form
    {
        private BUSThanhToan _busThanhToan = new BUSThanhToan();
        private ScaleControls scaleControls = new ScaleControls();
        public frmQLThanhToan()
        {
            InitializeComponent();
        }

        private void LoadDSThanhToan()
        {
            try
            {
                List<ThanhToan> dsTT = _busThanhToan.GetAllThanhToan();
                if (dsTT != null && dsTT.Count > 0)
                {
                    var dsTTHienThi = dsTT.Select(tt => new
                    {
                        tt.MaThanhToan,
                        tt.MaDonHang,
                        tt.PhuongThucThanhToan,
                        tt.SoTienThanhToan,
                        tt.NgayThanhToan,
                        tt.GhiChu,
                        tt.TrangThai
                    }).ToList();
                    dgvThanhToan.DataSource = dsTTHienThi;

                    dgvThanhToan.Columns["MaThanhToan"].HeaderText = "Mã Thanh Toán";
                    dgvThanhToan.Columns["MaDonHang"].HeaderText = "Mã Đơn Hàng";
                    dgvThanhToan.Columns["PhuongThucThanhToan"].HeaderText = "Phương Thức Thanh Toán";
                    dgvThanhToan.Columns["SoTienThanhToan"].HeaderText = "Số Tiền Thanh Toán";
                    dgvThanhToan.Columns["NgayThanhToan"].HeaderText = "Ngày Tạo";
                    dgvThanhToan.Columns["GhiChu"].HeaderText = "Ghi Chú";
                    dgvThanhToan.Columns["TrangThai"].HeaderText = "Trạng Thái";
                }
                else
                {
                    MessageBox.Show("Không có thanh toán nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    List<ThanhToan> ketQua = _busThanhToan.Search(keyword);
                    if (ketQua.Count > 0)
                    {
                        var dsTTHienThi = ketQua.Select(tt => new
                        {
                            tt.MaThanhToan,
                            tt.MaDonHang,
                            tt.PhuongThucThanhToan,
                            tt.SoTienThanhToan,
                            tt.NgayThanhToan,
                            tt.GhiChu,
                            TrangThai = tt.TrangThai ? "Hoạt động" : "Không hoạt động"
                        }).ToList();
                        dgvThanhToan.DataSource = dsTTHienThi;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy thanh toán nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDSThanhToan();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadDSThanhToan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadDSThanhToan();
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                using (frmThemThanhToan themTT = new frmThemThanhToan())
                {
                    DialogResult result = themTT.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSThanhToan();
                        MessageBox.Show("Thêm thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy thêm thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form thêm thanh toán " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvThanhToan.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một thanh toán để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maTT = dgvThanhToan.CurrentRow.Cells["MaThanhToan"].Value?.ToString();
                if (string.IsNullOrEmpty(maTT))
                {
                    MessageBox.Show("Mã thanh toán không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa thanh toán{maTT}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = _busThanhToan.DeleteThanhToan(maTT);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadDSThanhToan();
                        MessageBox.Show("Xóa thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tồn kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void dgvThanhToan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvThanhToan.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một thanh toán để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maTT = dgvThanhToan.CurrentRow.Cells["MaThanhToan"].Value?.ToString();
                if (string.IsNullOrEmpty(maTT))
                {
                    MessageBox.Show("Mã thanh toán không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ThanhToan tt = _busThanhToan.GetById(maTT);
                using (frmSuaThanhToan suaTT = new frmSuaThanhToan(tt))
                {
                    DialogResult result = suaTT.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSThanhToan();
                        MessageBox.Show("Cập nhật thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmQLThanhToan_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDSThanhToan();
                scaleControls.RegisterControls(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form quản lý thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDSThanhToan();
        }

        private void frmQLThanhToan_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}
