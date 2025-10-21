using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GUI_PolyCafe
{
    public class ScaleControls
    {
        private Dictionary<Control, Rectangle> originalBounds = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> originalFontSizes = new Dictionary<Control, float>();
        private Size originalFormSize;

        public void RegisterControls(Control parent)
        {
            originalBounds.Clear(); // Clear old data if called again
            originalFontSizes.Clear(); // Clear old data if called again
            originalFormSize = parent.Size;
            SaveControlBounds(parent);
        }

        private void SaveControlBounds(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                // Only store if control hasn't been registered to avoid issues if called multiple times
                if (!originalBounds.ContainsKey(ctrl))
                {
                    originalBounds[ctrl] = ctrl.Bounds;
                    originalFontSizes[ctrl] = ctrl.Font.Size;
                }

                if (ctrl.HasChildren)
                {
                    SaveControlBounds(ctrl);
                }
            }
        }

        public void ScaleAllControls(Control parent)
        {
            // Avoid division by zero or calculation if original size is not set
            if (originalFormSize.Width == 0 || originalFormSize.Height == 0) return;

            // Calculate scaling ratios based on current Form size
            float xRatio = (float)parent.Width / originalFormSize.Width;
            float yRatio = (float)parent.Height / originalFormSize.Height;

            parent.SuspendLayout();
            try
            {
                ApplyScaling(parent, xRatio, yRatio);
            }
            finally
            {
                // Resume layout and force redraw
                parent.ResumeLayout(true);
            }
        }

        private void ApplyScaling(Control parent, float xRatio, float yRatio)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (originalBounds.ContainsKey(ctrl))
                {
                    Rectangle original = originalBounds[ctrl];

                    // Áp dụng co giãn cho vị trí và kích thước
                    ctrl.SetBounds(
                        (int)(original.Left * xRatio),
                        (int)(original.Top * yRatio),
                        (int)(original.Width * xRatio),
                        (int)(original.Height * yRatio)
                    );

                    // Áp dụng co giãn cho kích thước font
                    if (originalFontSizes.ContainsKey(ctrl))
                    {
                        // Sử dụng tỷ lệ nhỏ nhất cho kích thước font để ngăn nó trở nên quá lớn hoặc quá nhỏ
                        float newFontSize = originalFontSizes[ctrl] * Math.Min(xRatio, yRatio);

                        // Giới hạn kích thước font trong một phạm vi hợp lý (ví dụ: 6pt đến 20pt)
                        newFontSize = Math.Max(6f, Math.Min(newFontSize, 20f));

                        // Chỉ tạo đối tượng Font mới nếu kích thước thay đổi đáng kể
                        if (Math.Abs(ctrl.Font.Size - newFontSize) > 0.1f)
                        {
                            ctrl.Font = new Font(ctrl.Font.FontFamily, newFontSize, ctrl.Font.Style);
                        }
                    }
                }

                // --- Điều chỉnh cụ thể cho DataGridView ---
                if (ctrl is DataGridView dgv) // Điều này cũng hoạt động cho Guna.UI2.WinForms.DataGridView
                {
                    // Quan trọng: Đảm bảo DataGridView không bị neo (Anchor) hoặc dock
                    // Nếu có Anchor/Dock, hành vi có thể không nhất quán với SetBounds thủ công.
                    // Tốt nhất là không sử dụng Anchor/Dock trên các control được ScaleControls xử lý.

                    // Đảm bảo các tiêu đề cột luôn hiển thị
                    dgv.ColumnHeadersVisible = true;

                    // Đặt chế độ AutoSize cho tiêu đề cột để chúng có thể tự điều chỉnh chiều cao
                    // Điều này rất quan trọng nếu chiều cao tiêu đề không được đặt rõ ràng hoặc nếu nó quá nhỏ
                    dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                    // Buộc DataGridView tính toán lại chiều cao tiêu đề của nó ngay lập tức
                    // Điều này cần thiết để lấy được dgv.ColumnHeadersHeight chính xác sau khi font thay đổi
                    dgv.RefreshEdit(); // Buộc làm mới chỉnh sửa và layout
                    dgv.Update(); // Buộc cập nhật

                    // Tính toán chiều cao tối thiểu cho DataGridView để đảm bảo có chỗ cho tiêu đề và ít nhất 1 hàng dữ liệu
                    // Sử dụng chiều cao tiêu đề đã được cập nhật
                    int minRequiredHeight = dgv.ColumnHeadersHeight + dgv.RowTemplate.Height; // Chiều cao tiêu đề + chiều cao 1 hàng

                    // Đảm bảo chiều cao của control đủ lớn để chứa minRequiredHeight
                    // Nếu chiều cao được tính toán (ctrl.Height) nhỏ hơn minRequiredHeight, sử dụng minRequiredHeight
                    if (ctrl.Height < minRequiredHeight)
                    {
                        ctrl.Height = minRequiredHeight;
                    }

                    // Đảm bảo các cột lấp đầy chiều rộng của DGV (như bạn đã định)
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

                if (ctrl.HasChildren)
                {
                    ApplyScaling(ctrl, xRatio, yRatio);
                }
            }
        }
    }
}
