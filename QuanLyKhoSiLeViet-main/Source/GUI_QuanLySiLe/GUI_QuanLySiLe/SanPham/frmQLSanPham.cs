using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_QuanLySiLe;
using BUS_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;

namespace GUI_QuanLySiLe
{
    public partial class frmQLSanPham : Form
    {
        private BUSSanPham busSanPham = new BUSSanPham();
        private BUSLoaiSanPham _busLoaiSanPham = new BUSLoaiSanPham();
        private ScaleControls scaleControls = new ScaleControls();

        public frmQLSanPham()
        {
            InitializeComponent();
        }

        private void LoadSanPham()
        {
            try
            {
                var sanPhams = busSanPham.GetAll();
                var loaiSanPhams = _busLoaiSanPham.GetAllLoaiSanPham(); // Lấy danh sách loại sản phẩm

                if (sanPhams != null && sanPhams.Count > 0)
                {
                    // Tạo một danh sách các đối tượng ẩn danh để hiển thị
                    var sanPhamsHienThi = sanPhams.Select(sp => new
                    {
                        sp.MaSanPham,
                        sp.TenSanPham,
                        // Thay MaLoaiSP bằng TenLoai
                        TenLoaiSP = loaiSanPhams.FirstOrDefault(lsp => lsp.MaLoaiSP == sp.MaLoaiSP)?.TenLoai ?? "Không xác định",
                        sp.MoTa,
                        sp.HinhAnh,
                        sp.GiaSi,
                        sp.GiaLe,
                        sp.DonVi,
                        sp.SoLuongTon,
                        TrangThai = sp.TrangThai ? "Đang Kinh Doanh" : "Ngừng Kinh Doanh"
                    }).ToList();

                    dgvSanPham.DataSource = sanPhamsHienThi;
                }
                else
                {
                    dgvSanPham.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            try
            {
                // Đặt tên cột và tiêu đề hiển thị
                dgvSanPham.Columns["MaSanPham"].HeaderText = "Mã Sản Phẩm";
                dgvSanPham.Columns["TenSanPham"].HeaderText = "Tên Sản Phẩm";
                dgvSanPham.Columns["TenLoaiSP"].HeaderText = "Tên Loại SP";
                dgvSanPham.Columns["MoTa"].HeaderText = "Mô Tả";
                dgvSanPham.Columns["HinhAnh"].HeaderText = "Hình Ảnh";
                dgvSanPham.Columns["GiaSi"].HeaderText = "Giá Sỉ";
                dgvSanPham.Columns["GiaLe"].HeaderText = "Giá Lẻ";
                dgvSanPham.Columns["DonVi"].HeaderText = "Đơn Vị";
                dgvSanPham.Columns["SoLuongTon"].HeaderText = "Số Lượng Tồn";
                // Giữ nguyên tên cột là TrangThai và gán HeaderText
                dgvSanPham.Columns["TrangThai"].HeaderText = "Trạng Thái";

                // Tùy chỉnh định dạng cột
                dgvSanPham.Columns["GiaSi"].DefaultCellStyle.Format = "N0";
                dgvSanPham.Columns["GiaLe"].DefaultCellStyle.Format = "N0";
                dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cấu hình DataGridView: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                SanPham sp = new SanPham();
                using (frmThemSanPham themSanPham = new frmThemSanPham(sp))
                {
                    DialogResult result = themSanPham.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadSanPham();
                        MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy thêm sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form thêm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSanPham.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một sản phẩm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maSanPham = dgvSanPham.CurrentRow.Cells["MaSanPham"].Value?.ToString();
                if (string.IsNullOrEmpty(maSanPham))
                {
                    MessageBox.Show("Mã sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm {maSanPham}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = busSanPham.Delete(maSanPham);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadSanPham();
                        MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sửa hàm TimKiem()
        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    List<SanPham> ketQua = busSanPham.Search(keyword);

                    if (ketQua.Count > 0)
                    {
                        // Lấy danh sách loại sản phẩm
                        var loaiSanPhams = _busLoaiSanPham.GetAllLoaiSanPham();

                        // Tạo danh sách các đối tượng ẩn danh để hiển thị, giống hệt hàm LoadSanPham()
                        var sanPhamsHienThi = ketQua.Select(sp => new
                        {
                            sp.MaSanPham,
                            sp.TenSanPham,
                            TenLoaiSP = loaiSanPhams.FirstOrDefault(lsp => lsp.MaLoaiSP == sp.MaLoaiSP)?.TenLoai ?? "Không xác định",
                            sp.MoTa,
                            sp.HinhAnh,
                            sp.GiaSi,
                            sp.GiaLe,
                            sp.DonVi,
                            sp.SoLuongTon,
                            TrangThai = sp.TrangThai ? "Đang Kinh Doanh" : "Ngừng Kinh Doanh"
                        }).ToList();

                        dgvSanPham.DataSource = sanPhamsHienThi;
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSanPham();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadSanPham();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadSanPham();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void frmQLSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSanPham();
                ConfigureDataGridView();
                scaleControls.RegisterControls(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSanPham_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvSanPham.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một sản phẩm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maSanPham = dgvSanPham.CurrentRow.Cells["MaSanPham"].Value?.ToString();
                if (string.IsNullOrEmpty(maSanPham))
                {
                    MessageBox.Show("Mã sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SanPham sp = busSanPham.GetById(maSanPham);
                using (frmSuaSanPham suaSanPham = new frmSuaSanPham(sp))
                {
                    DialogResult result = suaSanPham.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadSanPham();
                        MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        MessageBox.Show("Hủy sửa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dgvSanPham.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một sản phẩm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maSanPham = dgvSanPham.CurrentRow.Cells["MaSanPham"].Value?.ToString();
                if (string.IsNullOrEmpty(maSanPham))
                {
                    MessageBox.Show("Mã sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm {maSanPham}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = busSanPham.Delete(maSanPham);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadSanPham();
                        MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadSanPham();
        }

        private void frmQLSanPham_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}