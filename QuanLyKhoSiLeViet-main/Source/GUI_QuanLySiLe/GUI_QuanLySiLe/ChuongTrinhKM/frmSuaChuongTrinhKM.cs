using BLL_QuanLySiLe;
using BUS_QuanLySiLe;
using DTO_QuanLySiLe;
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
    public partial class frmSuaChuongTrinhKM : Form
    {
        private BUSChuongTrinhKhuyenMai _busChuongTrinhKhuyenMai = new BUSChuongTrinhKhuyenMai();
        private ChuongTrinhKhuyenMai ctkm;
        public frmSuaChuongTrinhKM(ChuongTrinhKhuyenMai ctkm)
        {
            InitializeComponent();
            this.ctkm = ctkm ?? throw new ArgumentNullException(nameof(ctkm), "Chương trình khuyến mãi không được null");
        }

        private void loadinfo()
        {
            try
            {
                txtMaKM.Text = ctkm.MaKhuyenMai;
                txtMaKM.Enabled = false; 
                txtTenChuongTrinh.Text = ctkm.TenChuongTrinh;
                dtpNgayBatDau.Value = ctkm.NgayBatDau;
                dtpNgayKetThuc.Value = ctkm.NgayKetThuc;
                txtMoTa.Text = ctkm.MoTa ?? string.Empty;
                nudPhanTramGiam.Value = ctkm.PhanTramGiam ?? 0;
                nudGiaTriGiamToiDa.Value = ctkm.GiaTriGiamToiDa ?? 0;
                txtMoTa.Text = ctkm.MoTa ?? string.Empty;
                txtDieuKienApDung.Text = ctkm.DieuKienApDung ?? string.Empty;
                radHoatDong.Checked = ctkm.TrangThai; 
                radKHoatDong.Checked = !ctkm.TrangThai;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin chương trình khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu từ các controls
                string maKM = txtMaKM.Text.Trim();
                string tenChuongTrinh = txtTenChuongTrinh.Text.Trim();
                DateTime ngayBatDau = dtpNgayBatDau.Value;
                DateTime ngayKetThuc = dtpNgayKetThuc.Value;
                string moTa = txtMoTa.Text.Trim();
                decimal phanTramGiam = nudPhanTramGiam.Value;
                decimal giaTriGiamToiDa = nudGiaTriGiamToiDa.Value;
                string dieuKienApDung = txtDieuKienApDung.Text.Trim();
                bool trangThai = radHoatDong.Checked; // Lấy trạng thái từ radio button "Hoạt động"

                // 2. Kiểm tra dữ liệu đầu vào cơ bản
                if (string.IsNullOrEmpty(tenChuongTrinh))
                {
                    MessageBox.Show("Vui lòng điền tên chương trình khuyến mãi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenChuongTrinh.Focus();
                    return;
                }

                if (ngayBatDau > ngayKetThuc)
                {
                    MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpNgayKetThuc.Focus();
                    return;
                }

                if (phanTramGiam < 0 || phanTramGiam > 100)
                {
                    MessageBox.Show("Phần trăm giảm phải từ 0 đến 100!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudPhanTramGiam.Focus();
                    return;
                }

                ctkm.MaKhuyenMai = maKM;
                ctkm.TenChuongTrinh = tenChuongTrinh;
                ctkm.NgayBatDau = ngayBatDau;
                ctkm.NgayKetThuc = ngayKetThuc;
                ctkm.MoTa = string.IsNullOrEmpty(moTa) ? null : moTa; 
                ctkm.PhanTramGiam = phanTramGiam;
                ctkm.GiaTriGiamToiDa = giaTriGiamToiDa;
                ctkm.DieuKienApDung = string.IsNullOrEmpty(dieuKienApDung) ? null : dieuKienApDung; 
                ctkm.TrangThai = trangThai;

                string result = _busChuongTrinhKhuyenMai.UpdateKM(ctkm);

                if (string.IsNullOrEmpty(result)) 
                {
                    MessageBox.Show("Cập nhật chương trình khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; 
                    this.Close(); 
                }
                else
                {
                    MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật chương trình khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmSuaChuongTrinhKM_Load(object sender, EventArgs e)
        {
            try
            {
                loadinfo(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
