using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace UTIL_QuanLySiLe
{
    public class EmailService
    {
        private const string SenderEmail = "cuongdqtb01697@gmail.com";
        private const string SenderPassword = "bfca kctu zsdn aqyd"; 


        public static string GenerateOTP()
        {
            // Tạo một số ngẫu nhiên 6 chữ số
            Random rnd = new Random();
            int otp = rnd.Next(100000, 999999);
            return otp.ToString();
        }

        public static bool SendOtpEmail(string recipientEmail, string otpCode)
        {
            try
            {
                using (SmtpClient client = new SmtpClient("smtp.gmail.com", 587))
                {
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(SenderEmail, SenderPassword);
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(SenderEmail, "Hệ thống Quản lý Nhân sự");
                        mail.To.Add(recipientEmail);
                        mail.Subject = "Yêu cầu đặt lại mật khẩu của bạn - Mã OTP xác minh [Tên Hệ thống]"; // Thêm tên hệ thống vào tiêu đề

                        // Nội dung email chuyên nghiệp hơn bằng HTML
                        mail.Body = $@"
    <!DOCTYPE html>
    <html>
    <head>
        <meta charset='utf-8'>
        <style>
            body {{
                font-family: Arial, sans-serif;
                line-height: 1.6;
                color: #333;
            }}
            .container {{
                width: 100%;
                max-width: 600px;
                margin: 0 auto;
                padding: 20px;
                border: 1px solid #ddd;
                border-radius: 8px;
                background-color: #f9f9f9;
            }}
            .header {{
                text-align: center;
                padding-bottom: 20px;
                border-bottom: 1px solid #eee;
            }}
            .header img {{
                max-width: 150px; /* Điều chỉnh kích thước logo */
                height: auto;
            }}
            .content {{
                padding: 20px 0;
            }}
            .otp-code {{
                display: block;
                width: fit-content;
                margin: 20px auto;
                padding: 10px 20px;
                background-color: #007bff; /* Màu xanh dương cho mã OTP */
                color: #ffffff;
                font-size: 24px;
                font-weight: bold;
                text-align: center;
                border-radius: 5px;
                letter-spacing: 2px;
            }}
            .footer {{
                text-align: center;
                padding-top: 20px;
                border-top: 1px solid #eee;
                font-size: 12px;
                color: #777;
            }}
            .important {{
                font-weight: bold;
                color: #dc3545; /* Màu đỏ cho cảnh báo quan trọng */
            }}
        </style>
    </head>
    <body>
        <div class='container'>
            <div class='header'>
                <h1>Hệ thống Quản lý Nhân sự</h1>
            </div>
            <div class='content'>
                <p>Kính gửi quý khách hàng,</p>
                <p>Chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.</p>
                <p>Để hoàn tất quá trình này, vui lòng sử dụng mã xác minh (OTP) sau:</p>
                <div class='otp-code'>{otpCode}</div>
                <p><span class='important'>Lưu ý:</span> Mã này chỉ có hiệu lực trong vài phút. Vui lòng không chia sẻ mã này với bất kỳ ai.</p>
                <p>Nếu bạn không yêu cầu đặt lại mật khẩu, vui lòng bỏ qua email này.</p>
                <p>Trân trọng,</p>
                <p>Đội ngũ Hệ thống Quản lý Nhân sự</p>
            </div>
            <div class='footer'>
                <p>&copy; {DateTime.Now.Year} [Tên Công ty của bạn]. All rights reserved.</p>
                <p>[Địa chỉ Công ty, Số điện thoại hỗ trợ]</p>
            </div>
        </div>
    </body>
    </html>";
                        mail.IsBodyHtml = true; // Cho phép định dạng HTML trong nội dung email

                        client.Send(mail);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi gửi email: " + ex.Message);
                return false;
            }
        }
    }
}

