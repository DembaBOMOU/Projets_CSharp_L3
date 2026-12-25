namespace Exo5
{
    partial class frmInterets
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCapital = new TextBox();
            txtTaux = new TextBox();
            txtDuree = new TextBox();
            txtMontant = new TextBox();
            btnCalculer = new Button();
            btnFin = new Button();
            btnInit = new Button();
            btnAide = new Button();
            btnCalendrier = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 40);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 0;
            label1.Text = "Capital";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 163);
            label2.Name = "label2";
            label2.Size = new Size(46, 25);
            label2.TabIndex = 1;
            label2.Text = "Taux";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 286);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 2;
            label3.Text = "Durée";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 409);
            label4.Name = "label4";
            label4.Size = new Size(140, 25);
            label4.TabIndex = 3;
            label4.Text = "Montant Calculé";
            // 
            // txtCapital
            // 
            txtCapital.Location = new Point(22, 87);
            txtCapital.Name = "txtCapital";
            txtCapital.Size = new Size(150, 31);
            txtCapital.TabIndex = 4;
            // 
            // txtTaux
            // 
            txtTaux.Location = new Point(22, 210);
            txtTaux.Name = "txtTaux";
            txtTaux.Size = new Size(150, 31);
            txtTaux.TabIndex = 5;
            // 
            // txtDuree
            // 
            txtDuree.Location = new Point(22, 333);
            txtDuree.Name = "txtDuree";
            txtDuree.Size = new Size(150, 31);
            txtDuree.TabIndex = 6;
            // 
            // txtMontant
            // 
            txtMontant.Location = new Point(22, 456);
            txtMontant.Name = "txtMontant";
            txtMontant.ReadOnly = true;
            txtMontant.Size = new Size(150, 31);
            txtMontant.TabIndex = 7;
            // 
            // btnCalculer
            // 
            btnCalculer.Location = new Point(274, 84);
            btnCalculer.Name = "btnCalculer";
            btnCalculer.Size = new Size(120, 34);
            btnCalculer.TabIndex = 8;
            btnCalculer.Text = "Calculer";
            btnCalculer.UseVisualStyleBackColor = true;
            btnCalculer.Click += btnCalculer_Click;
            // 
            // btnFin
            // 
            btnFin.Location = new Point(274, 207);
            btnFin.Name = "btnFin";
            btnFin.Size = new Size(120, 34);
            btnFin.TabIndex = 9;
            btnFin.Text = "Fin";
            btnFin.UseVisualStyleBackColor = true;
            btnFin.Click += btnFin_Click;
            // 
            // btnInit
            // 
            btnInit.Location = new Point(274, 330);
            btnInit.Name = "btnInit";
            btnInit.Size = new Size(120, 34);
            btnInit.TabIndex = 10;
            btnInit.Text = "Initialisation";
            btnInit.UseVisualStyleBackColor = true;
            btnInit.Click += btnInit_Click;
            // 
            // btnAide
            // 
            btnAide.Location = new Point(274, 453);
            btnAide.Name = "btnAide";
            btnAide.Size = new Size(120, 34);
            btnAide.TabIndex = 11;
            btnAide.Text = "Aide";
            btnAide.UseVisualStyleBackColor = true;
            btnAide.Click += btnAide_Click;
            // 
            // btnCalendrier
            // 
            btnCalendrier.Location = new Point(69, 521);
            btnCalendrier.Name = "btnCalendrier";
            btnCalendrier.Size = new Size(325, 34);
            btnCalendrier.TabIndex = 12;
            btnCalendrier.Text = "Calendrier de Remboursement";
            btnCalendrier.UseVisualStyleBackColor = true;
            btnCalendrier.Click += btnCalendrier_Click;
            // 
            // frmInterets
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 568);
            ControlBox = false;
            Controls.Add(btnCalendrier);
            Controls.Add(btnAide);
            Controls.Add(btnInit);
            Controls.Add(btnFin);
            Controls.Add(btnCalculer);
            Controls.Add(txtMontant);
            Controls.Add(txtDuree);
            Controls.Add(txtTaux);
            Controls.Add(txtCapital);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmInterets";
            Text = " ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCapital;
        private TextBox txtTaux;
        private TextBox txtDuree;
        private TextBox txtMontant;
        private Button btnCalculer;
        private Button btnFin;
        private Button btnInit;
        private Button btnAide;
        private Button btnCalendrier;
    }
}
