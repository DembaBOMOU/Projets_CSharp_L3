namespace Exo5
{
    partial class frmCalendrier
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvCalendrier = new DataGridView();
            colMois = new DataGridViewTextBoxColumn();
            colEcheance = new DataGridViewTextBoxColumn();
            colMensualite = new DataGridViewTextBoxColumn();
            colRembourse = new DataGridViewTextBoxColumn();
            colReste = new DataGridViewTextBoxColumn();
            btnFermer = new Button();
            lblResume = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCalendrier).BeginInit();
            SuspendLayout();
            // 
            // dgvCalendrier
            // 
            dgvCalendrier.AllowUserToAddRows = false;
            dgvCalendrier.AllowUserToDeleteRows = false;
            dgvCalendrier.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCalendrier.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalendrier.Columns.AddRange(new DataGridViewColumn[] { colMois, colEcheance, colMensualite, colRembourse, colReste });
            dgvCalendrier.Location = new Point(-2, 76);
            dgvCalendrier.Name = "dgvCalendrier";
            dgvCalendrier.ReadOnly = true;
            dgvCalendrier.RowHeadersVisible = false;
            dgvCalendrier.RowHeadersWidth = 62;
            dgvCalendrier.Size = new Size(980, 571);
            dgvCalendrier.TabIndex = 0;
            // 
            // colMois
            // 
            colMois.HeaderText = "Mois";
            colMois.MinimumWidth = 8;
            colMois.Name = "colMois";
            colMois.ReadOnly = true;
            // 
            // colEcheance
            // 
            colEcheance.HeaderText = "Échéance";
            colEcheance.MinimumWidth = 8;
            colEcheance.Name = "colEcheance";
            colEcheance.ReadOnly = true;
            // 
            // colMensualite
            // 
            colMensualite.HeaderText = "Mensualité";
            colMensualite.MinimumWidth = 8;
            colMensualite.Name = "colMensualite";
            colMensualite.ReadOnly = true;
            // 
            // colRembourse
            // 
            colRembourse.HeaderText = "Déjà remboursé";
            colRembourse.MinimumWidth = 8;
            colRembourse.Name = "colRembourse";
            colRembourse.ReadOnly = true;
            // 
            // colReste
            // 
            colReste.HeaderText = "Reste à payer";
            colReste.MinimumWidth = 8;
            colReste.Name = "colReste";
            colReste.ReadOnly = true;
            // 
            // btnFermer
            // 
            btnFermer.Location = new Point(438, 653);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(112, 34);
            btnFermer.TabIndex = 1;
            btnFermer.Text = "&Fermer";
            btnFermer.UseVisualStyleBackColor = true;
            btnFermer.Click += btnFermer_Click;
            // 
            // lblResume
            // 
            lblResume.AutoSize = true;
            lblResume.Location = new Point(45, 31);
            lblResume.Name = "lblResume";
            lblResume.Size = new Size(0, 25);
            lblResume.TabIndex = 2;
            // 
            // frmCalendrier
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(977, 699);
            ControlBox = false;
            Controls.Add(lblResume);
            Controls.Add(btnFermer);
            Controls.Add(dgvCalendrier);
            Name = "frmCalendrier";
            Text = "Formulaire de Remboursement";
            Load += frmCalendrier_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCalendrier).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCalendrier;
        private Button btnFermer;
        private DataGridViewTextBoxColumn colMois;
        private DataGridViewTextBoxColumn colEcheance;
        private DataGridViewTextBoxColumn colMensualite;
        private DataGridViewTextBoxColumn colRembourse;
        private DataGridViewTextBoxColumn colReste;
        private Label lblResume;
    }
}