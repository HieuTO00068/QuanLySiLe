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
    public partial class frmThemPhieuGiaoDichKho : Form
    {
        private BUSPhieuGiaoDichKho _busPhieuGiaoDichKho = new BUSPhieuGiaoDichKho();
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        private BUSNhanVien _busNhanVien = new BUSNhanVien();
        private BUSNhaCungCap _busNhaCungCap = new BUSNhaCungCap();
        private PhieuGiaoDichKho phieuGDK;
        public frmThemPhieuGiaoDichKho(PhieuGiaoDichKho pgdk)
        {
            InitializeComponent();
            this.phieuGDK = pgdk ?? new PhieuGiaoDichKho();
        }

        private void ClearControls()
        {
            cboMaKho.SelectedIndex = -1;
            cboMaNhanVien.SelectedIndex = -1; 
            cboMaNhaCungCap.SelectedIndex = -1; 
            cboLoaiGiaoDich.SelectedIndex = -1; 
            dtpNgayGiaoDich.Value = DateTime.Now;
            radHoatDong.Checked = true;
            radKHoatDong.Checked = false;
            txtGhiChu.Clear();
            cboMaKho.Focus(); 
        }

        private void frmThemPhieuGiaoDichKho_Load(object sender, EventArgs e)
        {
            try
            {
                LoadComboBoxData();
                LoadInfo();

                // Sửa lỗi: Tự động chọn giá trị đầu tiên cho các ComboBox
                if (cboMaKho.Items.Count > 0)
                {
                    cboMaKho.SelectedIndex = 0;
                }
                if (cboMaNhanVien.Items.Count > 0)
                {
                    cboMaNhanVien.SelectedIndex = 0;
                }
                cboLoaiGiaoDich.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void LoadInfo()
        {
            try
            {
                txtMaPhieuGiaoDich.Text = _busPhieuGiaoDichKho.GenerateMaPhieuGiaoDichKho();
                if (string.IsNullOrEmpty(txtMaPhieuGiaoDich.Text))
                {
                    throw new Exception("Không thể tạo mã phiếu giao dịch kho tự động.");
                }
                txtMaPhieuGiaoDich.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin phiếu giao dịch kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maKho = cboMaKho.SelectedValue.ToString();
                string maNhanVien = cboMaNhanVien.SelectedValue.ToString();
                string maNCC = cboMaNhaCungCap.SelectedValue.ToString();
                string loaiGiaoDich = cboLoaiGiaoDich.SelectedItem.ToString(); 

                DateTime ngayGiaoDich = dtpNgayGiaoDich.Value;
                string ghiChu = txtGhiChu.Text.Trim();

                if (string.IsNullOrEmpty(maKho))
                {
                    MessageBox.Show("Vui lòng chọn **kho hàng**!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaKho.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(maNhanVien))
                {
                    MessageBox.Show("Vui lòng chọn **nhân viên**!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaNhanVien.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(loaiGiaoDich))
                {
                    MessageBox.Show("Vui lòng chọn **loại giao dịch**!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboLoaiGiaoDich.Focus();
                    return;
                }

                bool trangThai = radHoatDong.Checked; 

                PhieuGiaoDichKho newPhieu = new PhieuGiaoDichKho
                {
                    MaPhieuGiaoDich = txtMaPhieuGiaoDich.Text, // Gán mã phiếu đã được tạo sẵn
                    MaKho = maKho,
                    MaNhanVien = maNhanVien,
                    MaNCC = string.IsNullOrEmpty(maNCC) ? null : maNCC,
                    LoaiGiaoDich = loaiGiaoDich,
                    NgayGiaoDich = ngayGiaoDich,
                    GhiChu = string.IsNullOrEmpty(ghiChu) ? null : ghiChu,
                    TrangThai = trangThai // Gán giá trị trạng thái mới
                };
                string result = _busPhieuGiaoDichKho.InsertPhieuGiaoDichKho(newPhieu);

                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Thêm phiếu giao dịch kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Sau khi thêm thành công, bạn nên load lại danh sách hoặc làm mới form
                    ClearControls();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lỗi: " + result, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi cố gắng thêm phiếu giao dịch kho: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
