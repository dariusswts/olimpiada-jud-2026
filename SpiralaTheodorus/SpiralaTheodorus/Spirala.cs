using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpiralaTheodorus
{
    public partial class Spirala : Form
    {
        public Spirala(string email)
        {
            InitializeComponent();
            lblEmail.Text = email;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
