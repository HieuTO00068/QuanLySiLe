using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO_QuanLySiLe; // Đảm bảo bạn có DTO_QuanLySiLe để sử dụng SanPham
using System.IO; // Cần cho File.Exists
using System.Globalization; // Cần cho CultureInfo

namespace GUI_QuanLySiLe
{
    public partial class ucProduct : UserControl
    {
        public ucProduct()
        {
            InitializeComponent();

            // Đảm bảo sự kiện click trên UserControl được kích hoạt
            this.Click += UcProduct_Click_Internal;

            // Gán sự kiện click cho TẤT CẢ CÁC CONTROL CON bên trong ucProduct
            AttachClickHandlers(this);
        }

        private void UcProduct_Click_Internal(object? sender, EventArgs e)
        {
            onSelect?.Invoke(this, e);
        }

        public event EventHandler onSelect = null;

        private SanPham _productData;
        public SanPham ProductData
        {
            get { return _productData; }
            set
            {
                _productData = value;
                if (_productData != null)
                {
                    PName = _productData.TenSanPham;

                    // CHỈ LẤY GIÁ LẺ VÀ CONVERT ĐỊNH DẠNG
                    PPrice = ConvertPrice(_productData.GiaLe);

                    PStockQuantity = _productData.SoLuongTon.ToString();

                    if (!string.IsNullOrEmpty(_productData.HinhAnh) && File.Exists(_productData.HinhAnh))
                    {
                        try
                        {
                            PImage = Image.FromFile(_productData.HinhAnh);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Lỗi tải ảnh cho sản phẩm {_productData.MaSanPham}: {ex.Message}");
                            PImage = null;
                        }
                    }
                    else
                    {
                        PImage = null;
                    }
                }
                else
                {
                    PName = "Sản phẩm không xác định";
                    PPrice = "0 VNĐ";
                    PStockQuantity = "0";
                    PImage = null;
                }
            }
        }

        // ***** PHƯƠNG THỨC MỚI: CHUYỂN ĐỔI ĐỊNH DẠNG GIÁ TIỀN *****
        private string ConvertPrice(decimal price)
        {
            string formattedPrice;
            if (price >= 1000000000) // 1 tỷ trở lên
            {
                formattedPrice = (price / 1000000000).ToString("0.#") + " Tỷ VNĐ";
            }
            else if (price >= 1000000) // 1 triệu đến dưới 1 tỷ
            {
                formattedPrice = (price / 1000000).ToString("0.#") + " M VNĐ";
            }
            else if (price >= 10000) // 10 nghìn đến dưới 1 triệu
            {
                formattedPrice = (price / 1000).ToString("0.#") + " K VNĐ";
            }
            else
            {
                // Dưới 10 nghìn, hiển thị bình thường
                formattedPrice = price.ToString("N0", new CultureInfo("vi-VN")) + " VNĐ";
            }
            return formattedPrice;
        }

        private void AttachClickHandlers(Control control)
        {
            if (control != this)
            {
                control.Click += (sender, e) => this.InvokeOnClick(this, EventArgs.Empty);
            }
            foreach (Control childControl in control.Controls)
            {
                AttachClickHandlers(childControl);
            }
        }

        public string PStockQuantity
        {
            get { return lblStock.Text; }
            set { lblStock.Text = "Tồn: " + value; }
        }

        public int ProductQuantity { get; set; }

        public string ProductId
        {
            get { return _productData?.MaSanPham; }
        }

        public string PName
        {
            get { return lblName.Text; }
            set { lblName.Text = value; }
        }

        public string PPrice
        {
            get { return lblProductPrice.Text; }
            set { lblProductPrice.Text = value; }
        }

        public Image PImage
        {
            get { return txtImage.Image; }
            set { txtImage.Image = value; }
        }

        private void txtImage_Click(object sender, EventArgs e)
        {
            onSelect?.Invoke(this, e);
        }
    }
}