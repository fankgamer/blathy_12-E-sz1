namespace futo_feladat
{
    partial class EredmenyForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblCim = new System.Windows.Forms.Label();
            this.lstEredmeny = new System.Windows.Forms.ListBox();
            this.lblSugo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = false;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCim.Location = new System.Drawing.Point(0, 14);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(340, 30);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "verseny eredmény lista";
            this.lblCim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstEredmeny
            // 
            this.lstEredmeny.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lstEredmeny.FormattingEnabled = true;
            this.lstEredmeny.IntegralHeight = false;
            this.lstEredmeny.ItemHeight = 16;
            this.lstEredmeny.Location = new System.Drawing.Point(20, 52);
            this.lstEredmeny.Name = "lstEredmeny";
            this.lstEredmeny.Size = new System.Drawing.Size(300, 320);
            this.lstEredmeny.TabIndex = 1;
            this.lstEredmeny.MouseUp += new System.Windows.Forms.MouseEventHandler(this.lstEredmeny_MouseUp);
            // 
            // lblSugo
            // 
            this.lblSugo.AutoSize = true;
            this.lblSugo.ForeColor = System.Drawing.Color.Gray;
            this.lblSugo.Location = new System.Drawing.Point(20, 382);
            this.lblSugo.Name = "lblSugo";
            this.lblSugo.Size = new System.Drawing.Size(250, 15);
            this.lblSugo.TabIndex = 2;
            this.lblSugo.Text = "Jobb egérgomb: mentés EREDMENYEK.txt-be";
            // 
            // EredmenyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 420);
            this.Controls.Add(this.lblSugo);
            this.Controls.Add(this.lstEredmeny);
            this.Controls.Add(this.lblCim);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "EredmenyForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Eredménylista";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.ListBox lstEredmeny;
        private System.Windows.Forms.Label lblSugo;
    }
}