namespace GestionVille
{
    partial class frmFiche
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
            chkNom = new CheckBox();
            chkPrenom = new CheckBox();
            chkDateNaiss = new CheckBox();
            chkLieuNaiss = new CheckBox();
            chkTel = new CheckBox();
            txtResultat = new TextBox();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            txtDateNaiss = new TextBox();
            txtLieuNaiss = new TextBox();
            txtTel = new TextBox();
            SuspendLayout();
            // 
            // chkNom
            // 
            chkNom.AutoSize = true;
            chkNom.ForeColor = SystemColors.Control;
            chkNom.Location = new Point(31, 52);
            chkNom.Name = "chkNom";
            chkNom.Size = new Size(78, 29);
            chkNom.TabIndex = 0;
            chkNom.Text = "Nom";
            chkNom.UseVisualStyleBackColor = true;
            chkNom.CheckedChanged += Actualiser;
            // 
            // chkPrenom
            // 
            chkPrenom.AutoSize = true;
            chkPrenom.ForeColor = SystemColors.Control;
            chkPrenom.Location = new Point(31, 130);
            chkPrenom.Name = "chkPrenom";
            chkPrenom.Size = new Size(100, 29);
            chkPrenom.TabIndex = 1;
            chkPrenom.Text = "Prénom";
            chkPrenom.UseVisualStyleBackColor = true;
            chkPrenom.CheckedChanged += Actualiser;
            // 
            // chkDateNaiss
            // 
            chkDateNaiss.AutoSize = true;
            chkDateNaiss.ForeColor = SystemColors.Control;
            chkDateNaiss.Location = new Point(31, 201);
            chkDateNaiss.Name = "chkDateNaiss";
            chkDateNaiss.Size = new Size(183, 29);
            chkDateNaiss.TabIndex = 2;
            chkDateNaiss.Text = "Date de Naissance";
            chkDateNaiss.UseVisualStyleBackColor = true;
            chkDateNaiss.CheckedChanged += Actualiser;
            // 
            // chkLieuNaiss
            // 
            chkLieuNaiss.AutoSize = true;
            chkLieuNaiss.ForeColor = SystemColors.Control;
            chkLieuNaiss.Location = new Point(31, 269);
            chkLieuNaiss.Name = "chkLieuNaiss";
            chkLieuNaiss.Size = new Size(177, 29);
            chkLieuNaiss.TabIndex = 3;
            chkLieuNaiss.Text = "Lieu de Naissance";
            chkLieuNaiss.UseVisualStyleBackColor = true;
            chkLieuNaiss.CheckedChanged += Actualiser;
            // 
            // chkTel
            // 
            chkTel.AutoSize = true;
            chkTel.ForeColor = SystemColors.Control;
            chkTel.Location = new Point(31, 328);
            chkTel.Name = "chkTel";
            chkTel.Size = new Size(58, 29);
            chkTel.TabIndex = 4;
            chkTel.Text = "Tél";
            chkTel.UseVisualStyleBackColor = true;
            chkTel.CheckedChanged += Actualiser;
            // 
            // txtResultat
            // 
            txtResultat.Location = new Point(31, 406);
            txtResultat.Multiline = true;
            txtResultat.Name = "txtResultat";
            txtResultat.ReadOnly = true;
            txtResultat.Size = new Size(391, 216);
            txtResultat.TabIndex = 5;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(315, 50);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(321, 31);
            txtNom.TabIndex = 6;
            txtNom.TextChanged += Actualiser;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(315, 119);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(321, 31);
            txtPrenom.TabIndex = 7;
            txtPrenom.TextChanged += Actualiser;
            // 
            // txtDateNaiss
            // 
            txtDateNaiss.Location = new Point(315, 188);
            txtDateNaiss.Name = "txtDateNaiss";
            txtDateNaiss.Size = new Size(321, 31);
            txtDateNaiss.TabIndex = 8;
            txtDateNaiss.TextChanged += Actualiser;
            // 
            // txtLieuNaiss
            // 
            txtLieuNaiss.Location = new Point(315, 257);
            txtLieuNaiss.Name = "txtLieuNaiss";
            txtLieuNaiss.Size = new Size(321, 31);
            txtLieuNaiss.TabIndex = 9;
            txtLieuNaiss.TextChanged += Actualiser;
            // 
            // txtTel
            // 
            txtTel.Location = new Point(315, 326);
            txtTel.Name = "txtTel";
            txtTel.Size = new Size(321, 31);
            txtTel.TabIndex = 10;
            txtTel.TextChanged += Actualiser;
            // 
            // frmFiche
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            ClientSize = new Size(800, 634);
            ControlBox = false;
            Controls.Add(txtTel);
            Controls.Add(txtLieuNaiss);
            Controls.Add(txtDateNaiss);
            Controls.Add(txtPrenom);
            Controls.Add(txtNom);
            Controls.Add(txtResultat);
            Controls.Add(chkTel);
            Controls.Add(chkLieuNaiss);
            Controls.Add(chkDateNaiss);
            Controls.Add(chkPrenom);
            Controls.Add(chkNom);
            Name = "frmFiche";
            Text = "Formulaire";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkNom;
        private CheckBox chkPrenom;
        private CheckBox chkDateNaiss;
        private CheckBox chkLieuNaiss;
        private CheckBox chkTel;
        private TextBox txtResultat;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtDateNaiss;
        private TextBox txtLieuNaiss;
        private TextBox txtTel;
    }
}