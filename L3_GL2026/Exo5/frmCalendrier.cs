using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Exo5
{
    public partial class frmCalendrier : Form
    {
        private decimal montantTotal;   
        private int nbMois;          

        public frmCalendrier(double montantTotal, int nbMois)
        {
            InitializeComponent();
            this.montantTotal = Math.Round((decimal)montantTotal, 2);
            this.nbMois = nbMois;
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCalendrier_Load(object sender, EventArgs e)
        {
            decimal mensualite = Math.Round(montantTotal / nbMois, 2);
            decimal reste = montantTotal;
            decimal totalRembourse = 0;

            lblResume.Text = string.Format("Montant à rembourser : {0:N2}    Durée : {1} mois     Mensualité : {2:N2}",montantTotal,nbMois,mensualite);

            for (int mois = 1; mois <= nbMois; mois++)
            {

                decimal paiement = (mois == nbMois) ? reste : mensualite;

                totalRembourse += paiement;
                reste -= paiement;

                DateTime echeance = DateTime.Today.AddMonths(mois);

                dgvCalendrier.Rows.Add(
                    mois,
                    echeance.ToString("MMMM yyyy"),
                    paiement.ToString("N2"),
                    totalRembourse.ToString("N2"),
                    reste.ToString("N2"));
            }
        }
    }
}
