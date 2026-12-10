using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cs_VXGITJ
{
    public partial class lakoadataiform : Form
    {
        public lakoadataiform(Models.Lako lako)
        {
            InitializeComponent();
            label1.Text = "Név: " + lako.Nev;
            label2.Text = "E-mail: " + lako.Email;
            label3.Text = "Szoba: " + lako.Szobaszam;
            label4.Text = "Domain: " + Regex.Match(lako.Email, @"@(.+)$").Groups[1].Value;
        }

        private void lakoadataiform_Load(object sender, EventArgs e)
        {

        }
    }
}
