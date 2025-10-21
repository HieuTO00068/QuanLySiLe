using System;
using System.Windows.Forms;
using BUS_QuanLySiLe;
using DTO_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmThemLoaiSanPham : Form
    {
        private BUSLoaiSanPham busLoaiSP = new BUSLoaiSanPham();
        private LoaiSanPham loaiSP;

        public frmThemLoaiSanPham(LoaiSanPham lsp)
        {
            InitializeComponent();
            this.loaiSP = lsp ?? new LoaiSanPham();
        }

        private void loadinfo()
        {
            try
            {
                txtMaLSP.Text = busLoaiSP.GenerateMaLoaiSanPham();
                if (string.IsNullOrEmpty(txtMaLSP.Text))
                {
                    throw new Exception("Không thể tạo mã loại sản phẩm tự động.");
                }
                txtMaLSP.Enabled = false; // Không cho phép chỉnh sửa mã
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maLoaiSP = txtMaLSP.Text.Trim();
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
                loaiSP.MaLoaiSP = maLoaiSP;
                loaiSP.TenLoai = tenLoai;
                loaiSP.GhiChu = string.IsNullOrEmpty(ghiChu) ? null : ghiChu;
                loaiSP.TrangThai = radHoatDong.Checked;

                // Gọi BUS để thêm loại sản phẩm
                string result = busLoaiSP.AddLoaiSanPham(loaiSP);
                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Thêm loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lỗi khi thêm loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmThemLoaiSanPham_Load(object sender, EventArgs e)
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