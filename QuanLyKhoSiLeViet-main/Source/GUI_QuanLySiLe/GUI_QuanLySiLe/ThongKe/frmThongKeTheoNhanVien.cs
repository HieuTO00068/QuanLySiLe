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

namespace GUI_QuanLySiLe
{
    public partial class frmThongKeTheoNhanVien : Form
    {
        private ScaleControls scaleControls = new ScaleControls();
        public frmThongKeTheoNhanVien()
        {
            InitializeComponent();
        }

        private void frmThongKeTheoNhanVien_Load(object sender, EventArgs e)
        {
            DateTime firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            dtpTuNgay.Value = firstDayOfMonth;
            LoadNhanVien();
            btnThongKe_Click(sender, e);
            scaleControls.RegisterControls(this);

            dgvThongKe.Columns["MaNhanVien"].HeaderText = "Mã Nhân Viên";
            dgvThongKe.Columns["HoTen"].HeaderText = "Họ Tên";
            dgvThongKe.Columns["SoLuongPhieu"].HeaderText = "Số Lượng Phiếu";
            dgvThongKe.Columns["TongTien"].HeaderText = "Tổng Tiền";
            dgvThongKe.Columns["DaThanhToan"].HeaderText = "Đã Thanh Toán";
            dgvThongKe.Columns["SanPham"].HeaderText = "Sản Phẩm";
            dgvThongKe.Columns["NgayBan"].HeaderText = "Ngày Bán";
            dgvThongKe.Columns["SoLuong"].HeaderText = "Số Lượng Bán";
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            // Ensure SelectedValue is not null before converting to string
            string nhanVien = cboNhanVien.SelectedValue?.ToString() ?? string.Empty;
            DateTime bd = dtpTuNgay.Value.Date;
            DateTime kt = dtpDenNgay.Value.Date;

            BUSThongKe busThongKe = new BUSThongKe();
            List<ThongKeTheoNhanVien> result = busThongKe.GetThongKeNhanVien(bd, kt, nhanVien);
            dgvThongKe.DataSource = result;

            // --- Start of GunaChart code ---
            // Clear any existing data from the chart
            gunaChartThongKeTheoNhanVien.Datasets.Clear();

            // Create a new bar dataset
            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = "Tổng Tiền";

            // Loop through the results and add data points to the dataset
            foreach (var item in result)
            {
                // Try to parse the TongTien string to a double.
                // This is a safe way to handle the conversion.
                if (double.TryParse(item.TongTien, out double tongTienValue))
                {
                    dataset.DataPoints.Add(item.HoTen, tongTienValue);
                }
            }

            // Add the new dataset to the chart
            gunaChartThongKeTheoNhanVien.Datasets.Add(dataset);

            // Update the chart to display the new data
            gunaChartThongKeTheoNhanVien.Update();
            // --- End of GunaChart code ---
        }

        private void LoadNhanVien()
        {
            try
            {
                BUSNhanVien busNhanVien = new BUSNhanVien();
                List<NhanVien> dsNhanVien = busNhanVien.GetNhanVien();
                // Thêm tùy chọn "Tất Cả" vào đầu danh sách
                dsNhanVien.Insert(0, new NhanVien() { MaNhanVien = string.Empty, HoTen = "--Tất Cả--" });
                cboNhanVien.DataSource = dsNhanVien;
                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNhanVien";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách nhân viên: " + ex.Message);
            }
        }

        private void frmThongKeTheoNhanVien_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}
