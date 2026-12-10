using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cs_VXGITJ
{
    public partial class UCBerlesek : UserControl
    {
        Models.TakaritoContext context = new Models.TakaritoContext();
        public UCBerlesek()
        {
            InitializeComponent();
        }

        private void UCBerlesek_Load(object sender, EventArgs e)
        {
            eszkozBindingSource.DataSource = context.Eszkoz.ToList();
            lakoBindingSource.DataSource = context.Lako.ToList();
            berlesBindingSource.DataSource = context.Berles.ToList();

        }

        private void buttonmentes_Click(object sender, EventArgs e)
        {
            context.SaveChanges();
            MessageBox.Show("Sikeres mentés!");
            berlesBindingSource.DataSource = context.Berles.ToList();
        }

        private void buttonuj_Click(object sender, EventArgs e)
        {
            ujberles f = new ujberles();
            if (f.ShowDialog() == DialogResult.OK)
            {
                context.Berles.Add(f.UjBerles);
                context.SaveChanges();
                MessageBox.Show("Sikeres mentés!");
                berlesBindingSource.DataSource = context.Berles.ToList();
            }
        }

        private void buttontorles_Click(object sender, EventArgs e)
        {
            if (berlesBindingSource.Current == null) return;

            if (MessageBox.Show("Biztosan törlöd a kijelölt kölcsönzést?", "Törlés", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                context.Berles.Remove(berlesBindingSource.Current as Models.Berles);
                context.SaveChanges();
                berlesBindingSource.DataSource = context.Berles.ToList();
            }
        }
    }
}
