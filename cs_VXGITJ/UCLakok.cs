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
    public partial class UCLakok : UserControl
    {
        Models.TakaritoContext context = new Models.TakaritoContext();
        public UCLakok()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var szurt = from x in context.Lako
                        where x.Nev.Contains(textBox1.Text)
                        select x;
            lakoBindingSource.DataSource = szurt.ToList();
        }

        private void UCLakok_Load(object sender, EventArgs e)
        {
            lakoBindingSource.DataSource = context.Lako.ToList();
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (lakoBindingSource.Current == null) return;
            lakoadataiform f = new lakoadataiform((Models.Lako)lakoBindingSource.Current);
            f.ShowDialog();
        }
    }
}
