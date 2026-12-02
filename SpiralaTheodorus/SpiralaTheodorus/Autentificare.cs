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
    public partial class Autentificare : Form
    {
        public Autentificare()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text == "candidat2026@ojti.ro" && txtParola.Text == "1234")
            {
                Spirala f = new Spirala(txtEmail.Text);
                this.Hide();
                f.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Date de autentificare invalide!");
                txtEmail.Clear();
                txtParola.Clear();
                txtEmail.Focus();
            }
        }
    }
}
