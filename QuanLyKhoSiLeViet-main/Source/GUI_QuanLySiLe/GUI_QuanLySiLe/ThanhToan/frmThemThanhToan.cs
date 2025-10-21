using BLL_QuanLySiLe;
using DTO_QuanLySiLe;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_QuanLySiLe
{
    public partial class frmThemThanhToan : Form
    {
        private BUSThanhToan _busThanhToan = new BUSThanhToan();
        private BUSDonHang _busDonHang = new BUSDonHang();
        public frmThemThanhToan()
        {
            InitializeComponent();
        }

        private void LoadInfo()
        {
            try
            {
                txtMaThanhToan.Text = _busThanhToan.GenerateMaThanhToan(); 
                txtMaThanhToan.Enabled = false; 
                cboDonHang.SelectedIndex = -1; 
                txtSoTienThanhToan.Text = "0"; 
                txtPhuongThucThanhToan.Clear();
                txtGhiChu.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin mặc định cho form thêm mới: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDonHang()
        {
            try
            {
                List<DonHang> dsDonHang = _busDonHang.GetAllDonHang();
                if (dsDonHang != null && dsDonHang.Count > 0)
                {
                    cboDonHang.DataSource = dsDonHang;
                    cboDonHang.DisplayMember = "MaDonHang";
                    cboDonHang.ValueMember = "MaDonHang";
                }
                else
                {
                    MessageBox.Show("Không có đơn hàng nào để chọn! Vui lòng thêm đơn hàng trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cboDonHang.Enabled = false; // Vô hiệu hóa ComboBox nếu không có dữ liệu
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmThemThanhToan_Load(object sender, EventArgs e)
        {
            try
            {
                // LUÔN ĐỔ DỮ LIỆU CHO COMBOBOX TRƯỚC
                LoadDonHang();
                // Sau đó mới tải thông tin mặc định cho form thêm mới
                LoadInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form Thêm Thanh Toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra tính hợp lệ của dữ liệu đầu vào từ người dùng
            if (cboDonHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Mã đơn hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDonHang.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPhuongThucThanhToan.Text))
            {
                MessageBox.Show("Vui lòng nhập Phương thức thanh toán.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhuongThucThanhToan.Focus();
                return;
            }
            decimal soTienThanhToan;
            if (!decimal.TryParse(txtSoTienThanhToan.Text.Trim(), out soTienThanhToan) || soTienThanhToan <= 0)
            {
                MessageBox.Show("Số tiền thanh toán không hợp lệ. Vui lòng nhập một số dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoTienThanhToan.Focus();
                return;
            }

            try
            {
                // 2. Tạo đối tượng DTO ThanhToan từ dữ liệu form
                ThanhToan newThanhToan = new ThanhToan
                {
                    MaThanhToan = _busThanhToan.GenerateMaThanhToan(),
                    MaDonHang = cboDonHang.SelectedValue.ToString(),
                    PhuongThucThanhToan = txtPhuongThucThanhToan.Text.Trim(),
                    SoTienThanhToan = soTienThanhToan,
                    NgayThanhToan = dtpNgayThanhToan.Value,
                    GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                    TrangThai = radHoatDong.Checked
                };

                // 3. Gọi hàm InsertThanhToan của BLL và kiểm tra kết quả
                // Hàm này sẽ trả về chuỗi rỗng nếu thành công, hoặc chuỗi lỗi nếu thất bại.
                string result = _busThanhToan.InsertThanhToan(newThanhToan);

                if (string.IsNullOrEmpty(result)) // result rỗng tức là thành công
                {
                    MessageBox.Show("Thêm thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; // RẤT QUAN TRỌNG: Đặt DialogResult để form cha biết thao tác thành công.
                    this.Close(); // Đóng form thêm mới
                }
                else // result không rỗng, có nghĩa là có lỗi
                {
                    MessageBox.Show(result, "Lỗi Thêm Thanh Toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Bắt bất kỳ lỗi không mong muốn nào xảy ra trong quá trình này
                MessageBox.Show("Đã xảy ra lỗi hệ thống khi thêm thanh toán: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearControls()
        {
            // Xóa trắng các control và generate mã mới cho lần thêm tiếp theo
            txtMaThanhToan.Text = _busThanhToan.GenerateMaThanhToan(); // Tạo mã mới sau khi thêm thành công
            cboDonHang.SelectedIndex = -1;
            txtPhuongThucThanhToan.Clear();
            txtSoTienThanhToan.Text = "0";
            txtGhiChu.Clear();
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }



        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
