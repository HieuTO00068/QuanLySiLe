using BLL_QuanLySiLe;
using BUS_QuanLySiLe;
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

namespace GUI_QuanLySiLe
{
    public partial class frmThongKeChiNhanh : Form
    {
        private ScaleControls scaleControls = new ScaleControls();
        public frmThongKeChiNhanh()
        {
            InitializeComponent();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            string chiNhanh = cboChiNhanh.SelectedValue.ToString();
            DateTime bd = dtpTuNgay.Value.Date;
            DateTime kt = dtpDenNgay.Value.Date;

            BUSThongKe busThongKe = new BUSThongKe();
            List<ThongKeTheoChiNhanh> result = busThongKe.GetThongKeChiNhanh(bd, kt, chiNhanh);
            dgvThongKe.DataSource = result;

            // --- Đoạn code cập nhật biểu đồ ---
            gunaChartThongKeTheoChiNhanh.Datasets.Clear();

            // Tạo một dataset mới cho biểu đồ
            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = "Tổng Tiền";

            // --- Bổ sung đoạn code này để thêm dữ liệu vào biểu đồ ---
            foreach (var item in result)
            {
                // Chuyển đổi TongTien từ string sang double trước khi thêm
                if (double.TryParse(item.TongTien, out double tongTien))
                {
                    dataset.DataPoints.Add(item.TenKho, tongTien);
                }
            }
            // -----------------------------------------------------

            // Thêm dataset vào biểu đồ
            gunaChartThongKeTheoChiNhanh.Datasets.Add(dataset);

            // Cập nhật biểu đồ
            gunaChartThongKeTheoChiNhanh.Update();
        }

        private void frmThongKeChiNhanh_Load(object sender, EventArgs e)
        {
            DateTime firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            dtpTuNgay.Value = firstDayOfMonth;
            LoadChiNhanh();
            btnThongKe_Click(sender, e);
            scaleControls.RegisterControls(this);

            dgvThongKe.Columns["MaKho"].HeaderText = "Mã Chi Nhánh";
            dgvThongKe.Columns["TenKho"].HeaderText = "Tên Chi Nhánh";
            dgvThongKe.Columns["SoLuongPhieu"].HeaderText = "Số Lượng Phiếu";
            dgvThongKe.Columns["TongTien"].HeaderText = "Tổng Tiền";
            dgvThongKe.Columns["DaThanhToan"].HeaderText = "Đã Thanh Toán";
            dgvThongKe.Columns["SanPham"].HeaderText = "Sản Phẩm";
            dgvThongKe.Columns["NgayBan"].HeaderText = "Ngày Bán";
            dgvThongKe.Columns["SoLuong"].HeaderText = "Số Lượng Bán";
        }

        private void LoadChiNhanh()
        {
            try
            {
                BUSKhoHang busKhoHang = new BUSKhoHang();
                List<KhoHang> dsKho = busKhoHang.GetAllKhoHang();

                // Thêm tùy chọn "Tất Cả" vào đầu danh sách
                dsKho.Insert(0, new KhoHang() { MaKho = string.Empty, TenKho = "--Tất Cả--" });

                // Gán nguồn dữ liệu cho ComboBox
                cboChiNhanh.DataSource = dsKho;
                cboChiNhanh.ValueMember = "MaKho";
                cboChiNhanh.DisplayMember = "TenKho";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách chi nhánh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmThongKeChiNhanh_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}
