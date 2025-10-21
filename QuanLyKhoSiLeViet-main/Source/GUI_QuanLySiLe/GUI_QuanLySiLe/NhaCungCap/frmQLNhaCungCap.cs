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
    public partial class frmQLNhaCungCap : Form
    {
        private BUSNhaCungCap _busNhaCungCap = new BUSNhaCungCap();
        private ScaleControls scaleControls = new ScaleControls();
        public frmQLNhaCungCap()
        {
            InitializeComponent();
        }

        private void frmQLNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadDSNhaCungCap();
            scaleControls.RegisterControls(this);
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                NhaCungCap ncc = new NhaCungCap();
                using (frmThemNhaCungCap themNCC = new frmThemNhaCungCap(ncc))
                {
                    DialogResult result = themNCC.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSNhaCungCap();
                        MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy thêm nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form thêm nhà cung cấp " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvNhaCungCap.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một nhà cung cấp để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNCC = dgvNhaCungCap.CurrentRow.Cells["MaNCC"].Value?.ToString();
                if (string.IsNullOrEmpty(maNCC))
                {
                    MessageBox.Show("Mã nhà cung cấp không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhà cung cấp {maNCC}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = _busNhaCungCap.DeleteNCC(maNCC);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadDSNhaCungCap();
                        MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    List<NhaCungCap> ketQua = _busNhaCungCap.Search(keyword);
                    if (ketQua.Count > 0)
                    {
                        dgvNhaCungCap.DataSource = ketQua;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhà cung cấp nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDSNhaCungCap();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadDSNhaCungCap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadDSNhaCungCap();
            }
        }

        private void LoadDSNhaCungCap()
        {
            try
            {
                List<NhaCungCap> dsNCC = _busNhaCungCap.GetAllNhaCungCap();
                if (dsNCC != null && dsNCC.Count > 0)
                {
                    var dsNCCHienThi = dsNCC.Select(ncc => new
                    {
                        ncc.MaNCC,
                        ncc.TenNCC,
                        ncc.SoDienThoai,
                        ncc.DiaChi,
                        TrangThai = ncc.TrangThai ? "Đang Cung Cấp" : "Ngừng Cung Cấp"
                    }).ToList();
                    dgvNhaCungCap.DataSource = dsNCCHienThi;

                    dgvNhaCungCap.Columns["MaNCC"].HeaderText = "Mã Nhà Cung Cấp";
                    dgvNhaCungCap.Columns["TenNCC"].HeaderText = "Tên Nhà Cung Câp";
                    dgvNhaCungCap.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                    dgvNhaCungCap.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    dgvNhaCungCap.Columns["TrangThai"].HeaderText = "Trạng Thái";
                }
                else
                {
                    MessageBox.Show("Không có nhà cung cấp nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhaCungCap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvNhaCungCap.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một nhà cung cấp để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNCC = dgvNhaCungCap.CurrentRow.Cells["MaNCC"].Value?.ToString();
                if (string.IsNullOrEmpty(maNCC))
                {
                    MessageBox.Show("Mã nhà cung cấp không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                NhaCungCap ncc = _busNhaCungCap.GetById(maNCC);
                using (frmSuaNhaCungCap suaDonHang = new frmSuaNhaCungCap(ncc))
                {
                    DialogResult result = suaDonHang.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSNhaCungCap();
                        MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDSNhaCungCap();
        }

        private void frmQLNhaCungCap_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}
