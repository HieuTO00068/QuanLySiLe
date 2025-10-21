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
using DAL_QuanLySiLe;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using DTO_QuanLySiLe;
using GUI_PolyCafe;
using Microsoft.Data.SqlClient;
using UTIL_QuanLySiLe;

namespace GUI_QuanLySiLe
{
    public partial class frmBanHang : Form
    {
        private BUSLoaiSanPham _busLoaiSanPham = new BUSLoaiSanPham();
        private BUSSanPham _busSanPham = new BUSSanPham();
        private BUSKhachHang _busKhachHang = new BUSKhachHang();
        private BUSDonHang _busDonHang = new BUSDonHang();
        private BUSChiTietDonHang _busChiTietDonHang = new BUSChiTietDonHang();
        private ScaleControls ScaleControl = new ScaleControls();
        private NhanVien NhanVien = AuthUtil.user; 
        private KhachHang khachHang = new KhachHang();
        private KhoHang khoHang = new KhoHang();

        private List<ChiTietDonHang> _currentOrderDetails = new List<ChiTietDonHang>();
        private string _currentMaDonHang = string.Empty;

        public frmBanHang()
        {
            InitializeComponent();

            ConfigureOrderGrid();

        }

        private void frmBanHang_Load(object sender, EventArgs e)
        {
            ScaleControl.RegisterControls(this);
            ThemLoaiSanPhamButtons(); // Tải và hiển thị các nút loại sản phẩm
            PanelSanPham.Controls.Clear(); // Xóa tất cả các ucProduct hiện có trong PanelSanPham
            LoadSanPham(); // Tải và hiển thị tất cả sản phẩm đang kinh doanh (để có thể lọc bằng Visible)

            UpdateOrderGrid(); // Cập nhật giỏ hàng lần đầu (rỗng)
        }

