namespace cs_VXGITJ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Biztosan ki akar lépni?", "Kilépés", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
        private void megjelenites(UserControl uc)
        {
            paneljobb.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            paneljobb.Controls.Add(uc);
        }

        private void buttonberles_Click(object sender, EventArgs e)
        {
            megjelenites(new UCBerlesek());
        }

        private void buttonlakok_Click(object sender, EventArgs e)
        {
            megjelenites(new UCLakok());
        }

        private void buttonstat_Click(object sender, EventArgs e)
        {
            megjelenites(new UCStatisztika());
        }
    }
}
