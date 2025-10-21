using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace GUI_QuanLySiLe
{
    public static class imageUtil
    {
        // Chuyển đổi hình ảnh sang mảng byte[]
        public static byte[] ImageToByteArray(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, img.RawFormat);
                return ms.ToArray();
            }
        }

        // Chuyển đổi mảng byte[] sang hình ảnh
        public static Image ByteArrayToImage(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }

        // Lưu hình ảnh vào thư mục
        public static string SaveImage(Image img, string folderPath)
        {
            try
            {
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                string filePath = Path.Combine(folderPath, Guid.NewGuid().ToString() + ".jpg");

                // Tạo một bản sao của hình ảnh để tránh lỗi GDI+
                using (Bitmap bmp = new Bitmap(img))
                {
                    bmp.Save(filePath, ImageFormat.Jpeg);
                }

                return filePath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lưu hình ảnh: {ex.Message}", ex);
            }
        }

        public static string SaveEmployeeAvatar(Image img, string employeeEmail)
        {
            try
            {
                string avatarFolder = Path.Combine(Application.StartupPath, "EmployeeAvatars");
                if (!Directory.Exists(avatarFolder))
                {
                    Directory.CreateDirectory(avatarFolder);
                }

                string safeFileName = SanitizeFileName(employeeEmail) + ".jpg";

                string filePath = Path.Combine(avatarFolder, safeFileName);

                // Kiểm tra và xóa file cũ nếu tồn tại (để cập nhật ảnh mới)
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                img.Save(filePath, ImageFormat.Jpeg);
                return filePath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Lỗi khi lưu ảnh đại diện nhân viên: {ex.Message}", ex);
            }
        }

        public static string SanitizeFileName(string input)
        {
            string invalidChars = System.Text.RegularExpressions.Regex.Escape(new string(System.IO.Path.GetInvalidFileNameChars()));
            string invalidRegStr = string.Format(@"([{0}]*\.+$)|([{0}]+)", invalidChars);
            string cleaned = System.Text.RegularExpressions.Regex.Replace(input, invalidRegStr, "_");
            cleaned = cleaned.Replace("@", "_at_").Replace(".", "_dot_");
            return cleaned;
        }

        // Phương thức SelectImageForPictureBox (có sẵn trong code của bạn)
        public static bool SelectImageForPictureBox(PictureBox pictureBox, out string selectedPath)
        {
            selectedPath = string.Empty;
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                    openFileDialog.Title = "Chọn hình ảnh sản phẩm";
                    openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        selectedPath = openFileDialog.FileName;
                        // Tải ảnh thông qua LoadImage để đảm bảo không bị khóa file
                        pictureBox.Image = LoadImage(selectedPath);
                        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn hình ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Phương thức LoadImage (có sẵn trong code của bạn)
        public static Image LoadImage(string imagePath)
        {
            try
            {
                if (File.Exists(imagePath))
                {
                    // Tải ảnh vào MemoryStream để giải phóng file gốc ngay lập tức
                    using (var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    using (var ms = new MemoryStream())
                    {
                        fs.CopyTo(ms);
                        // Tạo một bản sao của ảnh từ MemoryStream
                        // Điều này cực kỳ quan trọng để đảm bảo MemoryStream có thể đóng lại
                        return Image.FromStream(ms);
                    }
                }
                // Trả về ảnh mặc định nếu file không tồn tại
                return Properties.Resources.user_update;
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi nhưng vẫn trả về ảnh mặc định để UI không bị trống
                MessageBox.Show($"Lỗi khi tải hình ảnh: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return Properties.Resources.default_image;
            }
        }
    }
}