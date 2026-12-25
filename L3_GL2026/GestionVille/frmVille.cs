namespace GestionVille
{
    public partial class frmVille : Form
    {
        public frmVille()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lstville_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            lstville.Items.RemoveAt(lstville.SelectedIndex);
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void btnAjouter_Click(object sender, EventArgs e)
        {
            lstville.Items.Add(txtVille.Text);
            txtVille.Text = string.Empty;
            txtVille.Focus();
        }

        private void btnToutSupprimer_Click(object sender, EventArgs e)
        {
            lstville.Items.Clear();
        }
    }
}
