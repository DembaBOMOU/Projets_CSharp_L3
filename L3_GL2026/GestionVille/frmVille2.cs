using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionVille
{
    public partial class frmVille2 : Form
    {
        public frmVille2()
        {
            InitializeComponent();
        }

        private void frmVille2_Load(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbVilles_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSupprimer_Click1(object sender, EventArgs e)
        {
            cmbVilles.Items.RemoveAt(cmbVilles.SelectedIndex);
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void btnAjouter_Click(object sender, EventArgs e)
        {
            cmbVilles.Items.Add(txtVille.Text);
            txtVille.Text = string.Empty;
            txtVille.Focus();
        }

        private void btnToutSupprimer_Click1(object sender, EventArgs e)
        {
            cmbVilles.Items.Clear();
        }

        private void btnQuitter_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
