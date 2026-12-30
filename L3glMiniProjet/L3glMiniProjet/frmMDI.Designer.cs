namespace L3glMiniProjet
{
    partial class frmMDI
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
            menuStrip1 = new MenuStrip();
            actionToolStripMenuItem = new ToolStripMenuItem();
            seDeconnecterToolStripMenuItem = new ToolStripMenuItem();
            quitterToolStripMenuItem = new ToolStripMenuItem();
            parametreToolStripMenuItem = new ToolStripMenuItem();
            filieresToolStripMenuItem = new ToolStripMenuItem();
            etudiantsToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { actionToolStripMenuItem, parametreToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // actionToolStripMenuItem
            // 
            actionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { seDeconnecterToolStripMenuItem, quitterToolStripMenuItem });
            actionToolStripMenuItem.Name = "actionToolStripMenuItem";
            actionToolStripMenuItem.Size = new Size(79, 29);
            actionToolStripMenuItem.Text = "&Action";
            // 
            // seDeconnecterToolStripMenuItem
            // 
            seDeconnecterToolStripMenuItem.Name = "seDeconnecterToolStripMenuItem";
            seDeconnecterToolStripMenuItem.Size = new Size(235, 34);
            seDeconnecterToolStripMenuItem.Text = "&Se deconnecter";
            seDeconnecterToolStripMenuItem.Click += seDeconnecterToolStripMenuItem_Click;
            // 
            // quitterToolStripMenuItem
            // 
            quitterToolStripMenuItem.Name = "quitterToolStripMenuItem";
            quitterToolStripMenuItem.Size = new Size(235, 34);
            quitterToolStripMenuItem.Text = "&Quitter";
            quitterToolStripMenuItem.Click += quitterToolStripMenuItem_Click;
            // 
            // parametreToolStripMenuItem
            // 
            parametreToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { filieresToolStripMenuItem, etudiantsToolStripMenuItem });
            parametreToolStripMenuItem.Name = "parametreToolStripMenuItem";
            parametreToolStripMenuItem.Size = new Size(107, 29);
            parametreToolStripMenuItem.Text = "&Parametre";
            // 
            // filieresToolStripMenuItem
            // 
            filieresToolStripMenuItem.Name = "filieresToolStripMenuItem";
            filieresToolStripMenuItem.Size = new Size(270, 34);
            filieresToolStripMenuItem.Text = "&Filieres";
            filieresToolStripMenuItem.Click += filieresToolStripMenuItem_Click;
            // 
            // etudiantsToolStripMenuItem
            // 
            etudiantsToolStripMenuItem.Name = "etudiantsToolStripMenuItem";
            etudiantsToolStripMenuItem.Size = new Size(270, 34);
            etudiantsToolStripMenuItem.Text = "&Etudiants";
            etudiantsToolStripMenuItem.Click += etudiantsToolStripMenuItem_Click;
            // 
            // frmMDI
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            ControlBox = false;
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMDI";
            Text = "Gestion Ecole ::";
            Load += frmMDI_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem actionToolStripMenuItem;
        private ToolStripMenuItem seDeconnecterToolStripMenuItem;
        private ToolStripMenuItem quitterToolStripMenuItem;
        private ToolStripMenuItem parametreToolStripMenuItem;
        private ToolStripMenuItem filieresToolStripMenuItem;
        private ToolStripMenuItem etudiantsToolStripMenuItem;
    }
}