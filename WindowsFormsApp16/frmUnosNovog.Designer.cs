namespace WindowsFormsApp16
{
    partial class frmUnosNovog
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
            this.components = new System.ComponentModel.Container();
            this.tbSifra = new System.Windows.Forms.TextBox();
            this.tbVrednost = new System.Windows.Forms.TextBox();
            this.tbIznosRate = new System.Windows.Forms.TextBox();
            this.tbPlacanje = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbKes = new System.Windows.Forms.RadioButton();
            this.rbOdlozeno = new System.Windows.Forms.RadioButton();
            this.numRate = new System.Windows.Forms.NumericUpDown();
            this.btnPotvrdi = new System.Windows.Forms.Button();
            this.btnOdustani = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tbSifra
            // 
            this.tbSifra.Location = new System.Drawing.Point(126, 30);
            this.tbSifra.Name = "tbSifra";
            this.tbSifra.Size = new System.Drawing.Size(100, 20);
            this.tbSifra.TabIndex = 0;
            this.tbSifra.Validating += new System.ComponentModel.CancelEventHandler(this.tbSifra_Validating);
            // 
            // tbVrednost
            // 
            this.tbVrednost.Location = new System.Drawing.Point(126, 84);
            this.tbVrednost.Name = "tbVrednost";
            this.tbVrednost.Size = new System.Drawing.Size(100, 20);
            this.tbVrednost.TabIndex = 1;
            this.tbVrednost.Validating += new System.ComponentModel.CancelEventHandler(this.tbVrednost_Validating);
            // 
            // tbIznosRate
            // 
            this.tbIznosRate.Location = new System.Drawing.Point(328, 232);
            this.tbIznosRate.Name = "tbIznosRate";
            this.tbIznosRate.ReadOnly = true;
            this.tbIznosRate.Size = new System.Drawing.Size(76, 20);
            this.tbIznosRate.TabIndex = 2;
            // 
            // tbPlacanje
            // 
            this.tbPlacanje.Location = new System.Drawing.Point(155, 322);
            this.tbPlacanje.Name = "tbPlacanje";
            this.tbPlacanje.ReadOnly = true;
            this.tbPlacanje.Size = new System.Drawing.Size(88, 20);
            this.tbPlacanje.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Sifra";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Vrednost";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(63, 239);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Broj rata";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(79, 329);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Za placanje";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(259, 239);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Iznos rate";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbOdlozeno);
            this.groupBox1.Controls.Add(this.rbKes);
            this.groupBox1.Location = new System.Drawing.Point(33, 129);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(130, 72);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Nacin placanja";
            // 
            // rbKes
            // 
            this.rbKes.AutoSize = true;
            this.rbKes.Checked = true;
            this.rbKes.Location = new System.Drawing.Point(14, 19);
            this.rbKes.Name = "rbKes";
            this.rbKes.Size = new System.Drawing.Size(43, 17);
            this.rbKes.TabIndex = 0;
            this.rbKes.TabStop = true;
            this.rbKes.Text = "Kes";
            this.rbKes.UseVisualStyleBackColor = true;
            this.rbKes.CheckedChanged += new System.EventHandler(this.rbKes_CheckedChanged);
            // 
            // rbOdlozeno
            // 
            this.rbOdlozeno.AutoSize = true;
            this.rbOdlozeno.Location = new System.Drawing.Point(14, 42);
            this.rbOdlozeno.Name = "rbOdlozeno";
            this.rbOdlozeno.Size = new System.Drawing.Size(70, 17);
            this.rbOdlozeno.TabIndex = 1;
            this.rbOdlozeno.Text = "Odlozeno";
            this.rbOdlozeno.UseVisualStyleBackColor = true;
            // 
            // numRate
            // 
            this.numRate.Enabled = false;
            this.numRate.Increment = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numRate.Location = new System.Drawing.Point(146, 232);
            this.numRate.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numRate.Name = "numRate";
            this.numRate.Size = new System.Drawing.Size(66, 20);
            this.numRate.TabIndex = 10;
            this.numRate.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // btnPotvrdi
            // 
            this.btnPotvrdi.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnPotvrdi.Location = new System.Drawing.Point(126, 428);
            this.btnPotvrdi.Name = "btnPotvrdi";
            this.btnPotvrdi.Size = new System.Drawing.Size(75, 23);
            this.btnPotvrdi.TabIndex = 11;
            this.btnPotvrdi.Text = "&Potvrdi";
            this.btnPotvrdi.UseVisualStyleBackColor = true;
            this.btnPotvrdi.Click += new System.EventHandler(this.btnPotvrdi_Click);
            // 
            // btnOdustani
            // 
            this.btnOdustani.Location = new System.Drawing.Point(308, 428);
            this.btnOdustani.Name = "btnOdustani";
            this.btnOdustani.Size = new System.Drawing.Size(75, 23);
            this.btnOdustani.TabIndex = 12;
            this.btnOdustani.Text = "&Odustani";
            this.btnOdustani.UseVisualStyleBackColor = true;
            this.btnOdustani.Click += new System.EventHandler(this.btnOdustani_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmUnosNovog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(502, 527);
            this.ControlBox = false;
            this.Controls.Add(this.btnOdustani);
            this.Controls.Add(this.btnPotvrdi);
            this.Controls.Add(this.numRate);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbPlacanje);
            this.Controls.Add(this.tbIznosRate);
            this.Controls.Add(this.tbVrednost);
            this.Controls.Add(this.tbSifra);
            this.Name = "frmUnosNovog";
            this.Text = "Kreiranje racuna";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbSifra;
        private System.Windows.Forms.TextBox tbVrednost;
        private System.Windows.Forms.TextBox tbIznosRate;
        private System.Windows.Forms.TextBox tbPlacanje;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbOdlozeno;
        private System.Windows.Forms.RadioButton rbKes;
        private System.Windows.Forms.NumericUpDown numRate;
        private System.Windows.Forms.Button btnPotvrdi;
        private System.Windows.Forms.Button btnOdustani;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}