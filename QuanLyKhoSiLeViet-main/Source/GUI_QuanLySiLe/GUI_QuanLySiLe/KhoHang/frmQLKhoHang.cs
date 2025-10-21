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
    public partial class frmQLKhoHang : Form
    {
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private ScaleControls scaleControls = new ScaleControls();
        public frmQLKhoHang()
        {
            InitializeComponent();
        }

        private void LoadDSKhoHang()
        {
            try
            {
                List<KhoHang> dsKH = _busKhoHang.GetAllKhoHang();
                if (dsKH != null && dsKH.Count > 0)
                {
                    var dsKHHienThi = dsKH.Select(kh => new
                    {
                        kh.MaKho,
                        kh.TenKho,
                        kh.DiaChi,
                        kh.MaSanPham,
                        SoLuong = kh.SoLuong.ToString(),
                        NgayCapNhat = kh.NgayCapNhat.ToString("dd/MM/yyyy"),
                        TrangThai = kh.TrangThai ? "Hoạt động" : "Không hoạt động"
                    }).ToList();
                    dgvKhoHang.DataSource = dsKHHienThi;

                    dgvKhoHang.Columns["MaKho"].HeaderText = "Mã Kho";
                    dgvKhoHang.Columns["TenKho"].HeaderText = "Tên Kho";
                    dgvKhoHang.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    dgvKhoHang.Columns["MaSanPham"].HeaderText = "Mã Sản Phẩm";
                    dgvKhoHang.Columns["SoLuong"].HeaderText = "Số Lượng Tồn Kho";
                    dgvKhoHang.Columns["NgayCapNhat"].HeaderText = "Ngày Cập Nhật";
                    dgvKhoHang.Columns["TrangThai"].HeaderText = "Trạng Thái";
                }
                else
                {
                    MessageBox.Show("Không có kho hàng nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách kho hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    List<KhoHang> ketQua = _busKhoHang.Search(keyword);
                    if (ketQua.Count > 0)
                    {
                        dgvKhoHang.DataSource = ketQua;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy kho hàng nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDSKhoHang();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadDSKhoHang();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadDSKhoHang();
            }
        }



        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                KhoHang kh = new KhoHang();
                using (frmThemKhoHang themKH = new frmThemKhoHang(kh))
                {
                    DialogResult result = themKH.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSKhoHang();
                        MessageBox.Show("Thêm kho hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy thêm kho hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form thêm kho hàng " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvKhoHang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một kho hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maKH = dgvKhoHang.CurrentRow.Cells["MaKho"].Value?.ToString();
                if (string.IsNullOrEmpty(maKH))
                {
                    MessageBox.Show("Mã kho hàng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa kho hàng {maKH}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = _busKhoHang.DeleteKhoHang(maKH);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadDSKhoHang();
                        MessageBox.Show("Xóa kho hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa kho hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmQLKhoHang_Load(object sender, EventArgs e)
        {
            LoadDSKhoHang();
            scaleControls.RegisterControls(this);
        }

        private void dgvKhoHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvKhoHang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một kho hàng để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maKH = dgvKhoHang.CurrentRow.Cells["MaKho"].Value?.ToString();
                if (string.IsNullOrEmpty(maKH))
                {
                    MessageBox.Show("Mã kho hàng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                KhoHang kh = _busKhoHang.GetById(maKH);
                using (frmSuaKhoHang suaKhoHang = new frmSuaKhoHang(kh))
                {
                    DialogResult result = suaKhoHang.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSKhoHang();
                        MessageBox.Show("Cập nhật kho hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa kho hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa kho hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDSKhoHang();
        }

        private void frmQLKhoHang_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}
