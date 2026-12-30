namespace L3glMiniProjet
{
    partial class Form1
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
            btnQuitter = new Button();
            btnSeConnecter = new Button();
            SuspendLayout();
            // 
            // btnQuitter
            // 
            btnQuitter.Location = new Point(30, 406);
            btnQuitter.Name = "btnQuitter";
            btnQuitter.Size = new Size(149, 56);
            btnQuitter.TabIndex = 0;
            btnQuitter.Text = "&Quitter";
            btnQuitter.UseVisualStyleBackColor = true;
            btnQuitter.Click += btnQuitter_Click;
            // 
            // btnSeConnecter
            // 
            btnSeConnecter.Location = new Point(253, 406);
            btnSeConnecter.Name = "btnSeConnecter";
            btnSeConnecter.Size = new Size(149, 56);
            btnSeConnecter.TabIndex = 1;
            btnSeConnecter.Text = "&Se connecter";
            btnSeConnecter.UseVisualStyleBackColor = true;
            btnSeConnecter.Click += btnSeConnecter_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(499, 540);
            ControlBox = false;
            Controls.Add(btnSeConnecter);
            Controls.Add(btnQuitter);
            Name = "Form1";
            Text = "Gestion Ecole";
            ResumeLayout(false);
        }

        #endregion

        private Button btnQuitter;
        private Button btnSeConnecter;
    }
}
