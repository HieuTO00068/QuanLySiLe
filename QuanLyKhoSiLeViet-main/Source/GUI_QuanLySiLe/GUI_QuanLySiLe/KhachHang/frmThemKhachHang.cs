using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL_QuanLySiLe;
using DTO_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmThemKhachHang : Form
    {
        private BUSKhachHang busKhachHang = new BUSKhachHang();
        private KhachHang khachHang;
        private string text = "Thêm Khách Hàng";
        private string btnText = "Thêm";

        public frmThemKhachHang(KhachHang kh)
        {
            InitializeComponent();
            this.khachHang = kh;
        }



        private void loadloaikhachhang()
        {
            try
            {
                if (cboLoaiKhachHang == null)
                {
                    MessageBox.Show("ComboBox cboLoaiKhachHang chưa được khởi tạo trong form! Vui lòng kiểm tra thiết kế form.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                cboLoaiKhachHang.Items.Clear(); // Xóa các mục hiện có
                cboLoaiKhachHang.Items.Add("Sỉ"); // Thêm mục "Sỉ"
                cboLoaiKhachHang.Items.Add("Lẻ"); // Thêm mục "Lẻ"

                // Chọn giá trị mặc định
                if (!string.IsNullOrEmpty(khachHang.LoaiKhachHang) && cboLoaiKhachHang.Items.Contains(khachHang.LoaiKhachHang))
                {
                    cboLoaiKhachHang.SelectedItem = khachHang.LoaiKhachHang;
                }
                else
                {
                    cboLoaiKhachHang.SelectedIndex = 0; // Mặc định chọn "Sỉ"
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách loại khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Loadinfo()
        {
            try
            {
                // Nếu khachHang không có MaKhachHang, đây là thêm mới
                if (string.IsNullOrEmpty(khachHang.MaKhachHang))
                {
                    txtMaKhachHang.Text = busKhachHang.GenerateMaKhachHang(); // Sinh mã tự động
                    txtMaKhachHang.Enabled = false; // Không cho phép chỉnh sửa mã
                }
                else
                {
                    // Nếu có MaKhachHang, đây là sửa (tuy nhiên form này chỉ dùng để thêm)
                    text = "Thêm Khách Hàng"; // Giữ tiêu đề là "Thêm Khách Hàng"
                    btnThem.Text = "Thêm"; // Giữ văn bản nút là "Thêm"
                    txtMaKhachHang.Text = khachHang.MaKhachHang;
                    txtMaKhachHang.Enabled = false; // Không cho phép chỉnh sửa mã
                    txtTenKhachHang.Text = khachHang.TenKhachHang;
                    cboLoaiKhachHang.SelectedItem = khachHang.LoaiKhachHang ?? "Sỉ";
                    txtSoDienThoai.Text = khachHang.SoDienThoai;
                    txtEmail.Text = khachHang.Email;
                    txtDiaChi.Text = khachHang.DiaChi;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ThemKhachHang(); // Gọi hàm thêm khách hàng
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ThemKhachHang()
        {
            try
            {
                string maKhachHang = txtMaKhachHang.Text.Trim();
                string tenKhachHang = txtTenKhachHang.Text.Trim();
                string loaiKhachHang = cboLoaiKhachHang.SelectedItem?.ToString();
                string soDienThoai = txtSoDienThoai.Text.Trim();
                string email = txtEmail.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();
                bool trangThai = radHoatDong.Checked; 

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrEmpty(tenKhachHang) || string.IsNullOrEmpty(soDienThoai))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ tên khách hàng và số điện thoại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Regex.IsMatch(soDienThoai, @"^\d{10,11}$"))
                {
                    MessageBox.Show("Số điện thoại phải có 10 hoặc 11 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoDienThoai.Focus();
                    return;
                }

                if (!string.IsNullOrWhiteSpace(email) && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Email không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(loaiKhachHang))
                {
                    MessageBox.Show("Vui lòng chọn loại khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cboLoaiKhachHang.Focus();
                    return;
                }

                // Cập nhật đối tượng khachHang
                khachHang.MaKhachHang = maKhachHang;
                khachHang.TenKhachHang = tenKhachHang;
                khachHang.LoaiKhachHang = loaiKhachHang;
                khachHang.SoDienThoai = soDienThoai;
                khachHang.Email = email;
                khachHang.DiaChi = diaChi;
                khachHang.TrangThai = trangThai;

                // Gọi BUS để thêm khách hàng
                string result = busKhachHang.InsertKhachHang(khachHang);
                if (result.Contains("thành công"))
                {
                    MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Lỗi khi thêm khách hàng: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmThemKhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                this.Text = text; // Đặt tiêu đề form
                btnThem.Text = btnText; // Đặt văn bản cho nút Thêm
                loadloaikhachhang(); // Tải danh sách loại khách hàng
                Loadinfo(); // Tải thông tin khách hàng (nếu có)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmThemKhachHang_Load_1(object sender, EventArgs e)
        {
            try
            {
                this.Text = text; // Đặt tiêu đề form
                btnThem.Text = btnText; // Đặt văn bản cho nút Thêm
                loadloaikhachhang(); // Tải danh sách loại khách hàng
                Loadinfo(); // Tải thông tin khách hàng (nếu có)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}