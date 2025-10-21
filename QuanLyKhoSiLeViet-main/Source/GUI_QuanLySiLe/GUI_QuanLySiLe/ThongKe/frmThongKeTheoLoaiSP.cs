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
    public partial class frmThongKeTheoLoaiSP : Form
    {
        private ScaleControls scaleControls = new ScaleControls();
        public frmThongKeTheoLoaiSP()
        {
            InitializeComponent();
        }

        private void frmThongKeTheoLoaiSP_Load(object sender, EventArgs e)
        {
            DateTime firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            dtpTuNgay.Value = firstDayOfMonth;
            LoadLoaiSP();
            btnThongKe_Click(sender, e);
            scaleControls.RegisterControls(this);

            dgvThongKe.Columns["MaLoaiSP"].HeaderText = "Mã Loại Sản Phẩm";
            dgvThongKe.Columns["TenLoai"].HeaderText = "Tên Loại Sản Phẩm";
            dgvThongKe.Columns["SanPham"].HeaderText = "Sản Phẩm";
            dgvThongKe.Columns["NgayBan"].HeaderText = "Ngày Bán";
            dgvThongKe.Columns["SoLuong"].HeaderText = "Số Lượng Bán";
            dgvThongKe.Columns["SoLuongPhieu"].HeaderText = "Số Lượng Phiếu";
            dgvThongKe.Columns["TongTien"].HeaderText = "Tổng Tiền";
            dgvThongKe.Columns["DaThanhToan"].HeaderText = "Đã Thanh Toán";
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            // Bổ sung xử lý lỗi null cho SelectedValue
            string loaiSP = cboLoaiSanPham.SelectedValue?.ToString() ?? string.Empty;
            DateTime bd = dtpTuNgay.Value.Date;
            DateTime kt = dtpDenNgay.Value.Date;

            BUSThongKe busThongKe = new BUSThongKe();
            List<ThongKeTheoLoaiSP> result = busThongKe.GetThongKeLoaiSP(bd, kt, loaiSP);
            dgvThongKe.DataSource = result;

            // --- Bắt đầu đoạn code cho GunaChart ---
            gunaChartThongKeTheoLoaiSanPham.Datasets.Clear();

            // Tạo một dataset mới cho biểu đồ
            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = "Tổng Tiền";

            // Thêm dữ liệu từ danh sách kết quả vào dataset
            foreach (var item in result)
            {

                if (double.TryParse(item.TongTien, out double tongTienValue))
                {
                    dataset.DataPoints.Add(item.TenLoai, tongTienValue);
                }
            }

            // Thêm dataset vào biểu đồ
            gunaChartThongKeTheoLoaiSanPham.Datasets.Add(dataset);

            // Cập nhật biểu đồ để hiển thị dữ liệu mới
            gunaChartThongKeTheoLoaiSanPham.Update();
            // --- Kết thúc đoạn code cho GunaChart ---
        }

        private void LoadLoaiSP()
        {
            try
            {
                BUSLoaiSanPham busLoaiSP = new BUSLoaiSanPham();
                List<LoaiSanPham> dsLoaiSP = busLoaiSP.GetAllLoaiSanPham();
                // Thêm tùy chọn "Tất Cả" vào đầu danh sách
                dsLoaiSP.Insert(0, new LoaiSanPham() { MaLoaiSP = string.Empty, TenLoai = "--Tất Cả--" });
                cboLoaiSanPham.DataSource = dsLoaiSP;
                cboLoaiSanPham.DisplayMember = "TenLoai";
                cboLoaiSanPham.ValueMember = "MaLoaiSP";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải loại sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmThongKeTheoLoaiSP_Resize(object sender, EventArgs e)
        {
            scaleControls.ScaleAllControls(this);
        }
    }
}
