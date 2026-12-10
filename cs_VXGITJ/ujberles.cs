using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace cs_VXGITJ
{
    public partial class ujberles : Form
    {
        Models.TakaritoContext context = new Models.TakaritoContext();
        public Models.Berles UjBerles { get; set; }
        public ujberles()
        {
            InitializeComponent();
        }

        private void ujberles_Load(object sender, EventArgs e)
        {
            lakoBindingSource.DataSource = context.Lako.ToList();
            eszkozBindingSource.DataSource = context.Eszkoz.ToList();
            buttonyes.Enabled = false;
        }

        private void buttonyes_Click(object sender, EventArgs e)
        {
            UjBerles = new Models.Berles();
            UjBerles.LakoId = (int)comboBox1.SelectedValue;
            UjBerles.EszkozId = (int)comboBox2.SelectedValue;
            UjBerles.KiadasDatum = DateOnly.FromDateTime(dateTimePicker1.Value);
            UjBerles.Napok = (int)numericUpDown1.Value;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

            buttonyes.Enabled = true;
        }

        private void numericUpDown1_ValueChanged_1(object sender, EventArgs e)
        {
            buttonyes.Enabled = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
