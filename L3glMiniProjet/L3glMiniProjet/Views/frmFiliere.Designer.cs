namespace L3glMiniProjet
{
    partial class frmFiliere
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
            dgFiliere = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgFiliere).BeginInit();
            SuspendLayout();
            // 
            // dgFiliere
            // 
            dgFiliere.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgFiliere.Location = new Point(33, 34);
            dgFiliere.Name = "dgFiliere";
            dgFiliere.RowHeadersWidth = 62;
            dgFiliere.Size = new Size(831, 574);
            dgFiliere.TabIndex = 0;
            // 
            // frmFiliere
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 650);
            ControlBox = false;
            Controls.Add(dgFiliere);
            Name = "frmFiliere";
            Text = "Lister les filieres";
            Load += this.frmFiliere_Load;
            ((System.ComponentModel.ISupportInitialize)dgFiliere).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgFiliere;
    }
}