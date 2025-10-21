namespace GUI_QuanLySiLe
{
    public partial class frmWELCOME : Form
    {
        public frmWELCOME()
        {
            InitializeComponent();
            pbWelcome.Style = ProgressBarStyle.Marquee;
            pbWelcome.MarqueeAnimationSpeed = 30;
            Task.Delay(3000).ContinueWith(t =>
            {
                this.Invoke(new Action(() =>
                {
                    pbWelcome.Style = ProgressBarStyle.Blocks;
                    pbWelcome.MarqueeAnimationSpeed = 0;
                    this.Hide();
                    frmLOGIN loginForm = new frmLOGIN();
                    loginForm.ShowDialog();
                    this.Close();
                }));
            });
        }

        private void frmWELCOME_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // Prevent the form from closing
            }
        }
    }
}
