namespace futo_feladat
{
    partial class Form1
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fajlToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.megnyitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eredmenylistaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblCim = new System.Windows.Forms.Label();
            this.lblResztvevok = new System.Windows.Forms.Label();
            this.lstResztvevok = new System.Windows.Forms.ListBox();
            this.lblRajtszam = new System.Windows.Forms.Label();
            this.txtRajtszam = new System.Windows.Forms.TextBox();
            this.lblOrszag = new System.Windows.Forms.Label();
            this.txtOrszag = new System.Windows.Forms.TextBox();
            this.lblIdoeredmeny = new System.Windows.Forms.Label();
            this.txtIdoeredmeny = new System.Windows.Forms.TextBox();
            this.lblEletkor = new System.Windows.Forms.Label();
            this.txtEletkor = new System.Windows.Forms.TextBox();
            this.btnAdatBe = new System.Windows.Forms.Button();
            this.btnBezar = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fajlToolStripMenuItem,
            this.eredmenylistaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(520, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fajlToolStripMenuItem
            // 
            this.fajlToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.megnyitToolStripMenuItem});
            this.fajlToolStripMenuItem.Name = "fajlToolStripMenuItem";
            this.fajlToolStripMenuItem.Size = new System.Drawing.Size(38, 20);
            this.fajlToolStripMenuItem.Text = "Fájl";
            // 
            // megnyitToolStripMenuItem
            // 
            this.megnyitToolStripMenuItem.Name = "megnyitToolStripMenuItem";
            this.megnyitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.megnyitToolStripMenuItem.Text = "Megnyit";
            this.megnyitToolStripMenuItem.Click += new System.EventHandler(this.megnyitToolStripMenuItem_Click);
            // 
            // eredmenylistaToolStripMenuItem
            // 
            this.eredmenylistaToolStripMenuItem.Name = "eredmenylistaToolStripMenuItem";
            this.eredmenylistaToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.eredmenylistaToolStripMenuItem.Text = "Eredménylista";
            this.eredmenylistaToolStripMenuItem.Click += new System.EventHandler(this.eredmenylistaToolStripMenuItem_Click);
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = false;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblCim.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCim.Location = new System.Drawing.Point(0, 34);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(520, 40);
            this.lblCim.TabIndex = 1;
            this.lblCim.Text = "Maratoni futóverseny";
            this.lblCim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResztvevok
            // 
            this.lblResztvevok.AutoSize = true;
            this.lblResztvevok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblResztvevok.Location = new System.Drawing.Point(24, 90);
            this.lblResztvevok.Name = "lblResztvevok";
            this.lblResztvevok.Size = new System.Drawing.Size(77, 15);
            this.lblResztvevok.TabIndex = 2;
            this.lblResztvevok.Text = "RÉSZTVEVŐK";
            // 
            // lstResztvevok
            // 
            this.lstResztvevok.FormattingEnabled = true;
            this.lstResztvevok.IntegralHeight = false;
            this.lstResztvevok.ItemHeight = 15;
            this.lstResztvevok.Location = new System.Drawing.Point(24, 116);
            this.lstResztvevok.Name = "lstResztvevok";
            this.lstResztvevok.Size = new System.Drawing.Size(200, 340);
            this.lstResztvevok.TabIndex = 3;
            this.lstResztvevok.SelectedIndexChanged += new System.EventHandler(this.lstResztvevok_SelectedIndexChanged);
            // 
            // lblRajtszam
            // 
            this.lblRajtszam.AutoSize = true;
            this.lblRajtszam.Location = new System.Drawing.Point(260, 134);
            this.lblRajtszam.Name = "lblRajtszam";
            this.lblRajtszam.Size = new System.Drawing.Size(56, 15);
            this.lblRajtszam.TabIndex = 4;
            this.lblRajtszam.Text = "Rajtszám";
            // 
            // txtRajtszam
            // 
            this.txtRajtszam.BackColor = System.Drawing.Color.White;
            this.txtRajtszam.Location = new System.Drawing.Point(350, 130);
            this.txtRajtszam.Name = "txtRajtszam";
            this.txtRajtszam.ReadOnly = true;
            this.txtRajtszam.Size = new System.Drawing.Size(150, 23);
            this.txtRajtszam.TabStop = false;
            this.txtRajtszam.TabIndex = 5;
            // 
            // lblOrszag
            // 
            this.lblOrszag.AutoSize = true;
            this.lblOrszag.Location = new System.Drawing.Point(260, 194);
            this.lblOrszag.Name = "lblOrszag";
            this.lblOrszag.Size = new System.Drawing.Size(44, 15);
            this.lblOrszag.TabIndex = 6;
            this.lblOrszag.Text = "Ország";
            // 
            // txtOrszag
            // 
            this.txtOrszag.BackColor = System.Drawing.Color.White;
            this.txtOrszag.Location = new System.Drawing.Point(350, 190);
            this.txtOrszag.Name = "txtOrszag";
            this.txtOrszag.ReadOnly = true;
            this.txtOrszag.Size = new System.Drawing.Size(150, 23);
            this.txtOrszag.TabStop = false;
            this.txtOrszag.TabIndex = 7;
            // 
            // lblIdoeredmeny
            // 
            this.lblIdoeredmeny.AutoSize = true;
            this.lblIdoeredmeny.Location = new System.Drawing.Point(260, 254);
            this.lblIdoeredmeny.Name = "lblIdoeredmeny";
            this.lblIdoeredmeny.Size = new System.Drawing.Size(73, 15);
            this.lblIdoeredmeny.TabIndex = 8;
            this.lblIdoeredmeny.Text = "Időeredmény";
            // 
            // txtIdoeredmeny
            // 
            this.txtIdoeredmeny.BackColor = System.Drawing.Color.White;
            this.txtIdoeredmeny.Location = new System.Drawing.Point(350, 250);
            this.txtIdoeredmeny.Name = "txtIdoeredmeny";
            this.txtIdoeredmeny.ReadOnly = true;
            this.txtIdoeredmeny.Size = new System.Drawing.Size(150, 23);
            this.txtIdoeredmeny.TabStop = false;
            this.txtIdoeredmeny.TabIndex = 9;
            // 
            // lblEletkor
            // 
            this.lblEletkor.AutoSize = true;
            this.lblEletkor.Location = new System.Drawing.Point(260, 314);
            this.lblEletkor.Name = "lblEletkor";
            this.lblEletkor.Size = new System.Drawing.Size(46, 15);
            this.lblEletkor.TabIndex = 10;
            this.lblEletkor.Text = "Életkor";
            // 
            // txtEletkor
            // 
            this.txtEletkor.BackColor = System.Drawing.Color.White;
            this.txtEletkor.Location = new System.Drawing.Point(350, 310);
            this.txtEletkor.Name = "txtEletkor";
            this.txtEletkor.ReadOnly = true;
            this.txtEletkor.Size = new System.Drawing.Size(150, 23);
            this.txtEletkor.TabStop = false;
            this.txtEletkor.TabIndex = 11;
            // 
            // btnAdatBe
            // 
            this.btnAdatBe.Location = new System.Drawing.Point(24, 470);
            this.btnAdatBe.Name = "btnAdatBe";
            this.btnAdatBe.Size = new System.Drawing.Size(200, 36);
            this.btnAdatBe.TabIndex = 12;
            this.btnAdatBe.Text = "adatBe";
            this.btnAdatBe.UseVisualStyleBackColor = true;
            this.btnAdatBe.Click += new System.EventHandler(this.btnAdatBe_Click);
            // 
            // btnBezar
            // 
            this.btnBezar.Location = new System.Drawing.Point(300, 470);
            this.btnBezar.Name = "btnBezar";
            this.btnBezar.Size = new System.Drawing.Size(200, 36);
            this.btnBezar.TabIndex = 13;
            this.btnBezar.Text = "bezár";
            this.btnBezar.UseVisualStyleBackColor = true;
            this.btnBezar.Click += new System.EventHandler(this.btnBezar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 530);
            this.Controls.Add(this.btnBezar);
            this.Controls.Add(this.btnAdatBe);
            this.Controls.Add(this.txtEletkor);
            this.Controls.Add(this.lblEletkor);
            this.Controls.Add(this.txtIdoeredmeny);
            this.Controls.Add(this.lblIdoeredmeny);
            this.Controls.Add(this.txtOrszag);
            this.Controls.Add(this.lblOrszag);
            this.Controls.Add(this.txtRajtszam);
            this.Controls.Add(this.lblRajtszam);
            this.Controls.Add(this.lstResztvevok);
            this.Controls.Add(this.lblResztvevok);
            this.Controls.Add(this.lblCim);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "futóverseny";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fajlToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem megnyitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eredmenylistaToolStripMenuItem;
        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblResztvevok;
        private System.Windows.Forms.ListBox lstResztvevok;
        private System.Windows.Forms.Label lblRajtszam;
        private System.Windows.Forms.TextBox txtRajtszam;
        private System.Windows.Forms.Label lblOrszag;
        private System.Windows.Forms.TextBox txtOrszag;
        private System.Windows.Forms.Label lblIdoeredmeny;
        private System.Windows.Forms.TextBox txtIdoeredmeny;
        private System.Windows.Forms.Label lblEletkor;
        private System.Windows.Forms.TextBox txtEletkor;
        private System.Windows.Forms.Button btnAdatBe;
        private System.Windows.Forms.Button btnBezar;
    }
}