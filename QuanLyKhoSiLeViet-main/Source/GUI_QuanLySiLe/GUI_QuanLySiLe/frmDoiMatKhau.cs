using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using BLL_QuanLySiLe; 
using DTO_QuanLySiLe;
using UTIL_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmDoiMatKhau : Form
    {
        private BUSNhanVien busNhanVien = new BUSNhanVien();
        private string _generatedOTP;
        private DateTime _otpExpirationTime;
        private NhanVien _foundUser;

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        public string MaNhanVien
        {
            get { return txtEmail.Text; }
            set { txtEmail.Text = value; }
        }

        private void txtMatKhauCu_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtMatKhauMoi_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtXacNhanMatKhau_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string matKhauMoi = txtMatKhauMoi.Text.Trim();
            string xacNhanMatKhau = txtXacNhanMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhanMatKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới và xác nhận mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_foundUser == null) // Đảm bảo đã có thông tin người dùng được tìm thấy
            {
                MessageBox.Show("Có lỗi xảy ra. Vui lòng thử lại từ đầu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                frmDoiMatKhau_Load(null, null); // Reset form
                return;
            }

            try
            {
                // BƯỚC CUỐI CÙNG: Cập nhật mật khẩu vào cơ sở dữ liệu
                busNhanVien.UpdateMatKhau(_foundUser.MaNhanVien, matKhauMoi); // Sử dụng MaNhanVien của user đã tìm được

                MessageBox.Show("Đổi mật khẩu thành công! Bạn có thể đăng nhập bằng mật khẩu mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Đóng form sau khi đổi mật khẩu thành công
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2GradientButton1_Click_1(object sender, EventArgs e)
        {
            this.Close(); // Đóng form khi nhấn nút (giả định là nút Cancel)

        }

        private void checkMKmoi_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhauMoi.PasswordChar = checkMKmoi.Checked ? '\0' : '*';
        }

        private void txtMatKhauMoi_TextChanged_1(object sender, EventArgs e)
        {
            txtMatKhauMoi.PasswordChar = '*';
        }

        private void txtXacNhanMatKhau_TextChanged_1(object sender, EventArgs e)
        {
            txtXacNhanMatKhau.PasswordChar = '*';
        }

        private void checkXacNhanMK_CheckedChanged(object sender, EventArgs e)
        {
            txtXacNhanMatKhau.PasswordChar = checkMKmoi.Checked ? '\0' : '*';
        }

        private void frmDoiMatKhau_Load(object sender, EventArgs e)
        {
            txtOTP.Visible = false;
            btnXacNhanOTP.Visible = false;
            grbMKMoi.Visible = false;
            btnLogin.Visible = false;

            // Đảm bảo các trường nhập Email, Mã NV, Tên NV (nếu có) được bật
            txtEmail.Enabled = true;
            // txtMaNV.Enabled = true; // Nếu bạn có trường này
            // txtTenNV.Enabled = true; // Nếu bạn có trường này
            btnXacNhanEmail.Enabled = true;

            // Reset các trường nhập liệu
            txtEmail.Text = "";
            txtOTP.Text = "";
            txtMatKhauMoi.Text = "";
            txtXacNhanMatKhau.Text = "";
        }

        private void btnXacNhanEmail_Click(object sender, EventArgs e)
        {
            string emailNhap = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(emailNhap)) // Thêm kiểm tra cho Mã NV, Tên NV nếu có
            {
                MessageBox.Show("Vui lòng nhập Email xác nhận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _foundUser = busNhanVien.GetNhanVienByEmail(emailNhap);

                if (_foundUser == null)
                {
                    MessageBox.Show("Email không tồn tại trong hệ thống hoặc thông tin không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // BƯỚC 2: Tạo và gửi mã OTP
                _generatedOTP = EmailService.GenerateOTP(); // Hàm tạo OTP của bạn
                _otpExpirationTime = DateTime.Now.AddMinutes(5); // OTP có hiệu lực trong 5 phút

                bool guiThanhCong = EmailService.SendOtpEmail(_foundUser.Email, _generatedOTP); // Gửi OTP đến email của _foundUser

                if (guiThanhCong)
                {
                    MessageBox.Show("Mã OTP đã được gửi đến Email của bạn. Vui lòng kiểm tra hộp thư!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtEmail.Enabled = false;
                    btnXacNhanEmail.Enabled = false;


                    // Hiển thị phần nhập OTP
                    txtOTP.Visible = true;
                    btnXacNhanOTP.Enabled = true;
                    btnXacNhanOTP.Visible = true;
                    txtOTP.Focus(); 
                }
                else
                {
                    MessageBox.Show("Không thể gửi mã OTP. Vui lòng kiểm tra kết nối internet hoặc thông tin Email.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi OTP: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhanOTP_Click(object sender, EventArgs e)
        {
            string maOTP = txtOTP.Text.Trim();

            if (string.IsNullOrEmpty(maOTP))
            {
                MessageBox.Show("Vui lòng nhập mã OTP!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_foundUser == null) // Đảm bảo đã có thông tin người dùng từ bước trước
            {
                MessageBox.Show("Vui lòng gửi OTP trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra thời gian hết hạn của OTP
            if (DateTime.Now > _otpExpirationTime)
            {
                MessageBox.Show("Mã OTP đã hết hạn. Vui lòng gửi lại OTP mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                // Reset lại trạng thái để người dùng có thể gửi lại OTP
                frmDoiMatKhau_Load(null, null); // Gọi lại hàm Load để reset form
                return;
            }

            // So sánh OTP đã nhập với OTP đã tạo
            if (maOTP != _generatedOTP)
            {
                MessageBox.Show("Mã OTP không đúng. Vui lòng kiểm tra lại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Mã OTP chính xác! Bây giờ bạn có thể nhập mật khẩu mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


            // Hiển thị phần nhập mật khẩu mới và nút đổi mật khẩu
            grbMKMoi.Visible = true;
            txtMatKhauMoi.Enabled = true;
            txtXacNhanMatKhau.Enabled = true;
            btnLogin.Visible = true; // Hoặc grpChucNang.Visible = true;
            txtMatKhauMoi.Focus(); // Đặt con trỏ vào ô mật khẩu mới
        }


    }
}