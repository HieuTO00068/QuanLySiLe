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
using DTO_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmThemSanPham : Form
    {
        private BUSSanPham busSanPham = new BUSSanPham();
        private SanPham sanPham;
        private string text = "Thêm Sản Phẩm";
        private string btnText = "Thêm";
        private string imageFolderPath = Path.Combine(Application.StartupPath, "Images");
        private string selectedImagePath; // Lưu tạm đường dẫn hình ảnh được chọn

        public frmThemSanPham(SanPham sp)
        {
            InitializeComponent();
            this.sanPham = sp ?? new SanPham();
        }

        private void loadinfo()
        {
            try
            {
                // Nếu sanPham không có MaSanPham, đây là thêm mới
                if (string.IsNullOrEmpty(sanPham.MaSanPham))
                {
                    txtMaSP.Text = busSanPham.GenerateMaSanPham(); // Sinh mã tự động
                    if (string.IsNullOrEmpty(txtMaSP.Text))
                    {
                        throw new Exception("Không thể tạo mã sản phẩm tự động.");
                    }
                    txtMaSP.Enabled = false; // Không cho phép chỉnh sửa mã
                    radDangKinhDoanh.Checked = true; // Mặc định là "Đang kinh doanh"
                    picSP.Image = Properties.Resources.default_image; // Hình ảnh mặc định
                    picSP.SizeMode = PictureBoxSizeMode.Zoom;
                    selectedImagePath = null; // Không có hình ảnh được chọn
                }
                else
                {
                    txtMaSP.Text = sanPham.MaSanPham;
                    txtMaSP.Enabled = false; // Không cho phép chỉnh sửa mã
                    txtTenSP.Text = sanPham.TenSanPham;
                    cboMaLoaiSP.SelectedValue = sanPham.MaLoaiSP ?? "";
                    ttxMoTa.Text = sanPham.MoTa;
                    picSP.Image = imageUtil.LoadImage(sanPham.HinhAnh) ?? Properties.Resources.default_image;
                    picSP.SizeMode = PictureBoxSizeMode.Zoom;
                    selectedImagePath = sanPham.HinhAnh; // Lưu đường dẫn hiện tại
                    nudGiaSi.Value = sanPham.GiaSi > 0 ? sanPham.GiaSi : 0; // Đặt giá trị mặc định 0 nếu không hợp lệ
                    nudGiale.Value = sanPham.GiaLe > 0 ? sanPham.GiaLe : 0; // Đặt giá trị mặc định 0 nếu không hợp lệ
                    cboDonViTinh.SelectedItem = sanPham.DonVi ?? "Cái";
                    radDangKinhDoanh.Checked = sanPham.TrangThai;
                    radNgungKinhDoanh.Checked = !sanPham.TrangThai;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadMaLoaiSP()
        {
            try
            {
                if (cboMaLoaiSP == null)
                {
                    MessageBox.Show("ComboBox cboMaLoaiSP chưa được khởi tạo trong form! Vui lòng kiểm tra thiết kế form.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var loaiSanPhams = busSanPham.GetLoaiSanPhams();
                cboMaLoaiSP.DataSource = loaiSanPhams;
                cboMaLoaiSP.DisplayMember = "TenLoai";
                cboMaLoaiSP.ValueMember = "MaLoaiSP";

                // Chọn giá trị mặc định
                if (!string.IsNullOrEmpty(sanPham.MaLoaiSP) && loaiSanPhams.Any(lsp => lsp.MaLoaiSP == sanPham.MaLoaiSP))
                {
                    cboMaLoaiSP.SelectedValue = sanPham.MaLoaiSP;
                }
                else if (loaiSanPhams.Count > 0)
                {
                    cboMaLoaiSP.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadDonViTinh()
        {
            try
            {
                if (cboDonViTinh == null)
                {
                    MessageBox.Show("ComboBox cboDonViTinh chưa được khởi tạo trong form! Vui lòng kiểm tra thiết kế form.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                cboDonViTinh.Items.Clear();
                cboDonViTinh.Items.AddRange(new[] { "Cái", "Hộp", "Thùng", "Kg" });

                // Chọn giá trị mặc định
                if (!string.IsNullOrEmpty(sanPham.DonVi) && cboDonViTinh.Items.Contains(sanPham.DonVi))
                {
                    cboDonViTinh.SelectedItem = sanPham.DonVi;
                }
                else
                {
                    cboDonViTinh.SelectedIndex = 0; // Mặc định chọn "Cái"
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách đơn vị tính: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maSanPham = txtMaSP.Text.Trim();
                string tenSanPham = txtTenSP.Text.Trim();
                string maLoaiSP = cboMaLoaiSP.SelectedValue?.ToString();
                string moTa = ttxMoTa.Text.Trim();
                decimal giaSi = nudGiaSi.Value;
                decimal giaLe = nudGiale.Value;
                string donVi = cboDonViTinh.SelectedItem?.ToString();
                bool trangThai = radDangKinhDoanh.Checked;

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(tenSanPham))
                {
                    MessageBox.Show("Vui lòng điền tên sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenSP.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(maLoaiSP))
                {
                    MessageBox.Show("Vui lòng chọn loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboMaLoaiSP.Focus();
                    return;
                }

                if (giaSi <= 0 || giaSi > 1000000000) // Thêm giới hạn tối đa
                {
                    MessageBox.Show("Giá sỉ phải lớn hơn 0 và không vượt quá 1,000,000,000!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudGiaSi.Focus();
                    return;
                }

                if (giaLe <= 0 || giaLe > 1000000000) // Thêm giới hạn tối đa
                {
                    MessageBox.Show("Giá lẻ phải lớn hơn 0 và không vượt quá 1,000,000,000!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nudGiale.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(donVi))
                {
                    MessageBox.Show("Vui lòng chọn đơn vị tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboDonViTinh.Focus();
                    return;
                }

                // Lưu hình ảnh nếu có
                string hinhAnh = null; // Mặc định không có hình ảnh
                if (picSP.Image != null && picSP.Image != Properties.Resources.default_image && !string.IsNullOrEmpty(selectedImagePath))
                {
                    try
                    {
                        hinhAnh = imageUtil.SaveImage(picSP.Image, imageFolderPath);
                        if (string.IsNullOrEmpty(hinhAnh))
                        {
                            MessageBox.Show("Lưu hình ảnh thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi lưu hình ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Cập nhật đối tượng sanPham
                sanPham.MaSanPham = maSanPham;
                sanPham.TenSanPham = tenSanPham;
                sanPham.MaLoaiSP = maLoaiSP;
                sanPham.MoTa = string.IsNullOrEmpty(moTa) ? null : moTa;
                sanPham.HinhAnh = hinhAnh;
                sanPham.GiaSi = giaSi;
                sanPham.GiaLe = giaLe;
                sanPham.DonVi = donVi;
                sanPham.TrangThai = trangThai;

                // Gọi BUS để thêm sản phẩm
                string result = busSanPham.Insert(sanPham);
                if (string.IsNullOrEmpty(result))
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lỗi khi thêm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnChonHinhAnh_Click(object sender, EventArgs e)
        {
            try
            {
                if (imageUtil.SelectImageForPictureBox(picSP, out string selectedPath))
                {
                    selectedImagePath = selectedPath; // Lưu đường dẫn hình ảnh được chọn
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn hình ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmThemSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = text; // Đặt tiêu đề form
                loadMaLoaiSP(); // Tải danh sách loại sản phẩm
                loadDonViTinh(); // Tải danh sách đơn vị tính
                loadinfo(); // Tải thông tin sản phẩm
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChonHinhAnh_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (imageUtil.SelectImageForPictureBox(picSP, out string selectedPath))
                {
                    selectedImagePath = selectedPath; // Lưu đường dẫn hình ảnh được chọn
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn hình ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}