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
    public partial class frmSuaNhanVien : Form
    {
        private NhanVien nhanvien = new NhanVien(); // Khởi tạo đối tượng NhanVien để lưu thông tin nhân viên cần sửa
        private BUSNhanVien BUSNhanVien = new BUSNhanVien(); // Khởi tạo đối tượng BUSNhanVien để xử lý nghiệp vụ liên quan đến nhân viên
        private string text = "Sửa Nhân Viên"; // Biến để lưu tiêu đề của form

        private string btnText = "Sửa"; // Biến để lưu văn bản của nút sửa
        public frmSuaNhanVien(NhanVien nv)
        {
            InitializeComponent();
            // Hiển thị thông tin nhân viên trong form sửa
            nhanvien = nv;
        }

        private void frmSuaNhanVien_Load(object sender, EventArgs e)
        {
            this.Text = text; // Đặt tiêu đề của form
          
            loadinfo(); // Gọi phương thức loadinfo để hiển thị thông tin nhân viên trong các ô nhập liệu

            loadvaitro(); // Gọi phương thức loadvaitro để thêm các vai trò vào combobox

        }
        private void loadvaitro()
        {
                       // Thêm các vai trò vào combobox
            cboVaiTro.Items.Add("Quản lý");
            cboVaiTro.Items.Add("Nhân viên");
            // Chọn vai trò đầu tiên là "Nhân viên"
            cboVaiTro.SelectedIndex = 1;
        }

        private void loadinfo()
        {
            // Hiển thị thông tin nhân viên trong các ô nhập liệu
            txtEmail.Text = nhanvien.Email;
            txtMaNV.Text = nhanvien.MaNhanVien;
            txtHoTen.Text = nhanvien.HoTen;
            cboVaiTro.SelectedItem = nhanvien.VaiTro ? "Quản lý" : "Nhân viên";
            txtSoDienThoai.Text = nhanvien.SoDienThoai;
            txtMatKhau.Text = nhanvien.MatKhau;
            // Đặt giới tính
            if (nhanvien.GioiTinh)
            {
                radNam.Checked = true;
            }
            else
            {
                radNu.Checked = true;
            }
            // Đặt trạng thái hoạt động
            if (nhanvien.TrangThai)
            {
                radHoatDong.Checked = true;
            }
            else
            {
                radKHoatDong.Checked = true;
            }
            txtMaNV.Enabled = false; // Vô hiệu hóa ô nhập liệu mã nhân viên để không cho phép sửa đổi
        }

        private void btnSua_Click(object sender, EventArgs e) 
        {
           
            // Cập nhật thông tin nhân viên từ các ô nhập liệu
            nhanvien.Email = txtEmail.Text;
            nhanvien.HoTen = txtHoTen.Text;
            nhanvien.SoDienThoai = txtSoDienThoai.Text;
            nhanvien.MatKhau = txtMatKhau.Text;
            nhanvien.GioiTinh = radNam.Checked; // Kiểm tra giới tính
            nhanvien.VaiTro = cboVaiTro.SelectedItem.ToString() == "Quản lý"; // Kiểm tra vai trò
            nhanvien.TrangThai = radHoatDong.Checked; // Kiểm tra trạng thái hoạt động
            // Gọi phương thức cập nhật nhân viên từ BUSNhanVien
            BUSNhanVien.UpdateNhanVien(nhanvien);
            this.DialogResult = DialogResult.OK; // Trả về kết quả OK khi sửa thành công
           
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
