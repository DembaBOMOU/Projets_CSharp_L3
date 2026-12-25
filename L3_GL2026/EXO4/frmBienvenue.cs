using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace EXO4
{
    public partial class frmBienvenue : Form
    {
        public frmBienvenue()
        {
            InitializeComponent();
        }

        private void frmBienvenue_Load(object sender, EventArgs e)
        {
            txtMessage.Visible = false;
        }

        private void btnCliquez_Click(object sender, EventArgs e)
        {
            if (txtNomPrenom.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez saisir votre nom et prénom.");
                return;
            }
            pnlNomPrenom.Visible = false;
            btnCliquez.Enabled = false;
            txtMessage.Text = String.Format("Bienvenue {0}", txtNomPrenom.Text);
            txtMessage.Visible = true;
        }

        private void btnFin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtMessage_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
