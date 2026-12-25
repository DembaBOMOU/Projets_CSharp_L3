namespace Exo5
{
    public partial class frmInterets : Form
    {
        // On garde le résultat du dernier calcul pour pouvoir construire le calendrier
        private double montantTotal = 0;
        private double dureeAnnees = 0;
        public frmInterets()
        {
            InitializeComponent();
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            montantTotal = 0; 

            double capital, taux, duree;
            if (!double.TryParse(txtCapital.Text, out capital) ||
                !double.TryParse(txtTaux.Text, out taux) ||
                !double.TryParse(txtDuree.Text, out duree))
            {
                MessageBox.Show("Saisissez des nombres valides.");
                return;
            }
            double t = taux / 100.0;
            double montant = capital * Math.Pow(1 + t / 365.0, 365.0 * duree);
            txtMontant.Text = montant.ToString();

            montantTotal = montant;  
            dureeAnnees = duree;
        }

        private void btnFin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            txtCapital.Clear();
            txtTaux.Clear();
            txtDuree.Clear();
            txtMontant.Clear();
            txtCapital.Focus();
        }

        private void btnAide_Click(object sender, EventArgs e)
        {
            frmAide aide = new frmAide();
            aide.ShowDialog();
        }

        private void btnCalendrier_Click(object sender, EventArgs e)
        {
            btnCalculer.PerformClick();
            if (montantTotal <= 0)
            {
                return; 
            }

            int nbMois = (int)Math.Round(dureeAnnees * 12);
            if (nbMois < 1)
            {
                MessageBox.Show("La durée doit être d'au moins 1 mois.");
                return;
            }

            frmCalendrier calendrier = new frmCalendrier(montantTotal, nbMois);
            calendrier.ShowDialog();
        }
    }
}
