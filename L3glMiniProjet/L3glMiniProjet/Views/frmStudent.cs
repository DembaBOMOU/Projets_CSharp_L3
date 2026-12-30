using L3glMiniProjet.Data;
using L3glMiniProjet.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace L3glMiniProjet.Views
{
    public partial class frmStudent : Form
    {
        EcoleContext db = new EcoleContext();
        LoadComBoBox liste = new LoadComBoBox();
        public frmStudent()
        {
            InitializeComponent();
        }
        private void resetForm()
        {
            txtEmail.Text = string.Empty;
            txtNom.Text = string.Empty;
            txtPrenom.Text = string.Empty;
            dtpDateDeNaissance.Value = DateTime.Now;

            //chargement du combobox
            cmbFiliere.DataSource = liste.fillFiliere();
            cmbFiliere.DisplayMember = nameof(ListItem.Text);
            cmbFiliere.ValueMember = nameof(ListItem.Value);

            dgStudent.DataSource = db.Etudiants.ToList();

            txtNom.Focus();
        }

        private void frmStudent_Load(object sender, EventArgs e)
        {
            resetForm();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Etudiant et = new Etudiant();
            et.DateNaissance = dtpDateDeNaissance.Value;
            et.Nom = txtNom.Text;
            et.Prenom = txtPrenom.Text;
            et.Email = txtEmail.Text;
            et.FiliereId = int.Parse(cmbFiliere.SelectedValue.ToString());
            db.Etudiants.Add(et);
            db.SaveChanges();

            resetForm();
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            txtNom.Text = dgStudent.CurrentRow.Cells[1].Value.ToString();
            txtPrenom.Text = dgStudent.CurrentRow.Cells[2].Value.ToString();
            txtEmail.Text = dgStudent.CurrentRow.Cells[3].Value.ToString();
            dtpDateDeNaissance.Text = dgStudent.CurrentRow.Cells[4].Value.ToString();
            cmbFiliere.SelectedValue = dgStudent.CurrentRow.Cells[5].Value.ToString();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgStudent.CurrentRow.Cells[0].Value.ToString());

            Etudiant et = db.Etudiants.Find(id);
            et.DateNaissance = dtpDateDeNaissance.Value;
            et.Nom = txtNom.Text;
            et.Prenom = txtPrenom.Text;
            et.Email = txtEmail.Text;
            et.FiliereId = int.Parse(cmbFiliere.SelectedValue.ToString());
            db.SaveChanges();

            resetForm();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgStudent.CurrentRow.Cells[0].Value.ToString());

            Etudiant et = db.Etudiants.Find(id);
            db.Etudiants.Remove(et);
            db.SaveChanges();

            resetForm();
        }
    }
}
