using BLL_QuanLySiLe;
using DTO_QuanLySiLe;
using GUI_PolyCafe;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UTIL_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmQLDonHang : Form
    {
        private ScaleControls scaleControls = new ScaleControls();
        private BUSKhachHang _buskhachHang = new BUSKhachHang();
        private BUSDonHang _busDonHang = new BUSDonHang();
        private BUSChuongTrinhKhuyenMai _busChuongTrinhKhuyenMai = new BUSChuongTrinhKhuyenMai();
        private BUSNhanVien _busNhanVien = new BUSNhanVien();
        private BUSKhoHang _busKhoHang = new BUSKhoHang();
        List<DonHang> dsDonHang = new List<DonHang>(); // Danh sách đơn hàng đã tải
        private DonHang selectedDonHang;

        public frmQLDonHang()
        {
            InitializeComponent(); // Giả định phương thức này khởi tạo các thành phần UI
        }

        private void LoadDSDonHang()
        {
            try
            {
                // Lấy tất cả dữ liệu từ các bảng liên quan
                dsDonHang = _busDonHang.GetAllDonHang(); // Lưu danh sách gốc vào biến
                List<KhachHang> dsKhachHang = _buskhachHang.GetKhachHang();
                List<ChuongTrinhKhuyenMai> dsKhuyenMai = _busChuongTrinhKhuyenMai.GetAllChuongTrinhKhuyenMai();
                List<NhanVien> dsNhanVien = _busNhanVien.GetNhanVien();
                List<KhoHang> dsKho = _busKhoHang.GetAllKhoHang();

                if (dsDonHang != null && dsDonHang.Count > 0)
                {
                    // Sử dụng LINQ để nối dữ liệu và tạo đối tượng ẩn danh để hiển thị
                    var dsDHienThi = dsDonHang.Select(dh => new
                    {
                        dh.MaDonHang,
                        TenKhachHang = dsKhachHang.FirstOrDefault(kh => kh.MaKhachHang == dh.MaKhachHang)?.TenKhachHang ?? "Không tìm thấy",
                        TenKhuyenMai = dsKhuyenMai.FirstOrDefault(km => km.MaKhuyenMai == dh.MaKhuyenMai)?.TenChuongTrinh ?? "Không có",
                        TenNhanVien = dsNhanVien.FirstOrDefault(nv => nv.MaNhanVien == dh.MaNhanVien)?.HoTen ?? "Không tìm thấy",
                        TenKho = dsKho.FirstOrDefault(kho => kho.MaKho == dh.MaKho)?.TenKho ?? "Không tìm thấy",
                        dh.NgayTao,
                        TrangThai = dh.TrangThai ? "Đã Thanh Toán" : "Chưa Thanh Toán",
                        dh.TongTien,
                        // Thêm cột ẩn để lưu trữ trạng thái gốc
                        TrangThaiGoc = dh.TrangThai
                    }).ToList();

                    dgvDonHang.DataSource = dsDHienThi;

                    // ... (phần code cập nhật HeaderText giữ nguyên) ...
                    dgvDonHang.Columns["MaDonHang"].HeaderText = "Mã Đơn Hàng";
                    dgvDonHang.Columns["TenKhachHang"].HeaderText = "Tên Khách Hàng";
                    dgvDonHang.Columns["TenKhuyenMai"].HeaderText = "Tên Khuyến Mãi";
                    dgvDonHang.Columns["TenNhanVien"].HeaderText = "Tên Nhân Viên";
                    dgvDonHang.Columns["TenKho"].HeaderText = "Tên Kho";
                    dgvDonHang.Columns["NgayTao"].HeaderText = "Ngày Tạo";
                    dgvDonHang.Columns["TrangThai"].HeaderText = "Trạng Thái";
                    dgvDonHang.Columns["TongTien"].HeaderText = "Tổng Tiền";
                    // Ẩn cột trạng thái gốc
                    dgvDonHang.Columns["TrangThaiGoc"].Visible = false;
                }
                else
                {
                    dgvDonHang.DataSource = null;
                    MessageBox.Show("Không có đơn hàng nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TimKiem()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                {
                    List<DonHang> ketQua = _busDonHang.Search(keyword);
                    if (ketQua.Count > 0)
                    {
                        dgvDonHang.DataSource = ketQua;
                        // Cập nhật HeaderText lại sau khi thay đổi DataSource
                        LoadDSDonHang(); // Gọi lại để đảm bảo HeaderText được đặt đúng
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy đơn hàng nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDSDonHang();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadDSDonHang();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadDSDonHang();
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Tạo một đối tượng DonHang rỗng (hoặc với các giá trị mặc định ban đầu)
                DonHang newDonHang = new DonHang();

                // Sinh mã đơn hàng mới tại đây (hoặc trong BUS)
                newDonHang.MaDonHang = _busDonHang.GenerateMaDonHang(); // Giả sử bạn có hàm này trong BUS_DonHang

                // Gán các giá trị mặc định cho đơn hàng mới
                newDonHang.NgayTao = DateTime.Now;
                newDonHang.TongTien = 0; // Khi mới tạo, tổng tiền thường là 0
                newDonHang.TrangThai = false; // Mặc định đơn hàng mới là chưa hoàn thành/chưa thanh toán

                // Lấy mã nhân viên đang đăng nhập (nếu có)
                // Giả sử bạn có một lớp AuthUtil hoặc biến NhanVienLoggedIn toàn cục
                if (AuthUtil.user != null)
                {
                    newDonHang.MaNhanVien = AuthUtil.user.MaNhanVien;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thông tin nhân viên đăng nhập. Vui lòng đăng nhập lại.", "Lỗi Tạo Đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Mở frmThemDonHang để người dùng nhập các thông tin còn lại
                // Truyền đối tượng newDonHang này vào constructor của frmThemDonHang
                frmThemDonHang themDonHangForm = new frmThemDonHang(newDonHang);

                // Hiển thị frmThemDonHang dưới dạng Dialog
                if (themDonHangForm.ShowDialog() == DialogResult.OK)
                {
                    // 3. Nếu người dùng nhấn OK trên frmThemDonHang, lấy dữ liệu đã nhập/cập nhật
                    DonHang donHangToInsert = themDonHangForm.DonHangResult;

                    // **Kiểm tra dữ liệu cần thiết trước khi Insert**
                    // (Các kiểm tra này cũng có trong frmThemDonHang, nhưng nên có một lớp bảo vệ ở đây)
                    if (string.IsNullOrEmpty(donHangToInsert.MaKhachHang) ||
                        string.IsNullOrEmpty(donHangToInsert.MaKho) ||
                        string.IsNullOrEmpty(donHangToInsert.MaNhanVien))
                    {
                        MessageBox.Show("Thông tin đơn hàng chưa đầy đủ (Khách hàng, Kho, Nhân viên). Không thể thêm đơn hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 4. Gọi hàm InsertDH() từ BUS để lưu đơn hàng vào Database
                    string insertResult = _busDonHang.InsertDH(donHangToInsert);

                    if (string.IsNullOrEmpty(insertResult)) // Nếu chuỗi rỗng thì không có lỗi
                    {
                        MessageBox.Show("Đơn hàng mới đã được thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDSDonHang();

                    }
                    else
                    {
                        MessageBox.Show($"Lỗi khi thêm đơn hàng mới vào cơ sở dữ liệu: {insertResult}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Người dùng đã nhấn Cancel hoặc đóng frmThemDonHang
                    MessageBox.Show("Thao tác thêm đơn hàng mới đã bị hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Đã xảy ra lỗi hệ thống khi cố gắng thêm đơn hàng mới: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDonHang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một đơn hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maDH = dgvDonHang.CurrentRow.Cells["MaDonHang"].Value?.ToString();
                if (string.IsNullOrEmpty(maDH))
                {
                    MessageBox.Show("Mã đơn hàng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa đơn hàng {maDH}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    string result = _busDonHang.DeleteDH(maDH);
                    if (string.IsNullOrEmpty(result))
                    {
                        LoadDSDonHang();
                        MessageBox.Show("Xóa đơn hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(result, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }

        private void frmQLDonHang_Load(object sender, EventArgs e)
        {
            LoadDSDonHang();
            scaleControls.RegisterControls(this);
        }

        private void dgvDonHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Kiểm tra xem người dùng có double click vào một hàng hợp lệ không
                if (e.RowIndex < 0 || e.RowIndex >= dgvDonHang.RowCount || dgvDonHang.Rows[e.RowIndex].Cells.Count == 0)
                {
                    return;
                }

                // Lấy đối tượng đơn hàng đầy đủ từ danh sách gốc
                // Lưu ý: DataSource là đối tượng ẩn danh, nên không thể cast trực tiếp về DonHang
                string maDH = dgvDonHang.Rows[e.RowIndex].Cells["MaDonHang"].Value?.ToString();

                if (string.IsNullOrEmpty(maDH))
                {
                    MessageBox.Show("Mã đơn hàng không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Lấy đối tượng DonHang gốc từ danh sách đã load
                DonHang dh = dsDonHang.FirstOrDefault(d => d.MaDonHang == maDH);

                if (dh == null)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu đơn hàng gốc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Mở form sửa
                using (frmSuaDonHang suaDonHang = new frmSuaDonHang(dh))
                {
                    DialogResult result = suaDonHang.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        LoadDSDonHang(); // Tải lại dữ liệu sau khi sửa thành công
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        // Người dùng hủy sửa, không cần làm gì
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form sửa đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThemChiTiet_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDonHang.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một đơn hàng từ danh sách để thêm chi tiết.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Lấy MaDonHang từ dòng hiện tại. Đây là cách lấy dữ liệu an toàn hơn
                string maDonHangToPass = dgvDonHang.CurrentRow.Cells["MaDonHang"].Value?.ToString();

                if (string.IsNullOrEmpty(maDonHangToPass))
                {
                    MessageBox.Show("Không thể lấy mã đơn hàng từ dòng đã chọn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Bây giờ, sử dụng MaDonHang để lấy đối tượng DonHang đầy đủ từ database
                DonHang selectedDonHang = _busDonHang.GetById(maDonHangToPass);

                if (selectedDonHang == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin đơn hàng trong cơ sở dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                KhachHang khachHang = _buskhachHang.GetKhachHangById(selectedDonHang.MaKhachHang);
                DonHang donHang = _busDonHang.GetById(selectedDonHang.MaDonHang);

                // --- SỬA ĐỔI TẠI ĐÂY ĐỂ XỬ LÝ MAKHUYENMAI NULL HOẶC RỖNG ---
                ChuongTrinhKhuyenMai khuyenMai = null; // Khởi tạo là null
                if (!string.IsNullOrEmpty(selectedDonHang.MaKhuyenMai)) // Chỉ gọi GetById nếu có mã khuyến mãi
                {
                    khuyenMai = _busChuongTrinhKhuyenMai.GetById(selectedDonHang.MaKhuyenMai);
                }
                // --- KẾT THÚC SỬA ĐỔI ---

                if (khachHang == null || donHang == null) // Bỏ kiểm tra khuyenMai == null ở đây
                {
                    MessageBox.Show("Không thể lấy thông tin khách hàng hoặc đơn hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Truyền đối tượng khuyenMai (có thể là null) vào formChiTiet
                frmChiTietDonHang formChiTiet = new frmChiTietDonHang(maDonHangToPass, khachHang, donHang, khuyenMai);

                DialogResult result = formChiTiet.ShowDialog();
                if (result == DialogResult.OK)
                {
                    MessageBox.Show("Chi tiết đơn hàng đã được cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDSDonHang();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDSDonHang();
        }

        private void frmQLDonHang_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
