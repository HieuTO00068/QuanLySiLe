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
    public partial class frmSuaPhieuGiaoDichKho : Form
    {
        private BUSPhieuGiaoDichKho _busPhieuGiaoDichKho = new BUSPhieuGiaoDichKho();
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private BUSNhanVien _busNhanVien = new BUSNhanVien();
        private BUSNhaCungCap _busNhaCungCap = new BUSNhaCungCap();
        private PhieuGiaoDichKho phieuGDK;
        public frmSuaPhieuGiaoDichKho(PhieuGiaoDichKho pgdk)
        {
            InitializeComponent();
            this.phieuGDK = pgdk ?? new PhieuGiaoDichKho();
        }

        private void LoadInfo()
        {
            try
            {
                txtMaPhieuGiaoDich.Text = phieuGDK.MaPhieuGiaoDich;
                txtMaPhieuGiaoDich.Enabled = false;

                // Load dữ liệu từ đối tượng phieuGDK vào các control
                if (phieuGDK.MaKho != null)
                {
                    cboMaKho.SelectedValue = phieuGDK.MaKho;
                }
                else
                {
                    cboMaKho.SelectedIndex = -1;
                }

                if (phieuGDK.MaNhanVien != null)
                {
                    cboMaNhanVien.SelectedValue = phieuGDK.MaNhanVien;
                }
                else
                {
                    cboMaNhanVien.SelectedIndex = -1;
                }

                if (phieuGDK.MaNCC != null)
                {
                    cboMaNhaCungCap.SelectedValue = phieuGDK.MaNCC;
                }
                else
                {
                    cboMaNhaCungCap.SelectedIndex = -1;
                }

                // --- Bắt đầu phần sửa đổi cho cboLoaiGiaoDich ---
                // Do bạn đã set cứng item trong UI, ta sẽ tìm item tương ứng
                if (phieuGDK.LoaiGiaoDich != null)
                {
                    // Duyệt qua từng item để tìm giá trị phù hợp
                    int index = cboLoaiGiaoDich.FindStringExact(phieuGDK.LoaiGiaoDich);
                    if (index != -1)
                    {
                        cboLoaiGiaoDich.SelectedIndex = index;
                    }
                    else
                    {
                        // Không tìm thấy giá trị trong danh sách, có thể hiển thị cảnh báo
                        MessageBox.Show($"Loại giao dịch '{phieuGDK.LoaiGiaoDich}' không tồn tại trong danh sách.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cboLoaiGiaoDich.SelectedIndex = -1;
                    }
                }
                else
                {
                    cboLoaiGiaoDich.SelectedIndex = -1;
                }
                // --- Kết thúc phần sửa đổi ---

                // --- Phần xử lý trạng thái không cần sửa, đã đúng với logic bool
                if (phieuGDK.TrangThai)
                {
                    radHoatDong.Checked = true;
                    radKHoatDong.Checked = false;
                }
                else
                {
                    radHoatDong.Checked = false;
                    radKHoatDong.Checked = true;
                }

                dtpNgayGiaoDich.Value = phieuGDK.NgayGiaoDich;
                txtGhiChu.Text = phieuGDK.GhiChu;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin phiếu giao dịch kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxData()
        {
            try
            {
                List<KhoHang> dsKhoHang = _busKhoHang.GetAllKhoHang();
                cboMaKho.DataSource = dsKhoHang;
                cboMaKho.DisplayMember = "TenKho";
                cboMaKho.ValueMember = "MaKho";
                cboMaKho.Text = "";


                List<NhanVien> dsNhanVien = _busNhanVien.GetNhanVien();
                cboMaNhanVien.DataSource = dsNhanVien;
                cboMaNhanVien.DisplayMember = "HoTen";
                cboMaNhanVien.ValueMember = "MaNhanVien";
                cboMaNhanVien.Text = "";

                List<NhaCungCap> dsNCC = _busNhaCungCap.GetAllNhaCungCap();
                cboMaNhaCungCap.DataSource = dsNCC;
                cboMaNhaCungCap.DisplayMember = "TenNCC";
                cboMaNhaCungCap.ValueMember = "MaNCC";
                cboMaNhaCungCap.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu cho ComboBox: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmSuaPhieuGiaoDichKho_Load(object sender, EventArgs e)
        {
            try
            {
                LoadComboBoxData();
                LoadInfo();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string maKho = cboMaKho.SelectedValue?.ToString();
                string maNhanVien = cboMaNhanVien.SelectedValue?.ToString();
                string maNCC = cboMaNhaCungCap.SelectedValue?.ToString();
                string loaiGiaoDich = cboLoaiGiaoDich.SelectedItem?.ToString();
                DateTime ngayGiaoDich = dtpNgayGiaoDich.Value;
                string ghiChu = txtGhiChu.Text.Trim();
                bool trangThai = radHoatDong.Checked; // Lấy trạng thái mới từ RadioButton

                if (string.IsNullOrEmpty(maKho))
                {
                    MessageBox.Show("Vui lòng chọn kho hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaKho.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(maNhanVien))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaNhanVien.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(loaiGiaoDich))
                {
                    MessageBox.Show("Vui lòng chọn loại giao dịch!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboLoaiGiaoDich.Focus();
                    return;
                }

                phieuGDK.MaKho = maKho;
                phieuGDK.MaNhanVien = maNhanVien;
                phieuGDK.MaNCC = string.IsNullOrEmpty(maNCC) ? null : maNCC; // Gán null nếu không có NCC
                phieuGDK.LoaiGiaoDich = loaiGiaoDich;
                phieuGDK.NgayGiaoDich = ngayGiaoDich;
                phieuGDK.GhiChu = string.IsNullOrEmpty(ghiChu) ? null : ghiChu;
                phieuGDK.TrangThai = trangThai; // Gán trạng thái mới

                string result = _busPhieuGiaoDichKho.UpdatePhieuGiaoDichKho(phieuGDK);

                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Cập nhật phiếu giao dịch kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lỗi khi cập nhật phiếu giao dịch kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