        private void ThemLoaiSanPhamButtons()
        {
            List<LoaiSanPham> lstLoaiSP = _busLoaiSanPham.GetAllLoaiSanPham();

            // Xóa tất cả các control hiện có trong SanPhamPanel trước khi thêm mới
            if (SanPhamPanel != null)
            {
                SanPhamPanel.Controls.Clear();
            }
            else
            {
                // Xử lý trường hợp SanPhamPanel chưa được khởi tạo (nếu không dùng Designer)
                MessageBox.Show("SanPhamPanel chưa được khởi tạo.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Thêm nút "Tất cả sản phẩm" đầu tiên
            Guna.UI2.WinForms.Guna2Button allBtn = new Guna.UI2.WinForms.Guna2Button();
            allBtn.FillColor = Color.FromArgb(192, 0, 0); // Màu nền
            allBtn.Size = new Size(340, 80);
            allBtn.Font = new System.Drawing.Font("Baloo 2", 13F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            allBtn.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            allBtn.BorderRadius = 10;
            allBtn.Text = "Tất cả sản phẩm";
            allBtn.Tag = "ALL"; // Gán Tag là "ALL" cho nút này để phân biệt
            allBtn.HoverState.FillColor = Color.FromArgb(255, 128, 0); // Màu khi hover
            allBtn.Click += new EventHandler(LoaiSanPhamButton_Click); // Gán sự kiện click
            SanPhamPanel.Controls.Add(allBtn);


            if (lstLoaiSP != null && lstLoaiSP.Count > 0)
            {
                foreach (LoaiSanPham loaiSP in lstLoaiSP)
                {
                    Guna.UI2.WinForms.Guna2Button b = new Guna.UI2.WinForms.Guna2Button();
                    b.FillColor = Color.FromArgb(192, 0, 0);
                    b.Size = new Size(340, 80);
                    b.Font = new System.Drawing.Font("Baloo 2", 13F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
                    b.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
                    b.BorderRadius = 10;
                    b.Text = loaiSP.TenLoai;
                    b.Tag = loaiSP.MaLoaiSP; // Gán Mã Loại SP vào Tag của nút
                    b.HoverState.FillColor = Color.FromArgb(255, 128, 0);

                    // Gán sự kiện click cho nút loại sản phẩm
                    b.Click += new EventHandler(LoaiSanPhamButton_Click);

                    SanPhamPanel.Controls.Add(b);
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy loại sản phẩm nào để hiển thị.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadSanPham()
        {
            if (PanelSanPham != null)
            {
                PanelSanPham.Controls.Clear();
            }
            else
            {
                MessageBox.Show("PanelSanPham chưa được khởi tạo.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Gọi phương thức ThemSanPhamButtons để tạo và thêm ucProduct cho TẤT CẢ sản phẩm
            // ThemSanPhamButtons sẽ lấy dữ liệu từ BUS và thêm vào PanelSanPham
            ThemSanPhamButtons(); //

            // Kiểm tra lại sau khi ThemSanPhamButtons đã chạy xem có sản phẩm nào được load không
            if (!PanelSanPham.Controls.OfType<ucProduct>().Any())
            {
                // Hiển thị một thông báo nếu không có sản phẩm nào
                Label lblNoProducts = new Label();
                lblNoProducts.Text = "Không có sản phẩm nào để hiển thị.";
                lblNoProducts.AutoSize = true;
                lblNoProducts.Location = new Point(10, 10);
                PanelSanPham.Controls.Add(lblNoProducts);
            }
        }

        private void ThemSanPhamButtons() // Hoặc tên phương thức tương tự mà bạn dùng để load sản phẩm
        {
            PanelSanPham.Controls.Clear(); //

            // Lấy danh sách sản phẩm từ BUS (Giả sử GetAll trả về List<SanPham>)
            List<SanPham> listSanPham = _busSanPham.GetAll(1); // Lấy sản phẩm đang hoạt động (trạng thái 1)

            if (listSanPham != null && listSanPham.Any()) //
            {
                foreach (SanPham sp in listSanPham) //
                {
                    ucProduct uc = new ucProduct(); //
                    uc.ProductData = sp; // Gán dữ liệu SanPham vào thuộc tính ProductData của ucProduct

                    // Gán handler cho sự kiện click của ucProduct
                    uc.Click += UcProduct_onSelect; //

                    PanelSanPham.Controls.Add(uc); //
                }
            }
        }
        private void LoaiSanPhamButton_Click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button clickedButton = sender as Guna.UI2.WinForms.Guna2Button;
            if (clickedButton != null)
            {
                string selectedCategoryTag = clickedButton.Tag?.ToString(); // Lấy Mã Loại SP từ Tag của nút

                if (string.IsNullOrEmpty(selectedCategoryTag))
                {
                    // Xử lý trường hợp Tag rỗng hoặc null, mặc dù đã được gán
                    return;
                }

                // Lặp qua tất cả các ucProduct hiện có trong PanelSanPham
                if (PanelSanPham != null)
                {
                    foreach (var item in PanelSanPham.Controls)
                    {
                        if (item is ucProduct pro) // Kiểm tra và ép kiểu an toàn
                        {
                            if (selectedCategoryTag == "ALL") // Nếu nút "Tất cả sản phẩm" được click
                            {
                                pro.Visible = true; // Hiển thị tất cả sản phẩm
                            }
                            else
                            {
                                // Kiểm tra MaLoaiSP của sản phẩm với Tag của nút
                                // Đảm bảo ProductData và MaLoaiSP không null
                                if (pro.ProductData != null &&
                                    pro.ProductData.MaLoaiSP.Equals(selectedCategoryTag, StringComparison.OrdinalIgnoreCase))
                                {
                                    pro.Visible = true; // Hiển thị sản phẩm nếu thuộc loại đã chọn
                                }
                                else
                                {
                                    pro.Visible = false; // Ẩn sản phẩm nếu không thuộc loại đã chọn
                                }
                            }
                        }
                    }
                }
            }
        }

        private void UcProduct_onSelect(object sender, EventArgs e)
        {
            // Đặt MessageBox ngay đây để kiểm tra sự kiện có được gọi không
            MessageBox.Show("Sự kiện UcProduct_onSelect đã được kích hoạt!", "Kiểm tra sự kiện", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ucProduct selectedUc = sender as ucProduct;
            if (selectedUc != null && selectedUc.ProductData != null)
            {
                SanPham selectedProduct = selectedUc.ProductData; // Đây là đối tượng SanPham đầy đủ

                // Bạn có thể đặt MessageBox khác ở đây để kiểm tra dữ liệu của sản phẩm được chọn
                // MessageBox.Show($"Sản phẩm được chọn: {selectedProduct.TenSanPham} - Tồn kho: {selectedProduct.SoLuongTon}", "Thông tin SP", MessageBoxButtons.OK, MessageBoxIcon.Information);


                var existingOrderItem = _currentOrderDetails.FirstOrDefault(
                    item => item.MaSanPham == selectedProduct.MaSanPham);

                if (existingOrderItem != null)
                {
                    // ... (Kiểm tra tồn kho và tăng SoLuong) ...
                    if (existingOrderItem.SoLuong + 1 > selectedProduct.SoLuongTon)
                    {
                        MessageBox.Show($"Sản phẩm '{selectedProduct.TenSanPham}' chỉ còn {selectedProduct.SoLuongTon} trong kho. Không thể thêm nữa.", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    existingOrderItem.SoLuong++;
                    existingOrderItem.TenSanPham = selectedProduct.TenSanPham;
                    existingOrderItem.GiaLe = selectedProduct.GiaLe;
                    existingOrderItem.GiaSi = selectedProduct.GiaSi;
                    existingOrderItem.SoLuongTon = selectedProduct.SoLuongTon;
                    existingOrderItem.DonGia = selectedProduct.GiaLe; // Hoặc giá sỉ tùy logic bán hàng
                }
                else
                {
                    // ... (Kiểm tra tồn kho khi thêm mới) ...
                    if (selectedProduct.SoLuongTon == 0)
                    {
                        MessageBox.Show($"Sản phẩm '{selectedProduct.TenSanPham}' đã hết hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    ChiTietDonHang newOrderItem = new ChiTietDonHang
                    {
                        MaSanPham = selectedProduct.MaSanPham,
                        SoLuong = 1,
                        DonGia = selectedProduct.GiaLe, // *QUYẾT ĐỊNH GIÁ BÁN Ở ĐÂY (GIÁ LẺ HAY GIÁ SỈ)*
                        GiamGia = 0,

                        // *ĐẢM BẢO CÁC DÒNG NÀY ĐƯỢC GÁN ĐÚNG*
                        TenSanPham = selectedProduct.TenSanPham,
                        GiaLe = selectedProduct.GiaLe,
                        GiaSi = selectedProduct.GiaSi,
                        SoLuongTon = selectedProduct.SoLuongTon // Lấy số lượng tồn từ SanPham
                    };
                    _currentOrderDetails.Add(newOrderItem);
                }
                UpdateOrderGrid();
            }
        }


        private void ConfigureOrderGrid()
        {
            if (dgvSanPham == null) return;

            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.Columns.Clear();

            // 1. Cột Số thứ tự (STT)
            DataGridViewTextBoxColumn sttColumn = new DataGridViewTextBoxColumn();
            sttColumn.Name = "ColSTT";
            sttColumn.HeaderText = "STT";
            sttColumn.ReadOnly = true;
            sttColumn.Width = 50; // Kích thước cố định
            sttColumn.FillWeight = 5; // Hoặc để FillWeight nhỏ
            dgvSanPham.Columns.Add(sttColumn);

            // 2. Cột Tên Sản Phẩm
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColTenSanPham",
                HeaderText = "Tên Sản Phẩm",
                DataPropertyName = "TenSanPham", // Phải khớp với tên thuộc tính trong ChiTietDonHang
                ReadOnly = true,
                FillWeight = 40 // Tăng trọng số để cột này rộng hơn
            });

            // 3. Cột Số Lượng
            // Đây là cột mà người dùng có thể chỉnh sửa số lượng
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColSoLuong",
                HeaderText = "SL",
                DataPropertyName = "SoLuong", // Phải khớp với tên thuộc tính trong ChiTietDonHang
                FillWeight = 10
            });

            // 4. Cột Đơn Giá (có thể là sỉ hoặc lẻ)
            // Cột này sẽ hiển thị DonGia (giá bán đã chọn)
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColDonGia",
                HeaderText = "Đơn Giá",
                DataPropertyName = "DonGia", // Phải khớp với tên thuộc tính trong ChiTietDonHang
                ReadOnly = true, // Người dùng không chỉnh sửa trực tiếp đơn giá
                DefaultCellStyle = { Format = "N0" }, // Định dạng số tiền
                FillWeight = 15
            });

            // 5. Cột Thành Tiền
            dgvSanPham.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ColThanhTien",
                HeaderText = "Thành Tiền",
                DataPropertyName = "ThanhTien", // Phải khớp với tên thuộc tính trong ChiTietDonHang
                ReadOnly = true,
                DefaultCellStyle = { Format = "N0" }, // Định dạng số tiền
                FillWeight = 20
            });


            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Để các cột tự động lấp đầy không gian
            dgvSanPham.AllowUserToAddRows = false;
            dgvSanPham.AllowUserToDeleteRows = false;

            // Đảm bảo các event handler này vẫn còn để xử lý chỉnh sửa số lượng
            dgvSanPham.CellValueChanged += dgvSanPham_CellValueChanged;
            dgvSanPham.CellEndEdit += dgvSanPham_CellEndEdit;

            // Event để điền số thứ tự
            dgvSanPham.RowsAdded += DgvSanPham_RowsAdded;
            dgvSanPham.RowsRemoved += DgvSanPham_RowsRemoved;
        }

        // Thêm phương thức để điền số thứ tự tự động khi hàng được thêm
        private void DgvSanPham_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            {
                dgvSanPham.Rows[i].Cells["ColSTT"].Value = i + 1;
            }
            // Cập nhật lại STT cho các hàng phía sau nếu có
            UpdateSttColumn();
        }

        // Thêm phương thức để cập nhật lại số thứ tự khi hàng bị xóa
        private void DgvSanPham_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            UpdateSttColumn();
        }

        // Hàm hỗ trợ để cập nhật lại toàn bộ cột STT
        private void UpdateSttColumn()
        {
            for (int i = 0; i < dgvSanPham.Rows.Count; i++)
            {
                dgvSanPham.Rows[i].Cells["ColSTT"].Value = i + 1;
            }
        }

        private void UpdateOrderGrid()
        {

            if (dgvSanPham != null)
            {
                dgvSanPham.DataSource = null; // Quan trọng: reset DataSource trước khi gán lại
                dgvSanPham.DataSource = _currentOrderDetails;
            }

            CalculateOrderTotals();
        }


        private void dgvSanPham_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Chỉ xử lý khi cột SoLuong thay đổi
            if (e.RowIndex >= 0 && dgvSanPham.Columns[e.ColumnIndex].Name == "ColSoLuong")
            {
                // Lấy đối tượng ChiTietDonHang tương ứng
                var item = _currentOrderDetails[e.RowIndex];
                int newQuantity;
                if (int.TryParse(dgvSanPham.Rows[e.RowIndex].Cells["ColSoLuong"].Value?.ToString(), out newQuantity))
                {
                    if (newQuantity <= 0)
                    {
                        MessageBox.Show("Số lượng phải lớn hơn 0. Nếu muốn xóa, hãy dùng nút xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dgvSanPham.Rows[e.RowIndex].Cells["ColSoLuong"].Value = item.SoLuong; // Đặt lại giá trị cũ
                        return;
                    }
                    SanPham sp = _busSanPham.GetById(item.MaSanPham);
                    if (sp != null && sp.SoLuongTon < newQuantity)
                    {
                        MessageBox.Show($"Sản phẩm '{sp.TenSanPham}' chỉ còn {sp.SoLuongTon} trong kho. Không đủ số lượng.", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dgvSanPham.Rows[e.RowIndex].Cells["ColSoLuong"].Value = item.SoLuong; // Đặt lại giá trị cũ
                        return;
                    }

                    item.SoLuong = newQuantity;
                    dgvSanPham.Rows[e.RowIndex].Cells["ColThanhTien"].Value = item.ThanhTien;
                    CalculateOrderTotals();
                }
                else
                {
                    MessageBox.Show("Số lượng không hợp lệ. Vui lòng nhập số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvSanPham.Rows[e.RowIndex].Cells["ColSoLuong"].Value = item.SoLuong;
                }
            }
        }


        private void dgvSanPham_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            dgvSanPham_CellValueChanged(sender, e);
        }

        private void CalculateOrderTotals()
        {
            decimal totalAmount = 0;
            int totalItems = 0;

            foreach (var item in _currentOrderDetails)
            {
                totalAmount += item.ThanhTien;
                totalItems += item.SoLuong;
            }

            lblTongTien.Text = totalAmount.ToString("N0") + " VNĐ";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            // Đảm bảo PanelSanPham và txtTimKiem đã được khởi tạo
            if (PanelSanPham == null || txtTimKiem == null) return;

            // Tìm Kiếm sản phẩm
            foreach (var item in PanelSanPham.Controls)
            {
                if (item is ucProduct productControl)
                {
                    // Kiểm tra xem tên sản phẩm có chứa từ khóa tìm kiếm không
                    if (productControl.PName.IndexOf(txtTimKiem.Text, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        productControl.Visible = true; // Hiển thị sản phẩm nếu tìm thấy
                    }
                    else
                    {
                        productControl.Visible = false; // Ẩn sản phẩm nếu không tìm thấy
                    }
                }
            }
        }

        private void frmBanHang_Resize(object sender, EventArgs e)
        {
            ScaleControl.ScaleAllControls(this);
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_currentOrderDetails.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống! Vui lòng chọn sản phẩm để thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal tongTien;
            string totalText = lblTongTien.Text.Replace(" VNĐ", "").Replace(".", "").Replace(",", "");
            if (!decimal.TryParse(totalText, out tongTien))
            {
                MessageBox.Show("Không thể đọc tổng tiền. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string maNhanVienDangNhap = NhanVien?.MaNhanVien;
            if (string.IsNullOrEmpty(maNhanVienDangNhap))
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên đăng nhập. Vui lòng đăng nhập lại.", "Lỗi Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult dialogResult = MessageBox.Show($"Xác nhận thanh toán tổng cộng {lblTongTien.Text}?", "Xác nhận Thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                bool thanhToanThanhCong = false;
                string maDonHangDaTao = "";

                try
                {
                    DonHang donHangInitial = new DonHang
                    {
                        NgayTao = DateTime.Now,
                        TongTien = tongTien,
                        MaNhanVien = maNhanVienDangNhap,
                        TrangThai = true
                    };

                    frmThemDonHang themDonHangForm = new frmThemDonHang(donHangInitial);

                    if (themDonHangForm.ShowDialog() == DialogResult.OK)
                    {
                        DonHang finalDonHang = themDonHangForm.DonHangResult;

                        if (string.IsNullOrEmpty(finalDonHang.MaKhachHang) ||
                            string.IsNullOrEmpty(finalDonHang.MaKho) || // Đảm bảo MaKho từ form này không null/empty
                            string.IsNullOrEmpty(finalDonHang.MaNhanVien) ||
                            string.IsNullOrEmpty(finalDonHang.MaDonHang))
                        {
                            MessageBox.Show("Thông tin đơn hàng chưa đầy đủ. Vui lòng nhập lại (Mã khách hàng, Mã kho, Mã nhân viên, Mã đơn hàng).", "Lỗi Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string insertOrderError = _busDonHang.InsertDH(finalDonHang);

                        if (!string.IsNullOrEmpty(insertOrderError))
                        {
                            MessageBox.Show($"Không thể tạo đơn hàng mới. Chi tiết: {insertOrderError}", "Lỗi Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        maDonHangDaTao = finalDonHang.MaDonHang;
                        _currentMaDonHang = maDonHangDaTao;

                        bool allDetailsSavedAndInventoryUpdated = true;
                        foreach (var item in _currentOrderDetails)
                        {
                            item.MaDonHang = maDonHangDaTao;

                            string insertDetailError = _busChiTietDonHang.InsertChiTietDonHang(item);
                            if (!string.IsNullOrEmpty(insertDetailError))
                            {
                                allDetailsSavedAndInventoryUpdated = false;
                                MessageBox.Show($"Lỗi khi lưu chi tiết sản phẩm: {item.TenSanPham}. Đơn hàng có thể không đầy đủ. Chi tiết lỗi: {insertDetailError}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break;
                            }

                            string maKhoSanPham = item.MaKho; // Lấy MaKho từ chi tiết đơn hàng (nếu có)

                            if (string.IsNullOrEmpty(maKhoSanPham))
                            {
                                maKhoSanPham = finalDonHang.MaKho;
                            }

                            if (string.IsNullOrEmpty(maKhoSanPham))
                            {
                                allDetailsSavedAndInventoryUpdated = false;
                                MessageBox.Show($"Không thể cập nhật tồn kho cho sản phẩm '{item.TenSanPham}' vì không tìm thấy mã kho hợp lệ. Vui lòng kiểm tra lại thông tin sản phẩm hoặc đơn hàng.", "Lỗi Tồn Kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                break;
                            }

                            // *** ĐÂY LÀ CHỖ CẦN THÊM LOGIC KIỂM TRA TỒN KHO TRƯỚC KHI CẬP NHẬT ***
                            // 1. Lấy số lượng tồn kho hiện tại của sản phẩm từ database
                            int currentStock = _busSanPham.GetSoLuongTon(item.MaSanPham, maKhoSanPham); // Cần có hàm GetSoLuongTon trong BUS_SanPham

                            // 2. Kiểm tra xem số lượng cần bán có đủ trong tồn kho không
                            int soLuongCanGiam = item.SoLuong; // Đây là số lượng sản phẩm khách hàng mua
                            if (currentStock < soLuongCanGiam)
                            {
                                allDetailsSavedAndInventoryUpdated = false;
                                MessageBox.Show($"Sản phẩm '{item.TenSanPham}' chỉ còn {currentStock} sản phẩm tại kho '{maKhoSanPham}'. Không đủ số lượng ({soLuongCanGiam}) để thanh toán.", "Lỗi Tồn Kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break; // Dừng vòng lặp vì không đủ tồn kho cho sản phẩm này
                            }

                            // Nếu đủ tồn kho, tiến hành cập nhật
                            int luongGiam = -soLuongCanGiam; // Số lượng giảm là số âm để trừ đi

                            string updateInventoryError = _busSanPham.UpdateSoLuongTon(item.MaSanPham, maKhoSanPham, luongGiam);
                            if (!string.IsNullOrEmpty(updateInventoryError))
                            {
                                allDetailsSavedAndInventoryUpdated = false;
                                MessageBox.Show($"Lỗi khi cập nhật tồn kho cho sản phẩm: {item.TenSanPham}. Vui lòng kiểm tra lại. Chi tiết: {updateInventoryError}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                break;
                            }
                        }

                        if (allDetailsSavedAndInventoryUpdated)
                        {
                            MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            thanhToanThanhCong = true;
                        }
                        else
                        {
                            MessageBox.Show("Có lỗi xảy ra trong quá trình lưu chi tiết đơn hàng hoặc cập nhật tồn kho. Vui lòng kiểm tra nhật ký lỗi.", "Lỗi Thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            // Rollback nếu có lỗi
                            if (!string.IsNullOrEmpty(maDonHangDaTao))
                            {
                                string deleteOrderError = _busDonHang.DeleteDH(maDonHangDaTao);
                                if (!string.IsNullOrEmpty(deleteOrderError))
                                {
                                    MessageBox.Show($"Lỗi khi rollback đơn hàng chính: {deleteOrderError}. Vui lòng kiểm tra CSDL thủ công.", "Lỗi Rollback", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Thao tác thanh toán đã bị hủy bởi người dùng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi hệ thống khi thanh toán: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    thanhToanThanhCong = false;
                    // Rollback nếu có lỗi ngoại lệ
                    if (!string.IsNullOrEmpty(maDonHangDaTao))
                    {
                        string deleteOrderError = _busDonHang.DeleteDH(maDonHangDaTao);
                        if (!string.IsNullOrEmpty(deleteOrderError))
                        {
                            MessageBox.Show($"Lỗi khi rollback đơn hàng chính: {deleteOrderError}. Vui lòng kiểm tra CSDL thủ công.", "Lỗi Rollback", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                finally
                {
                    if (thanhToanThanhCong)
                    {
                        // Sau khi thanh toán thành công, reset trạng thái form
                        btnThanhToan.Text = "Đã Thanh Toán"; // Hoặc ẩn nút này đi
                        btnThanhToan.Enabled = false; // Vô hiệu hóa nút thanh toán
                    }
                    else
                    {
                        // Nếu không thành công hoàn toàn, vẫn cho phép thử lại
                        btnThanhToan.Enabled = true;
                        btnThanhToan.Text = "Thanh Toán";
                    }
                }
            }
        }
        

        private void btnXuatHoaDon_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dữ liệu chi tiết đơn hàng hay không
            if (_currentOrderDetails == null || !_currentOrderDetails.Any())
            {
                MessageBox.Show("Không có sản phẩm nào trong giỏ hàng để tạo hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // _currentMaDonHang phải được gán giá trị sau khi bạn InsertDonHang thành công trong btnThanhToan_Click
            if (string.IsNullOrEmpty(_currentMaDonHang))
            {
                MessageBox.Show("Vui lòng hoàn tất quá trình thanh toán trước khi xuất hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy đối tượng DonHang đã được tạo (giả sử bạn đã lưu nó sau khi InsertDH thành công)
            DonHang donHangToPrint = _busDonHang.GetById(_currentMaDonHang); // Cần GetById trong BUS_DonHang
            if (donHangToPrint == null)
            {
                MessageBox.Show("Không tìm thấy thông tin đơn hàng để in hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lấy thông tin khách hàng
            KhachHang khachHangToPrint = null;
            if (!string.IsNullOrEmpty(donHangToPrint.MaKhachHang))
            {
                khachHangToPrint = _busKhachHang.GetKhachHangById(donHangToPrint.MaKhachHang); // Cần GetById trong BUS_KhachHang
            }
            if (khachHangToPrint == null)
            {
                khachHangToPrint = new KhachHang { TenKhachHang = "Khách Lẻ", DiaChi = "N/A", SoDienThoai = "N/A" };
            }


            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            saveFileDialog.Title = "Lưu Hóa Đơn PDF";
            saveFileDialog.FileName = $"HoaDon_{donHangToPrint.MaDonHang}.pdf"; // Sử dụng mã đơn hàng từ đối tượng DonHang

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                Document doc = null;
                PdfWriter writer = null;

                try
                {
                    doc = new Document(PageSize.A4);
                    writer = PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                    doc.Open();

                    string fontPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
                    if (!System.IO.File.Exists(fontPath))
                    {
                        MessageBox.Show("Không tìm thấy font Times New Roman (times.ttf). Vui lòng đảm bảo font có sẵn trên hệ thống.", "Lỗi Font", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);

                    iTextSharp.text.Font titleFont = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font normalFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.NORMAL);
                    iTextSharp.text.Font boldFont = new iTextSharp.text.Font(bf, 10, iTextSharp.text.Font.BOLD);

                    // ------------------ TIÊU ĐỀ HÓA ĐƠN ------------------
                    Paragraph title = new Paragraph("HÓA ĐƠN BÁN HÀNG", titleFont);
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    doc.Add(new Paragraph(" ", normalFont));

                    // ------------------ THÔNG TIN CỬA HÀNG / ĐƠN HÀNG ------------------
                    doc.Add(new Paragraph("Tên cửa hàng: KHO SỈ LẺ BUZZLAB", headerFont));
                    doc.Add(new Paragraph("Địa chỉ: 123 Đường ABC, Phường X, Quận Y, TP. Hồ Chí Minh", normalFont));
                    doc.Add(new Paragraph("Điện thoại: 0123 456 789", normalFont));

                    doc.Add(new Paragraph($"Mã Đơn Hàng: {donHangToPrint.MaDonHang}", normalFont));
                    doc.Add(new Paragraph($"Ngày Lập: {donHangToPrint.NgayTao:dd/MM/yyyy HH:mm:ss}", normalFont));
                    doc.Add(new Paragraph($"Khách Hàng: {khachHangToPrint.TenKhachHang} ({khachHangToPrint.MaKhachHang})", normalFont));
                    doc.Add(new Paragraph($"Địa Chỉ: {khachHangToPrint.DiaChi}", normalFont));
                    doc.Add(new Paragraph($"Điện Thoại: {khachHangToPrint.SoDienThoai}", normalFont));

                    string tenNhanVien = NhanVien != null ? NhanVien.HoTen : "Không xác định";
                    doc.Add(new Paragraph($"Nhân Viên: {tenNhanVien}", normalFont));


                    doc.Add(new Paragraph("----------------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph("CHI TIẾT ĐƠN HÀNG:", headerFont));
                    doc.Add(new Paragraph("----------------------------------------------------------------------------------------------------", normalFont));

                    PdfPTable table = new PdfPTable(6);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 1.5f, 3f, 1f, 1.5f, 1.5f, 1.5f });

                    table.AddCell(new PdfPCell(new Phrase("Mã SP", boldFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Tên Sản Phẩm", boldFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("SL", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Đơn Giá", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Giảm Giá", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase("Thành Tiền", boldFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });

                    foreach (var ct in _currentOrderDetails)
                    {
                        SanPham sp = _busSanPham.GetById(ct.MaSanPham);
                        string tenSP = sp != null ? sp.TenSanPham : "Không rõ";

                        table.AddCell(new PdfPCell(new Phrase(ct.MaSanPham, normalFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase(tenSP, normalFont)) { HorizontalAlignment = Element.ALIGN_LEFT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase(ct.SoLuong.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase($"{ct.DonGia:N0}", normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase($"{ct.GiamGia:N0}", normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                        table.AddCell(new PdfPCell(new Phrase($"{ct.ThanhTien:N0}", normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                    }
                    doc.Add(table);

                    doc.Add(new Paragraph("----------------------------------------------------------------------------------------------------", normalFont));

                    // *** BẮT ĐẦU PHẦN SỬA ĐỔI: TÍNH TOÁN TRỰC TIẾP TỪ _currentOrderDetails ***
                    int totalQuantity = _currentOrderDetails.Sum(item => item.SoLuong);
                    decimal totalAmountBeforeDiscount = (decimal)_currentOrderDetails.Sum(item => item.SoLuong * item.DonGia);
                    decimal totalDiscountAmount = (decimal)_currentOrderDetails.Sum(item => item.GiamGia); // Giả sử GiamGia là tổng số tiền giảm cho từng chi tiết

                    doc.Add(new Paragraph($"Tổng Số Lượng SP: {totalQuantity}", normalFont));
                    doc.Add(new Paragraph($"Tổng Tiền Hàng (Trước KM): {totalAmountBeforeDiscount:N0} VNĐ", normalFont));
                    doc.Add(new Paragraph($"Tổng Tiền Giảm: {totalDiscountAmount:N0} VNĐ", normalFont));
                    // *** KẾT THÚC PHẦN SỬA ĐỔI ***

                    doc.Add(new Paragraph($"Mã Khuyến Mãi: {donHangToPrint.MaKhuyenMai ?? "Không có"}", normalFont));
                    doc.Add(new Paragraph("----------------------------------------------------------------------------------------------------", normalFont));
                    doc.Add(new Paragraph($"TỔNG THANH TOÁN: {lblTongTien.Text}", boldFont)); // Vẫn lấy từ lblTongTien nếu nó đã được tính toán chính xác
                    doc.Add(new Paragraph("============================================================================================", normalFont));
                    doc.Add(new Paragraph("Cảm ơn quý khách và hẹn gặp lại!", normalFont));

                    // ------------------ CHỮ KÝ ------------------
                    doc.Add(new Paragraph("\n\n"));
                    Paragraph signatureDate = new Paragraph("Biên Hòa, " + DateTime.Now.Day + " tháng " + DateTime.Now.Month + " năm " + DateTime.Now.Year, normalFont);
                    signatureDate.Alignment = Element.ALIGN_RIGHT;
                    doc.Add(signatureDate);

                    Paragraph signatureTitle = new Paragraph("Nhân viên thu ngân", boldFont);
                    signatureTitle.Alignment = Element.ALIGN_RIGHT;
                    signatureTitle.SpacingAfter = 50f;
                    doc.Add(signatureTitle);

                    Paragraph signatureName = new Paragraph("____________________", normalFont);
                    signatureName.Alignment = Element.ALIGN_RIGHT;
                    doc.Add(signatureName);
                    Paragraph signatureNote = new Paragraph("(Ký và ghi rõ họ tên)", normalFont);
                    signatureNote.Alignment = Element.ALIGN_RIGHT;
                    doc.Add(signatureNote);


                    MessageBox.Show($"Hóa đơn đã được tạo thành công tại: {filePath}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tạo hóa đơn PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (doc != null && doc.IsOpen())
                    {
                        doc.Close();
                    }
                    if (writer != null)
                    {
                        writer.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Thao tác xuất hóa đơn đã bị hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.SelectedRows.Count > 0)
            {
                DialogResult confirm = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm đã chọn khỏi giỏ hàng?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    // Lấy danh sách các sản phẩm cần xóa (từ dưới lên để tránh lỗi index khi xóa)
                    List<ChiTietDonHang> itemsToRemove = new List<ChiTietDonHang>();
                    foreach (DataGridViewRow row in dgvSanPham.SelectedRows)
                    {
                        // Đảm bảo row.DataBoundItem không null và đúng kiểu
                        if (row.DataBoundItem is ChiTietDonHang item)
                        {
                            itemsToRemove.Add(item);
                        }
                    }

                    foreach (var item in itemsToRemove)
                    {
                        _currentOrderDetails.Remove(item);
                    }

                    UpdateOrderGrid(); // Cập nhật DataGridView
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Bạn có muốn tạo một đơn hàng mới và xóa tất cả sản phẩm hiện tại khỏi giỏ hàng không?", "Xác nhận làm mới", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                ResetOrder();
                MessageBox.Show("Đơn hàng đã được làm mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Phương thức hỗ trợ để reset trạng thái đơn hàng
        private void ResetOrder()
        {
            _currentOrderDetails.Clear(); // Xóa tất cả sản phẩm trong giỏ hàng
            UpdateOrderGrid();           // Cập nhật lại DataGridView (sẽ hiển thị trống)
            _currentMaDonHang = string.Empty; // Xóa mã đơn hàng cũ
            lblTongTien.Text = "0 VNĐ"; // Reset tổng tiền
            btnThanhToan.Text = "Thanh Toán"; // Reset text nút thanh toán
            btnThanhToan.Enabled = true; // Bật lại nút thanh toán
        }
    }
}
