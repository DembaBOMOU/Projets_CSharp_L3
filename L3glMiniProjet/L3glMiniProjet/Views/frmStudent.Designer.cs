namespace L3glMiniProjet.Views
{
    partial class frmStudent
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
            dgStudent = new DataGridView();
            label1 = new Label();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            label2 = new Label();
            txtEmail = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dtpDateDeNaissance = new DateTimePicker();
            cmbFiliere = new ComboBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnSelectionner = new Button();
            ((System.ComponentModel.ISupportInitialize)dgStudent).BeginInit();
            SuspendLayout();
            // 
            // dgStudent
            // 
            dgStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgStudent.Location = new Point(395, 56);
            dgStudent.Name = "dgStudent";
            dgStudent.RowHeadersWidth = 62;
            dgStudent.Size = new Size(716, 657);
            dgStudent.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 78);
            label1.Name = "label1";
            label1.Size = new Size(52, 25);
            label1.TabIndex = 1;
            label1.Text = "Nom";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(14, 113);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(224, 31);
            txtNom.TabIndex = 2;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(14, 209);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(224, 31);
            txtPrenom.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 174);
            label2.Name = "label2";
            label2.Size = new Size(74, 25);
            label2.TabIndex = 3;
            label2.Text = "Prenom";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(14, 305);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(224, 31);
            txtEmail.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 270);
            label3.Name = "label3";
            label3.Size = new Size(54, 25);
            label3.TabIndex = 5;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 366);
            label4.Name = "label4";
            label4.Size = new Size(157, 25);
            label4.TabIndex = 7;
            label4.Text = "Date de Naissance";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 462);
            label5.Name = "label5";
            label5.Size = new Size(57, 25);
            label5.TabIndex = 9;
            label5.Text = "Filiere";
            // 
            // dtpDateDeNaissance
            // 
            dtpDateDeNaissance.Format = DateTimePickerFormat.Short;
            dtpDateDeNaissance.Location = new Point(14, 401);
            dtpDateDeNaissance.Name = "dtpDateDeNaissance";
            dtpDateDeNaissance.Size = new Size(224, 31);
            dtpDateDeNaissance.TabIndex = 11;
            // 
            // cmbFiliere
            // 
            cmbFiliere.FormattingEnabled = true;
            cmbFiliere.Location = new Point(12, 503);
            cmbFiliere.Name = "cmbFiliere";
            cmbFiliere.Size = new Size(224, 33);
            cmbFiliere.TabIndex = 12;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(12, 569);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(112, 34);
            btnAjouter.TabIndex = 13;
            btnAjouter.Text = "&Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Location = new Point(146, 569);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(112, 34);
            btnModifier.TabIndex = 14;
            btnModifier.Text = "&Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Location = new Point(277, 569);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(112, 34);
            btnSupprimer.TabIndex = 15;
            btnSupprimer.Text = "&Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnSelectionner
            // 
            btnSelectionner.Location = new Point(395, 12);
            btnSelectionner.Name = "btnSelectionner";
            btnSelectionner.Size = new Size(112, 34);
            btnSelectionner.TabIndex = 16;
            btnSelectionner.Text = "Se&lectionner";
            btnSelectionner.UseVisualStyleBackColor = true;
            btnSelectionner.Click += btnSelectionner_Click;
            // 
            // frmStudent
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1119, 714);
            ControlBox = false;
            Controls.Add(btnSelectionner);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(cmbFiliere);
            Controls.Add(dtpDateDeNaissance);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtEmail);
            Controls.Add(label3);
            Controls.Add(txtPrenom);
            Controls.Add(label2);
            Controls.Add(txtNom);
            Controls.Add(label1);
            Controls.Add(dgStudent);
            Name = "frmStudent";
            Text = "Student";
            Load += frmStudent_Load;
            ((System.ComponentModel.ISupportInitialize)dgStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgStudent;
        private Label label1;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private Label label2;
        private TextBox txtEmail;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker dtpDateDeNaissance;
        private ComboBox cmbFiliere;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnSelectionner;
    }
}