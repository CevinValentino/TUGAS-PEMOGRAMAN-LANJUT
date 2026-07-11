namespace GeometriApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        { 

            this.lblNama = new System.Windows.Forms.Label();
            this.lblTipe = new System.Windows.Forms.Label();
            this.lblSisi = new System.Windows.Forms.Label();
            this.lblPanjang = new System.Windows.Forms.Label();
            this.lblLebar = new System.Windows.Forms.Label();
            this.lblJari = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.txtSisi = new System.Windows.Forms.TextBox();
            this.txtPanjang = new System.Windows.Forms.TextBox();
            this.txtLebar = new System.Windows.Forms.TextBox();
            this.txtJari = new System.Windows.Forms.TextBox();
            this.cmbTipe = new System.Windows.Forms.ComboBox();
            this.btnTambah = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnCari = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.dgvBangun = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblCari = new System.Windows.Forms.Label();
            this.lblPageSize = new System.Windows.Forms.Label();
            this.lblTotalData = new System.Windows.Forms.Label();
            this.lblTotalLuas = new System.Windows.Forms.Label();
            this.lblTotalKeliling = new System.Windows.Forms.Label();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.cbPageSize = new System.Windows.Forms.ComboBox();
            this.btnSortNama = new System.Windows.Forms.Button();
            this.btnSortLuas = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblHalaman = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
          
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangun)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNama
            // 
            this.lblNama.AutoSize = true;
            this.lblNama.Location = new System.Drawing.Point(19, 105);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(93, 16);
            this.lblNama.TabIndex = 14;
            this.lblNama.Text = "Nama Bangun";
            this.lblNama.Click += new System.EventHandler(this.lblNama_Click);
            // 
            // lblTipe
            // 
            this.lblTipe.AutoSize = true;
            this.lblTipe.Location = new System.Drawing.Point(20, 162);
            this.lblTipe.Name = "lblTipe";
            this.lblTipe.Size = new System.Drawing.Size(35, 16);
            this.lblTipe.TabIndex = 15;
            this.lblTipe.Text = "Tipe";
            // 
            // lblSisi
            // 
            this.lblSisi.AutoSize = true;
            this.lblSisi.Location = new System.Drawing.Point(20, 220);
            this.lblSisi.Name = "lblSisi";
            this.lblSisi.Size = new System.Drawing.Size(29, 16);
            this.lblSisi.TabIndex = 16;
            this.lblSisi.Text = "Sisi";
            // 
            // lblPanjang
            // 
            this.lblPanjang.AutoSize = true;
            this.lblPanjang.Location = new System.Drawing.Point(20, 272);
            this.lblPanjang.Name = "lblPanjang";
            this.lblPanjang.Size = new System.Drawing.Size(57, 16);
            this.lblPanjang.TabIndex = 17;
            this.lblPanjang.Text = "Panjang";
            // 
            // lblLebar
            // 
            this.lblLebar.AutoSize = true;
            this.lblLebar.Location = new System.Drawing.Point(20, 331);
            this.lblLebar.Name = "lblLebar";
            this.lblLebar.Size = new System.Drawing.Size(42, 16);
            this.lblLebar.TabIndex = 18;
            this.lblLebar.Text = "Lebar";
            // 
            // lblJari
            // 
            this.lblJari.AutoSize = true;
            this.lblJari.Location = new System.Drawing.Point(20, 390);
            this.lblJari.Name = "lblJari";
            this.lblJari.Size = new System.Drawing.Size(51, 16);
            this.lblJari.TabIndex = 19;
            this.lblJari.Text = "Jari-jari";
            // 
            // txtNama
            // 
            this.txtNama.Location = new System.Drawing.Point(149, 99);
            this.txtNama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(180, 22);
            this.txtNama.TabIndex = 20;
            // 
            // txtSisi
            // 
            this.txtSisi.Location = new System.Drawing.Point(149, 217);
            this.txtSisi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSisi.Name = "txtSisi";
            this.txtSisi.Size = new System.Drawing.Size(180, 22);
            this.txtSisi.TabIndex = 21;
            // 
            // txtPanjang
            // 
            this.txtPanjang.Location = new System.Drawing.Point(149, 263);
            this.txtPanjang.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPanjang.Name = "txtPanjang";
            this.txtPanjang.Size = new System.Drawing.Size(180, 22);
            this.txtPanjang.TabIndex = 22;
            this.txtPanjang.TextChanged += new System.EventHandler(this.txtPanjang_TextChanged);
            // 
            // txtLebar
            // 
            this.txtLebar.Location = new System.Drawing.Point(149, 327);
            this.txtLebar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtLebar.Name = "txtLebar";
            this.txtLebar.Size = new System.Drawing.Size(180, 22);
            this.txtLebar.TabIndex = 23;
            // 
            // txtJari
            // 
            this.txtJari.Location = new System.Drawing.Point(149, 386);
            this.txtJari.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtJari.Name = "txtJari";
            this.txtJari.Size = new System.Drawing.Size(180, 22);
            this.txtJari.TabIndex = 24;
            // 
            // cmbTipe
            // 
            this.cmbTipe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipe.Location = new System.Drawing.Point(149, 159);
            this.cmbTipe.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cmbTipe.Name = "cmbTipe";
            this.cmbTipe.Size = new System.Drawing.Size(180, 24);
            this.cmbTipe.TabIndex = 25;
            this.cmbTipe.SelectedIndexChanged += new System.EventHandler(this.cmbTipe_SelectedIndexChanged);
            // 
            // btnTambah
            // 
            this.btnTambah.Location = new System.Drawing.Point(15, 503);
            this.btnTambah.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(75, 34);
            this.btnTambah.TabIndex = 26;
            this.btnTambah.Text = "Tambah";
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(96, 503);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 34);
            this.btnEdit.TabIndex = 27;
            this.btnEdit.Text = "Edit";
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(177, 503);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(75, 34);
            this.btnHapus.TabIndex = 28;
            this.btnHapus.Text = "Hapus";
            // 
            // btnCari
            // 
            this.btnCari.Location = new System.Drawing.Point(841, 71);
            this.btnCari.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCari.Name = "btnCari";
            this.btnCari.Size = new System.Drawing.Size(55, 24);
            this.btnCari.TabIndex = 29;
            this.btnCari.Text = "Cari";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(350, 503);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 34);
            this.btnRefresh.TabIndex = 30;
            this.btnRefresh.Text = "Refresh";
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(646, 71);
            this.txtCari.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(180, 22);
            this.txtCari.TabIndex = 31;
            // 
            // dgvBangun
            // 
            this.dgvBangun.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBangun.Location = new System.Drawing.Point(447, 99);
            this.dgvBangun.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvBangun.Name = "dgvBangun";
            this.dgvBangun.RowHeadersWidth = 51;
            this.dgvBangun.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBangun.Size = new System.Drawing.Size(593, 380);
            this.dgvBangun.TabIndex = 32;
            this.dgvBangun.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBangun_CellClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 100);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(15, 16);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(512, 41);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "MANAJEMEN BANGUN GEOMETRI";
            // 
            // lblCari
            // 
            this.lblCari.Location = new System.Drawing.Point(0, 0);
            this.lblCari.Name = "lblCari";
            this.lblCari.Size = new System.Drawing.Size(100, 23);
            this.lblCari.TabIndex = 0;
            // 
            // lblPageSize
            // 
            this.lblPageSize.AutoSize = true;
            this.lblPageSize.Location = new System.Drawing.Point(19, 459);
            this.lblPageSize.Name = "lblPageSize";
            this.lblPageSize.Size = new System.Drawing.Size(71, 16);
            this.lblPageSize.TabIndex = 3;
            this.lblPageSize.Text = "Tampilkan";
            this.lblPageSize.Click += new System.EventHandler(this.lblPageSize_Click);
            // 
            // lblTotalData
            // 
            this.lblTotalData.AutoSize = true;
            this.lblTotalData.Location = new System.Drawing.Point(461, 566);
            this.lblTotalData.Name = "lblTotalData";
            this.lblTotalData.Size = new System.Drawing.Size(86, 16);
            this.lblTotalData.TabIndex = 11;
            this.lblTotalData.Text = "Total Data : 0";
            this.lblTotalData.Click += new System.EventHandler(this.lblTotalData_Click);
            // 
            // lblTotalLuas
            // 
            this.lblTotalLuas.AutoSize = true;
            this.lblTotalLuas.Location = new System.Drawing.Point(725, 569);
            this.lblTotalLuas.Name = "lblTotalLuas";
            this.lblTotalLuas.Size = new System.Drawing.Size(86, 16);
            this.lblTotalLuas.TabIndex = 12;
            this.lblTotalLuas.Text = "Total Luas : 0";
            // 
            // lblTotalKeliling
            // 
            this.lblTotalKeliling.AutoSize = true;
            this.lblTotalKeliling.Location = new System.Drawing.Point(923, 569);
            this.lblTotalKeliling.Name = "lblTotalKeliling";
            this.lblTotalKeliling.Size = new System.Drawing.Size(100, 16);
            this.lblTotalKeliling.TabIndex = 13;
            this.lblTotalKeliling.Text = "Total Keliling : 0";
            // 
            // cbFilter
            // 
            this.cbFilter.Location = new System.Drawing.Point(447, 71);
            this.cbFilter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(180, 24);
            this.cbFilter.TabIndex = 2;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // cbPageSize
            // 
            this.cbPageSize.Location = new System.Drawing.Point(149, 455);
            this.cbPageSize.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbPageSize.Name = "cbPageSize";
            this.cbPageSize.Size = new System.Drawing.Size(180, 24);
            this.cbPageSize.TabIndex = 4;
            this.cbPageSize.SelectedIndexChanged += new System.EventHandler(this.cbPageSize_SelectedIndexChanged);
            // 
            // btnSortNama
            // 
            this.btnSortNama.Location = new System.Drawing.Point(217, 551);
            this.btnSortNama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSortNama.Name = "btnSortNama";
            this.btnSortNama.Size = new System.Drawing.Size(100, 34);
            this.btnSortNama.TabIndex = 5;
            this.btnSortNama.Text = "Sort Nama";
            // 
            // btnSortLuas
            // 
            this.btnSortLuas.Location = new System.Drawing.Point(55, 551);
            this.btnSortLuas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSortLuas.Name = "btnSortLuas";
            this.btnSortLuas.Size = new System.Drawing.Size(100, 34);
            this.btnSortLuas.TabIndex = 6;
            this.btnSortLuas.Text = "Sort Luas";
            // 
            // btnPrev
            // 
            this.btnPrev.Location = new System.Drawing.Point(465, 490);
            this.btnPrev.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(75, 30);
            this.btnPrev.TabIndex = 8;
            this.btnPrev.Text = "Prev";
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(948, 490);
            this.btnNext.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(75, 30);
            this.btnNext.TabIndex = 10;
            this.btnNext.Text = "Next";
            // 
            // lblHalaman
            // 
            this.lblHalaman.AutoSize = true;
            this.lblHalaman.Location = new System.Drawing.Point(685, 481);
            this.lblHalaman.Name = "lblHalaman";
            this.lblHalaman.Size = new System.Drawing.Size(72, 16);
            this.lblHalaman.TabIndex = 9;
            this.lblHalaman.Text = "Halaman 1";
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(269, 503);
            this.btnReset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 34);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "Reset";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1567, 836);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.lblPageSize);
            this.Controls.Add(this.cbPageSize);
            this.Controls.Add(this.btnSortNama);
            this.Controls.Add(this.btnSortLuas);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.lblHalaman);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.lblTotalData);
            this.Controls.Add(this.lblTotalLuas);
            this.Controls.Add(this.lblTotalKeliling);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.lblTipe);
            this.Controls.Add(this.lblSisi);
            this.Controls.Add(this.lblPanjang);
            this.Controls.Add(this.lblLebar);
            this.Controls.Add(this.lblJari);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.txtSisi);
            this.Controls.Add(this.txtPanjang);
            this.Controls.Add(this.txtLebar);
            this.Controls.Add(this.txtJari);
            this.Controls.Add(this.cmbTipe);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnCari);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.dgvBangun);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Manajemen Bangun Geometri";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBangun)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        

        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblTipe;
        private System.Windows.Forms.Label lblSisi;
        private System.Windows.Forms.Label lblPanjang;
        private System.Windows.Forms.Label lblLebar;
        private System.Windows.Forms.Label lblJari;

        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.TextBox txtSisi;
        private System.Windows.Forms.TextBox txtPanjang;
        private System.Windows.Forms.TextBox txtLebar;
        private System.Windows.Forms.TextBox txtJari;
        private System.Windows.Forms.TextBox txtCari;

        private System.Windows.Forms.ComboBox cmbTipe;

        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnCari;
        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.DataGridView dgvBangun;
        private System.Windows.Forms.GroupBox groupBox1;

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblCari;
        private System.Windows.Forms.Label lblPageSize;

        private System.Windows.Forms.Label lblTotalData;
        private System.Windows.Forms.Label lblTotalLuas;
        private System.Windows.Forms.Label lblTotalKeliling;

        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.ComboBox cbPageSize;

        private System.Windows.Forms.Button btnSortNama;
        private System.Windows.Forms.Button btnSortLuas;

        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;

        private System.Windows.Forms.Label lblHalaman;

        private System.Windows.Forms.Button btnReset;
        #endregion
    }
}