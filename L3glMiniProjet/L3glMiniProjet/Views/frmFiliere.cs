using L3glMiniProjet.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace L3glMiniProjet
{
    public partial class frmFiliere : Form
    {
        public frmFiliere()
        {
            InitializeComponent();
        }
        private void frmFiliere_Load(object sender,EventArgs e){
            EcoleContext db = new EcoleContext();
            dgFiliere.DataSource = db.Filieres.ToList();
        }
    }
}
