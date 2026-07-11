namespace KalkulatorGeometri
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.ComboBox cmbBangun;

        private System.Windows.Forms.Label lblInput1;
        private System.Windows.Forms.Label lblInput2;
        private System.Windows.Forms.Label lblInput3;

        private System.Windows.Forms.TextBox txtInput1;
        private System.Windows.Forms.TextBox txtInput2;
        private System.Windows.Forms.TextBox txtInput3;

        private System.Windows.Forms.Button btnHitung;
        private System.Windows.Forms.Button btnSort;

        private System.Windows.Forms.Label lblHasil;
        private System.Windows.Forms.ListBox lstRiwayat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblJudul = new System.Windows.Forms.Label();
            this.cmbBangun = new System.Windows.Forms.ComboBox();
            this.lblInput1 = new System.Windows.Forms.Label();
            this.lblInput2 = new System.Windows.Forms.Label();
            this.lblInput3 = new System.Windows.Forms.Label();
            this.txtInput1 = new System.Windows.Forms.TextBox();
            this.txtInput2 = new System.Windows.Forms.TextBox();
            this.txtInput3 = new System.Windows.Forms.TextBox();
            this.btnHitung = new System.Windows.Forms.Button();
            this.btnSort = new System.Windows.Forms.Button();
            this.lblHasil = new System.Windows.Forms.Label();
            this.lstRiwayat = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(180, 16);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(279, 37);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Kalkulator Geometri";
            // 
            // cmbBangun
            // 
            this.cmbBangun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBangun.FormattingEnabled = true;
            this.cmbBangun.Items.AddRange(new object[] {
            "Persegi",
            "Persegi Panjang",
            "Lingkaran",
            "Segitiga",
            "Balok",
            "Kubus"});
            this.cmbBangun.Location = new System.Drawing.Point(50, 72);
            this.cmbBangun.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbBangun.Name = "cmbBangun";
            this.cmbBangun.Size = new System.Drawing.Size(220, 24);
            this.cmbBangun.TabIndex = 1;
            // 
            // lblInput1
            // 
            this.lblInput1.AutoSize = true;
            this.lblInput1.Location = new System.Drawing.Point(50, 112);
            this.lblInput1.Name = "lblInput1";
            this.lblInput1.Size = new System.Drawing.Size(45, 16);
            this.lblInput1.TabIndex = 2;
            this.lblInput1.Text = "Input 1";
            // 
            // lblInput2
            // 
            this.lblInput2.AutoSize = true;
            this.lblInput2.Location = new System.Drawing.Point(50, 152);
            this.lblInput2.Name = "lblInput2";
            this.lblInput2.Size = new System.Drawing.Size(45, 16);
            this.lblInput2.TabIndex = 4;
            this.lblInput2.Text = "Input 2";
            // 
            // lblInput3
            // 
            this.lblInput3.AutoSize = true;
            this.lblInput3.Location = new System.Drawing.Point(50, 192);
            this.lblInput3.Name = "lblInput3";
            this.lblInput3.Size = new System.Drawing.Size(45, 16);
            this.lblInput3.TabIndex = 6;
            this.lblInput3.Text = "Input 3";
            // 
            // txtInput1
            // 
            this.txtInput1.Location = new System.Drawing.Point(150, 110);
            this.txtInput1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtInput1.Name = "txtInput1";
            this.txtInput1.Size = new System.Drawing.Size(150, 22);
            this.txtInput1.TabIndex = 3;
            // 
            // txtInput2
            // 
            this.txtInput2.Location = new System.Drawing.Point(150, 150);
            this.txtInput2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtInput2.Name = "txtInput2";
            this.txtInput2.Size = new System.Drawing.Size(150, 22);
            this.txtInput2.TabIndex = 5;
            // 
            // txtInput3
            // 
            this.txtInput3.Location = new System.Drawing.Point(150, 190);
            this.txtInput3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtInput3.Name = "txtInput3";
            this.txtInput3.Size = new System.Drawing.Size(150, 22);
            this.txtInput3.TabIndex = 7;
            // 
            // btnHitung
            // 
            this.btnHitung.Location = new System.Drawing.Point(50, 240);
            this.btnHitung.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHitung.Name = "btnHitung";
            this.btnHitung.Size = new System.Drawing.Size(120, 32);
            this.btnHitung.TabIndex = 8;
            this.btnHitung.Text = "Hitung";
            this.btnHitung.UseVisualStyleBackColor = true;
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(190, 240);
            this.btnSort.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(120, 32);
            this.btnSort.TabIndex = 9;
            this.btnSort.Text = "Sort Luas";
            this.btnSort.UseVisualStyleBackColor = true;
            // 
            // lblHasil
            // 
            this.lblHasil.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblHasil.Location = new System.Drawing.Point(350, 207);
            this.lblHasil.Name = "lblHasil";
            this.lblHasil.Size = new System.Drawing.Size(350, 101);
            this.lblHasil.TabIndex = 10;
            this.lblHasil.Text = "Hasil Perhitungan";
            // 
            // lstRiwayat
            // 
            this.lstRiwayat.FormattingEnabled = true;
            this.lstRiwayat.ItemHeight = 16;
            this.lstRiwayat.Location = new System.Drawing.Point(350, 72);
            this.lstRiwayat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lstRiwayat.Name = "lstRiwayat";
            this.lstRiwayat.Size = new System.Drawing.Size(350, 116);
            this.lstRiwayat.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 521);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.cmbBangun);
            this.Controls.Add(this.lblInput1);
            this.Controls.Add(this.txtInput1);
            this.Controls.Add(this.lblInput2);
            this.Controls.Add(this.txtInput2);
            this.Controls.Add(this.lblInput3);
            this.Controls.Add(this.txtInput3);
            this.Controls.Add(this.btnHitung);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.lblHasil);
            this.Controls.Add(this.lstRiwayat);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Kalkulator Geometri Lengkap";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}