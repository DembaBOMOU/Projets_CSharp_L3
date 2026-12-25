namespace Exo5
{
    partial class frmAide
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
            txtAide = new TextBox();
            btnFermer = new Button();
            SuspendLayout();
            // 
            // txtAide
            // 
            txtAide.Location = new Point(12, 12);
            txtAide.Multiline = true;
            txtAide.Name = "txtAide";
            txtAide.Size = new Size(522, 383);
            txtAide.TabIndex = 0;
            txtAide.Text = "Calcul d'un Montant avec interets:\r\n- Saisir un Capital\r\n- Saisir un Taux\r\n- Saisir une durée en année\r\nRésultat = montant à rembourser avec intérêts";
            // 
            // btnFermer
            // 
            btnFermer.Location = new Point(203, 432);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(112, 34);
            btnFermer.TabIndex = 1;
            btnFermer.Text = "&Fermer";
            btnFermer.UseVisualStyleBackColor = true;
            btnFermer.Click += btnFermer_Click;
            // 
            // frmAide
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(573, 573);
            ControlBox = false;
            Controls.Add(btnFermer);
            Controls.Add(txtAide);
            Name = "frmAide";
            Text = "Aide sur Tp2";
            Load += frmAide_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAide;
        private Button btnFermer;
    }
}