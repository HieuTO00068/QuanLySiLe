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
    public partial class frmQLChuongTrinhKM : Form
    {
        private BUSChuongTrinhKhuyenMai _busChuongTrinhKhuyenMai = new BUSChuongTrinhKhuyenMai();
        private ScaleControls scaleControl = new ScaleControls();
        public frmQLChuongTrinhKM()
        {
            InitializeComponent();
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                ChuongTrinhKhuyenMai ctkm = new ChuongTrinhKhuyenMai();
                using (frmThemChuongTrinhKM themCTKM = new frmThemChuongTrinhKM(ctkm))
                {
                    DialogResult result = themCTKM.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSChuongTrinhKM();
                        MessageBox.Show("Thêm chương trình khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy thêm chương trình khuyến mãi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form thêm chương trình khuyến mãi " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDSChuongTrinhKM()
        {
            try
            {
                List<ChuongTrinhKhuyenMai> dsCTKM = _busChuongTrinhKhuyenMai.GetAllChuongTrinhKhuyenMai();
                if (dsCTKM != null && dsCTKM.Count > 0)
                {
                    var dsCTKMHienThi = dsCTKM.Select(ctkm => new
                    {
                        ctkm.MaKhuyenMai,
                        ctkm.TenChuongTrinh,
                        ctkm.MoTa,
                        ctkm.NgayBatDau,
                        ctkm.NgayKetThuc,
                        ctkm.PhanTramGiam,
                        ctkm.GiaTriGiamToiDa,
                        ctkm.DieuKienApDung,
                        TrangThai = ctkm.TrangThai ? "Hoạt động" : "Không hoạt động"
                    }).ToList();

                    dgvChuongTrinhKM.DataSource = dsCTKMHienThi;

                    dgvChuongTrinhKM.Columns["MaKhuyenMai"].HeaderText = "Mã CTKM";
                    dgvChuongTrinhKM.Columns["TenChuongTrinh"].HeaderText = "Tên CTKM";
                    dgvChuongTrinhKM.Columns["MoTa"].HeaderText = "Mô Tả";
                    dgvChuongTrinhKM.Columns["NgayBatDau"].HeaderText = "Ngày Bắt Đầu";
                    dgvChuongTrinhKM.Columns["NgayKetThuc"].HeaderText = "Ngày Kết Thúc";
                    dgvChuongTrinhKM.Columns["PhanTramGiam"].HeaderText = "Phần Trăm Giảm (%)";
                    dgvChuongTrinhKM.Columns["GiaTriGiamToiDa"].HeaderText = "Giá Trị Giảm Tối Đa";
                    dgvChuongTrinhKM.Columns["DieuKienApDung"].HeaderText = "Điều Kiện Áp Dụng";
                    dgvChuongTrinhKM.Columns["TrangThai"].HeaderText = "Trạng Thái";
                }
                else
                {
                    MessageBox.Show("Không có chương trình khuyến mãi nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách chương trình khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvChuongTrinhKM.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một chương trình khuyến mãi để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maCTKM = dgvChuongTrinhKM.CurrentRow.Cells["MaKhuyenMai"].Value?.ToString();
                if (string.IsNullOrEmpty(maCTKM))
                {
                    MessageBox.Show("Mã Khuyến Mãi không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa chương trình khuyến mãi {maCTKM}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = _busChuongTrinhKhuyenMai.DeleteKM(maCTKM);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadDSChuongTrinhKM();
                        MessageBox.Show("Xóa chương trình khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa chương trình khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    List<ChuongTrinhKhuyenMai> ketQua = _busChuongTrinhKhuyenMai.Search(keyword);
                    if (ketQua.Count > 0)
                    {
                        dgvChuongTrinhKM.DataSource = ketQua;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy chương trình khuyến mãi nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDSChuongTrinhKM();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadDSChuongTrinhKM();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm chương trình khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadDSChuongTrinhKM();
            }
        }

        private void frmQLChuongTrinhKM_Load(object sender, EventArgs e)
        {
            LoadDSChuongTrinhKM();
            scaleControl.RegisterControls(this);
        }

        private void dgvChuongTrinhKM_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvChuongTrinhKM.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một chương trình khuyến mãi để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maKM = dgvChuongTrinhKM.CurrentRow.Cells["MaKhuyenMai"].Value?.ToString();
                if (string.IsNullOrEmpty(maKM))
                {
                    MessageBox.Show("Mã khuyến mãi không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                ChuongTrinhKhuyenMai ctkm = _busChuongTrinhKhuyenMai.GetById(maKM);
                using (frmSuaChuongTrinhKM suaChuongTrinhKM = new frmSuaChuongTrinhKM(ctkm))
                {
                    DialogResult result = suaChuongTrinhKM.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSChuongTrinhKM();
                        MessageBox.Show("Cập nhật chương trình khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa chương trình khuyến mãi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa chương trình khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDSChuongTrinhKM();
        }

        private void frmQLChuongTrinhKM_Resize(object sender, EventArgs e)
        {
            scaleControl.ScaleAllControls(this);
        }
    }
}
