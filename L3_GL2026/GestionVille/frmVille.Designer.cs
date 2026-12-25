namespace GestionVille
{
    partial class frmVille
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstville = new ListBox();
            label1 = new Label();
            txtVille = new TextBox();
            btnAjouter = new Button();
            btnSupprimer = new Button();
            btnToutSupprimer = new Button();
            btnQuitter = new Button();
            SuspendLayout();
            // 
            // lstville
            // 
            lstville.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstville.FormattingEnabled = true;
            lstville.Location = new Point(0, 0);
            lstville.Name = "lstville";
            lstville.Size = new Size(287, 592);
            lstville.TabIndex = 0;
            lstville.SelectedIndexChanged += lstville_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLight;
            label1.Location = new Point(434, 39);
            label1.Name = "label1";
            label1.Size = new Size(192, 42);
            label1.TabIndex = 1;
            label1.Text = "Entrez \r\nune nouvelle Ville\r\n";
            // 
            // txtVille
            // 
            txtVille.Location = new Point(434, 110);
            txtVille.Name = "txtVille";
            txtVille.Size = new Size(316, 31);
            txtVille.TabIndex = 1;
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Stencil", 9F);
            btnAjouter.Location = new Point(538, 193);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(212, 42);
            btnAjouter.TabIndex = 2;
            btnAjouter.Text = "&Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Stencil", 9F);
            btnSupprimer.Location = new Point(538, 270);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(212, 42);
            btnSupprimer.TabIndex = 3;
            btnSupprimer.Text = "&Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnToutSupprimer
            // 
            btnToutSupprimer.Font = new Font("Stencil", 9F);
            btnToutSupprimer.Location = new Point(538, 347);
            btnToutSupprimer.Name = "btnToutSupprimer";
            btnToutSupprimer.Size = new Size(212, 42);
            btnToutSupprimer.TabIndex = 4;
            btnToutSupprimer.Text = "&Tout Supprimer";
            btnToutSupprimer.UseVisualStyleBackColor = true;
            btnToutSupprimer.Click += btnToutSupprimer_Click;
            // 
            // btnQuitter
            // 
            btnQuitter.Font = new Font("Stencil", 9F);
            btnQuitter.Location = new Point(538, 424);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(212, 42);
            btnQuitter.TabIndex = 5;
            btnQuitter.Text = "&Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // frmVille
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(878, 659);
            ControlBox = false;
            Controls.Add(btnQuitter);
            Controls.Add(btnToutSupprimer);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(txtVille);
            Controls.Add(label1);
            Controls.Add(lstville);
            Name = "frmVille";
            Text = "Gestion de Villes";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

       

        #endregion

        private ListBox lstville;
        private Label label1;
        private TextBox txtVille;
        private Button btnAjouter;
        private Button btnSupprimer;
        private Button btnToutSupprimer;
        private Button btnQuitter;
    }
}
