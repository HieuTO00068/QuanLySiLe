namespace GUI_QuanLySiLe
{
    partial class ucProduct
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucProduct));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2ShadowPanel1 = new Guna.UI2.WinForms.Guna2ShadowPanel();
            lblStock = new Label();
            lblProductPrice = new Label();
            guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            lblName = new Label();
            txtImage = new Guna.UI2.WinForms.Guna2PictureBox();
            guna2ShadowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtImage).BeginInit();
            SuspendLayout();
            // 
            // guna2ShadowPanel1
            // 
            guna2ShadowPanel1.BackColor = Color.Transparent;
            guna2ShadowPanel1.Controls.Add(lblStock);
            guna2ShadowPanel1.Controls.Add(lblProductPrice);
            guna2ShadowPanel1.Controls.Add(guna2Separator1);
            guna2ShadowPanel1.Controls.Add(lblName);
            guna2ShadowPanel1.Controls.Add(txtImage);
            guna2ShadowPanel1.FillColor = Color.WhiteSmoke;
            guna2ShadowPanel1.Location = new Point(3, 3);
            guna2ShadowPanel1.Name = "guna2ShadowPanel1";
            guna2ShadowPanel1.ShadowColor = Color.FromArgb(100, 100, 100);
            guna2ShadowPanel1.ShadowDepth = 40;
            guna2ShadowPanel1.ShadowShift = 4;
            guna2ShadowPanel1.Size = new Size(210, 326);
            guna2ShadowPanel1.TabIndex = 0;
            // 
            // lblStock
            // 
            lblStock.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStock.ForeColor = Color.FromArgb(80, 80, 80);
            lblStock.Location = new Point(10, 279);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(190, 27);
            lblStock.TabIndex = 4;
            lblStock.Text = "Tồn kho: 0";
            lblStock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProductPrice
            // 
            lblProductPrice.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblProductPrice.ForeColor = Color.FromArgb(200, 0, 0);
            lblProductPrice.Location = new Point(10, 200);
            lblProductPrice.Name = "lblProductPrice";
            lblProductPrice.Size = new Size(190, 66);
            lblProductPrice.TabIndex = 3;
            lblProductPrice.Text = "0 VNĐ";
            lblProductPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // guna2Separator1
            // 
            guna2Separator1.FillColor = Color.Gainsboro;
            guna2Separator1.Location = new Point(10, 160);
            guna2Separator1.Name = "guna2Separator1";
            guna2Separator1.Size = new Size(190, 3);
            guna2Separator1.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.FromArgb(30, 30, 30);
            lblName.Location = new Point(10, 165);
            lblName.Name = "lblName";
            lblName.Size = new Size(190, 35);
            lblName.TabIndex = 1;
            lblName.Text = "Tên Sản Phẩm";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtImage
            // 
            txtImage.BorderRadius = 8;
            txtImage.CustomizableEdges = customizableEdges1;
            txtImage.Image = (Image)resources.GetObject("txtImage.Image");
            txtImage.ImageRotate = 0F;
            txtImage.Location = new Point(30, 10);
            txtImage.Name = "txtImage";
            txtImage.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtImage.Size = new Size(150, 140);
            txtImage.SizeMode = PictureBoxSizeMode.Zoom;
            txtImage.TabIndex = 0;
            txtImage.TabStop = false;
            txtImage.UseTransparentBackground = true;
            // 
            // ucProduct
            // 
            AutoScaleMode = AutoScaleMode.None;
            Controls.Add(guna2ShadowPanel1);
            Name = "ucProduct";
            Size = new Size(216, 334);
            guna2ShadowPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txtImage).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ShadowPanel guna2ShadowPanel1;
        private Guna.UI2.WinForms.Guna2PictureBox txtImage;
        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblProductPrice;
        private System.Windows.Forms.Label lblStock;
    }
}
