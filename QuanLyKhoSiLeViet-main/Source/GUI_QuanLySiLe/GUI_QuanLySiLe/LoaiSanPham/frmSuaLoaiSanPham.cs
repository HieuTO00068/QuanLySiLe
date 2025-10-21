using System;
using System.Windows.Forms;
using BUS_QuanLySiLe;
using DTO_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmSuaLoaiSanPham : Form
    {
        private BUSLoaiSanPham busLoaiSP = new BUSLoaiSanPham();
        private LoaiSanPham loaiSP;

        public frmSuaLoaiSanPham(LoaiSanPham lsp)
        {
            InitializeComponent();
            this.loaiSP = lsp ?? throw new ArgumentNullException(nameof(lsp), "Loại sản phẩm không được null");
        }

        private void loadinfo()
        {
            try
            {
                txtMaLSP.Text = loaiSP.MaLoaiSP;
                txtMaLSP.Enabled = false; // Không cho phép chỉnh sửa mã
                txtTenLSP.Text = loaiSP.TenLoai;
                txtGhiChu.Text = loaiSP.GhiChu ?? string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string tenLoai = txtTenLSP.Text.Trim();
                string ghiChu = txtGhiChu.Text.Trim();

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(tenLoai))
                {
                    MessageBox.Show("Vui lòng điền tên loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenLSP.Focus();
                    return;
                }

                // Cập nhật đối tượng loaiSP
                loaiSP.TenLoai = tenLoai;
                loaiSP.GhiChu = string.IsNullOrEmpty(ghiChu) ? null : ghiChu;
                loaiSP.TrangThai = radHoatDong.Checked;

                // Gọi BUS để cập nhật loại sản phẩm
                string result = busLoaiSP.UpdateLoaiSanPham(loaiSP);
                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Cập nhật loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lỗi khi cập nhật loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmSuaLoaiSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                loadinfo(); // Tải thông tin loại sản phẩm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}