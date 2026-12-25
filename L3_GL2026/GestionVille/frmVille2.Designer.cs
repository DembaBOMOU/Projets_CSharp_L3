namespace GestionVille
{
    partial class frmVille2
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
            cmbVilles = new ComboBox();
            label1 = new Label();
            btnQuitter = new Button();
            btnToutSupprimer = new Button();
            btnSupprimer = new Button();
            btnAjouter = new Button();
            txtVille = new TextBox();
            SuspendLayout();
            // 
            // cmbVilles
            // 
            cmbVilles.FormattingEnabled = true;
            cmbVilles.Location = new Point(0, 1);
            cmbVilles.Name = "cmbVilles";
            cmbVilles.Size = new Size(355, 29);
            cmbVilles.TabIndex = 0;
            cmbVilles.SelectedIndexChanged += cmbVilles_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(472, 18);
            label1.Name = "label1";
            label1.Size = new Size(192, 42);
            label1.TabIndex = 1;
            label1.Text = "Entre\r\nUne Nouvelle Ville\r\n";
            label1.Click += label1_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.Font = new Font("Stencil", 9F);
            btnQuitter.Location = new Point(579, 418);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(212, 42);
            btnQuitter.TabIndex = 10;
            btnQuitter.Text = "&Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click_1;
            // 
            // btnToutSupprimer
            // 
            btnToutSupprimer.Font = new Font("Stencil", 9F);
            btnToutSupprimer.Location = new Point(579, 341);
            btnToutSupprimer.Name = "btnToutSupprimer";
            btnToutSupprimer.Size = new Size(212, 42);
            btnToutSupprimer.TabIndex = 9;
            btnToutSupprimer.Text = "&Tout Supprimer";
            btnToutSupprimer.UseVisualStyleBackColor = true;
            btnToutSupprimer.Click += btnToutSupprimer_Click1;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Stencil", 9F);
            btnSupprimer.Location = new Point(579, 264);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(212, 42);
            btnSupprimer.TabIndex = 8;
            btnSupprimer.Text = "&Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click1;
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Stencil", 9F);
            btnAjouter.Location = new Point(579, 187);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(212, 42);
            btnAjouter.TabIndex = 7;
            btnAjouter.Text = "&Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // txtVille
            // 
            txtVille.Location = new Point(475, 104);
            txtVille.Name = "txtVille";
            txtVille.Size = new Size(316, 29);
            txtVille.TabIndex = 6;
            // 
            // frmVille2
            // 
            AutoScaleDimensions = new SizeF(11F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(900, 656);
            ControlBox = false;
            Controls.Add(btnQuitter);
            Controls.Add(btnToutSupprimer);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(txtVille);
            Controls.Add(label1);
            Controls.Add(cmbVilles);
            Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "frmVille2";
            Text = "Villes";
            Load += frmVille2_Load;
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private ComboBox cmbVilles;
        private Label label1;
        private Button btnQuitter;
        private Button btnToutSupprimer;
        private Button btnSupprimer;
        private Button btnAjouter;
        private TextBox txtVille;
    }
}