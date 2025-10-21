namespace GUI_QuanLySiLe
{
    partial class frmWELCOME
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWELCOME));
            pbWelcome = new ProgressBar();
            SuspendLayout();
            // 
            // pbWelcome
            // 
            pbWelcome.Dock = DockStyle.Bottom;
            pbWelcome.Location = new Point(0, 1378);
            pbWelcome.Margin = new Padding(4, 5, 4, 5);
            pbWelcome.Name = "pbWelcome";
            pbWelcome.Size = new Size(2260, 32);
            pbWelcome.TabIndex = 0;
            // 
            // frmWELCOME
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WELCOME;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(2260, 1410);
            Controls.Add(pbWelcome);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmWELCOME";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            FormClosing += frmWELCOME_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private ProgressBar pbWelcome;
    }
}
