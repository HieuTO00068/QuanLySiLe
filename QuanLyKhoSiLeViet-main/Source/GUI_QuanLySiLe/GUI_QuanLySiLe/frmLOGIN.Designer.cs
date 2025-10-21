namespace GUI_QuanLySiLe
{
    partial class frmLOGIN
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLOGIN));
            panel1 = new Panel();
            linklblDoiMK = new LinkLabel();
            btnExit = new Guna.UI2.WinForms.Guna2GradientButton();
            btnLogin = new Guna.UI2.WinForms.Guna2GradientButton();
            label1 = new Label();
            checkPassword = new Guna.UI2.WinForms.Guna2ToggleSwitch();
            txtPassWord = new Guna.UI2.WinForms.Guna2TextBox();
            txtLogin = new Guna.UI2.WinForms.Guna2TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(linklblDoiMK);
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(checkPassword);
            panel1.Controls.Add(txtPassWord);
            panel1.Controls.Add(txtLogin);
            panel1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            panel1.Location = new Point(868, 266);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(941, 994);
            panel1.TabIndex = 0;
            // 
            // linklblDoiMK
            // 
            linklblDoiMK.AutoSize = true;
            linklblDoiMK.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            linklblDoiMK.Location = new Point(64, 484);
            linklblDoiMK.Name = "linklblDoiMK";
            linklblDoiMK.Size = new Size(165, 32);
            linklblDoiMK.TabIndex = 6;
            linklblDoiMK.TabStop = true;
            linklblDoiMK.Text = "Đổi Mật Khẩu";
            linklblDoiMK.LinkClicked += linklblDoiMK_LinkClicked;
            // 
            // btnExit
            // 
            btnExit.Animated = true;
            btnExit.AutoRoundedCorners = true;
            btnExit.BorderRadius = 44;
            btnExit.CustomizableEdges = customizableEdges1;
            btnExit.DisabledState.BorderColor = Color.DarkGray;
            btnExit.DisabledState.CustomBorderColor = Color.DarkGray;
            btnExit.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnExit.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            btnExit.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnExit.FillColor = Color.FromArgb(255, 94, 98);
            btnExit.FillColor2 = Color.FromArgb(255, 149, 128);
            btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(501, 599);
            btnExit.Margin = new Padding(4, 5, 4, 5);
            btnExit.Name = "btnExit";
            btnExit.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnExit.Size = new Size(400, 90);
            btnExit.TabIndex = 5;
            btnExit.Text = "Thoát";
            btnExit.Click += btnExit_Click;
            // 
            // btnLogin
            // 
            btnLogin.Animated = true;
            btnLogin.AutoRoundedCorners = true;
            btnLogin.BorderRadius = 44;
            btnLogin.CustomizableEdges = customizableEdges3;
            btnLogin.DisabledState.BorderColor = Color.DarkGray;
            btnLogin.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogin.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogin.DisabledState.FillColor2 = Color.FromArgb(169, 169, 169);
            btnLogin.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogin.FillColor = Color.FromArgb(58, 123, 213);
            btnLogin.FillColor2 = Color.FromArgb(58, 96, 115);
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(64, 599);
            btnLogin.Margin = new Padding(4, 5, 4, 5);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnLogin.Size = new Size(400, 90);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập";
            btnLogin.Click += btnLogin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.Gold;
            label1.Location = new Point(672, 484);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(165, 25);
            label1.TabIndex = 3;
            label1.Text = "Hiển thị mật khẩu";
            // 
            // checkPassword
            // 
            checkPassword.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            checkPassword.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            checkPassword.CheckedState.InnerBorderColor = Color.White;
            checkPassword.CheckedState.InnerColor = Color.White;
            checkPassword.Cursor = Cursors.Hand;
            checkPassword.CustomizableEdges = customizableEdges5;
            checkPassword.Location = new Point(832, 476);
            checkPassword.Margin = new Padding(4, 5, 4, 5);
            checkPassword.Name = "checkPassword";
            checkPassword.ShadowDecoration.CustomizableEdges = customizableEdges6;
            checkPassword.Size = new Size(69, 36);
            checkPassword.TabIndex = 2;
            checkPassword.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            checkPassword.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            checkPassword.UncheckedState.InnerBorderColor = Color.White;
            checkPassword.UncheckedState.InnerColor = Color.White;
            checkPassword.CheckedChanged += checkPassword_CheckedChanged;
            // 
            // txtPassWord
            // 
            txtPassWord.BorderRadius = 8;
            txtPassWord.CustomizableEdges = customizableEdges7;
            txtPassWord.DefaultText = "";
            txtPassWord.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtPassWord.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtPassWord.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtPassWord.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtPassWord.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtPassWord.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtPassWord.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtPassWord.IconLeft = Properties.Resources._lock;
            txtPassWord.Location = new Point(64, 359);
            txtPassWord.Margin = new Padding(4, 6, 4, 6);
            txtPassWord.Name = "txtPassWord";
            txtPassWord.PasswordChar = '\0';
            txtPassWord.PlaceholderText = "Mật khẩu";
            txtPassWord.SelectedText = "";
            txtPassWord.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtPassWord.Size = new Size(838, 109);
            txtPassWord.TabIndex = 1;
            txtPassWord.TextChanged += txtPassWord_TextChanged;
            // 
            // txtLogin
            // 
            txtLogin.BorderRadius = 8;
            txtLogin.CustomizableEdges = customizableEdges9;
            txtLogin.DefaultText = "";
            txtLogin.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtLogin.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtLogin.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtLogin.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtLogin.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtLogin.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtLogin.IconLeft = Properties.Resources.user;
            txtLogin.Location = new Point(64, 175);
            txtLogin.Margin = new Padding(4, 6, 4, 6);
            txtLogin.Name = "txtLogin";
            txtLogin.PasswordChar = '\0';
            txtLogin.PlaceholderText = "Tên đăng nhập";
            txtLogin.SelectedText = "";
            txtLogin.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtLogin.Size = new Size(838, 109);
            txtLogin.TabIndex = 0;
            // 
            // frmLOGIN
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.LOGIN_2;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(2021, 1319);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmLOGIN";
            Text = "LOGIN";
            Load += frmLOGIN_Load;
            Resize += frmLOGIN_Resize;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Guna.UI2.WinForms.Guna2TextBox txtLogin;
        private Label label1;
        private Guna.UI2.WinForms.Guna2ToggleSwitch checkPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtPassWord;
        private Guna.UI2.WinForms.Guna2GradientButton btnLogin;
        private Guna.UI2.WinForms.Guna2GradientButton btnExit;
        private LinkLabel linklblDoiMK;
    }
}