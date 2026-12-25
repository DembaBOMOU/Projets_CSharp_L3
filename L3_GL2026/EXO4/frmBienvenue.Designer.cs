namespace EXO4
{
    partial class frmBienvenue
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
            pnlNomPrenom = new Panel();
            txtNomPrenom = new TextBox();
            lblConsigne = new Label();
            txtMessage = new TextBox();
            btnCliquez = new Button();
            btnFin = new Button();
            pnlNomPrenom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlNomPrenom
            // 
            pnlNomPrenom.Controls.Add(txtNomPrenom);
            pnlNomPrenom.Controls.Add(lblConsigne);
            pnlNomPrenom.Location = new Point(37, 29);
            pnlNomPrenom.Name = "pnlNomPrenom";
            pnlNomPrenom.Size = new Size(700, 125);
            pnlNomPrenom.TabIndex = 0;
            // 
            // txtNomPrenom
            // 
            txtNomPrenom.Location = new Point(23, 78);
            txtNomPrenom.Name = "txtNomPrenom";
            txtNomPrenom.Size = new Size(278, 31);
            txtNomPrenom.TabIndex = 1;
            // 
            // lblConsigne
            // 
            lblConsigne.AutoSize = true;
            lblConsigne.Location = new Point(23, 14);
            lblConsigne.Name = "lblConsigne";
            lblConsigne.Size = new Size(168, 50);
            lblConsigne.TabIndex = 0;
            lblConsigne.Text = "Entrez votre nom et\r\nprénom";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(77, 187);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(612, 31);
            txtMessage.TabIndex = 1;
            txtMessage.TextChanged += txtMessage_TextChanged;
            // 
            // btnCliquez
            // 
            btnCliquez.Location = new Point(135, 312);
            btnCliquez.Name = "btnCliquez";
            btnCliquez.Size = new Size(112, 34);
            btnCliquez.TabIndex = 2;
            btnCliquez.Text = "Cliquez";
            btnCliquez.UseVisualStyleBackColor = true;
            btnCliquez.Click += btnCliquez_Click;
            // 
            // btnFin
            // 
            btnFin.Location = new Point(467, 312);
            btnFin.Name = "btnFin";
            btnFin.Size = new Size(112, 34);
            btnFin.TabIndex = 3;
            btnFin.Text = "Fin";
            btnFin.UseVisualStyleBackColor = true;
            btnFin.Click += btnFin_Click;
            // 
            // frmBienvenue
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(785, 611);
            ControlBox = false;
            Controls.Add(btnFin);
            Controls.Add(btnCliquez);
            Controls.Add(txtMessage);
            Controls.Add(pnlNomPrenom);
            Name = "frmBienvenue";
            Text = "Tp1 - Saisie d'un texte ";
            Load += frmBienvenue_Load;
            pnlNomPrenom.ResumeLayout(false);
            pnlNomPrenom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlNomPrenom;
        private Label lblConsigne;
        private TextBox txtNomPrenom;
        private TextBox txtMessage;
        private Button btnCliquez;
        private Button btnFin;
    }
}