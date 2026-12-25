using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionVille
{
    public partial class frmFiche : Form
    {
        public frmFiche()
        {
            InitializeComponent();
        }

        private void Actualiser(object sender, EventArgs e)
        {
            txtResultat.Clear();
            if (chkNom.Checked) txtResultat.AppendText(txtNom.Text +
            Environment.NewLine);
            if (chkPrenom.Checked) txtResultat.AppendText(txtPrenom.Text +
            Environment.NewLine);
            if (chkDateNaiss.Checked) txtResultat.AppendText(txtDateNaiss.Text +
            Environment.NewLine);
            if (chkLieuNaiss.Checked) txtResultat.AppendText(txtLieuNaiss.Text +
            Environment.NewLine);
            if (chkTel.Checked) txtResultat.AppendText(txtTel.Text +
            Environment.NewLine);
        }
    }
}
