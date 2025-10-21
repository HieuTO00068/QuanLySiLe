using BLL_QuanLySiLe;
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
    public partial class frmThemChuongTrinhKM : Form
    {
        private BUSChuongTrinhKhuyenMai _busChuongTrinhKhuyenMai = new BUSChuongTrinhKhuyenMai();
        private ChuongTrinhKhuyenMai ctkm;
        public frmThemChuongTrinhKM(ChuongTrinhKhuyenMai ctkm)
        {
            InitializeComponent();
            this.ctkm = ctkm ?? new ChuongTrinhKhuyenMai();
        }

        private void loadinfo()
        {
            try
            {
                txtMaKM.Text = _busChuongTrinhKhuyenMai.GenerateMaCTKM();
                if (string.IsNullOrEmpty(txtMaKM.Text))
                {
                    throw new Exception("Không thể tạo mã chương trình khuyến mãi tự động.");
                }
                txtMaKM.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin chương trình khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string tenChuongTrinh = txtTenChuongTrinh.Text.Trim();
                DateTime ngayBatDau = dtpNgayBatDau.Value;
                DateTime ngayKetThuc = dtpNgayKetThuc.Value;
                string moTa = txtMoTa.Text.Trim();
                decimal phanTramGiam = nudPhanTramGiam.Value;
                decimal giaTriGiamToiDa = nudGiaTriGiamToiDa.Value;
                string dieuKienApDung = txtDieuKienApDung.Text.Trim();
                bool trangThai = radHoatDong.Checked;

                // --- Các kiểm tra hợp lệ đã có, giữ nguyên ---
                if (string.IsNullOrEmpty(tenChuongTrinh))
                {
                    MessageBox.Show("Vui lòng điền tên chương trình khuyến mãi!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenChuongTrinh.Focus();
                    return;
                }

                if (ngayBatDau > ngayKetThuc)
                {
                    MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpNgayKetThuc.Focus();
                    return;
                }

                if (phanTramGiam < 0 || phanTramGiam > 100)
                {
                    MessageBox.Show("Phần trăm giảm phải nằm trong khoảng từ 0 đến 100!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudPhanTramGiam.Focus();
                    return;
                }

                if (giaTriGiamToiDa < 0)
                {
                    MessageBox.Show("Giá trị giảm tối đa không thể là số âm!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudGiaTriGiamToiDa.Focus();
                    return;
                }
                // ---------------------------------------------

                ChuongTrinhKhuyenMai newCtkm = new ChuongTrinhKhuyenMai
                {
                    TenChuongTrinh = tenChuongTrinh,
                    NgayBatDau = ngayBatDau,
                    NgayKetThuc = ngayKetThuc,
                    MoTa = string.IsNullOrEmpty(moTa) ? null : moTa,
                    PhanTramGiam = phanTramGiam,
                    GiaTriGiamToiDa = giaTriGiamToiDa,
                    DieuKienApDung = string.IsNullOrEmpty(dieuKienApDung) ? null : dieuKienApDung,
                    TrangThai = trangThai
                };


                string result = _busChuongTrinhKhuyenMai.InsertKM(newCtkm); // Giả sử newCtkm.MaKhuyenMai được gán lại bên trong hàm InsertKM nếu là identity

                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Thêm chương trình khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFormControls();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Thêm chương trình khuyến mãi không thành công: " + result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi cố gắng thêm chương trình khuyến mãi: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmThemChuongTrinhKM_Load(object sender, EventArgs e)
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

        private void ClearFormControls()
        {
            txtTenChuongTrinh.Clear();
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now.AddDays(7); 
            txtMoTa.Clear();
            nudPhanTramGiam.Value = 0;
            nudGiaTriGiamToiDa.Value = 0;
            txtDieuKienApDung.Clear();
            radHoatDong.Checked = true;
        }

       
    }
}
