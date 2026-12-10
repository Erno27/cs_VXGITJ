using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
    public partial class UCStatisztika : UserControl
    {
        Models.TakaritoContext context = new Models.TakaritoContext();
        public UCStatisztika()
        {
            InitializeComponent();
        }

        private void UCStatisztika_Load(object sender, EventArgs e)
        {
            var legaktivabb = (from x in context.Lako
                               orderby x.Berles.Count() descending
                               select x).FirstOrDefault();

            var legnepszerubb = (from x in context.Eszkoz
                                 orderby x.Berles.Count() descending
                                 select x).FirstOrDefault();

            var kintlevok = (from x in context.Berles
                             where x.VisszahozasAllapot == null
                             select x).Count();

            label1.Text = "Legaktívabb lakó: " + legaktivabb.Nev;
            label2.Text = "Legnépszerűbb eszköz: " + legnepszerubb.Nev;
            label3.Text = "Most kint lévő eszközök: " + kintlevok;
        }
    }
}
