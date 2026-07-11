using System;
using System.Data;
using System.Windows.Forms;
using MySqlConnector;
namespace GeometriApp
{
    public partial class Form1 : Form
    {
        string connStr = "server=localhost;database=geometri;uid=root;pwd=;";
        MySqlConnection conn;

        int idBangun = 0;
        int currentPage = 1;
        int pageSize = 5;

        public Form1()
        {
            InitializeComponent();

            txtSisi.KeyPress += HanyaAngka;
            txtPanjang.KeyPress += HanyaAngka;
            txtLebar.KeyPress += HanyaAngka;
            txtJari.KeyPress += HanyaAngka;
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            this.btnCari.Click += new System.EventHandler(this.btnCari_Click);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            this.btnSortNama.Click += new System.EventHandler(this.btnSortNama_Click);
            this.btnSortLuas.Click += new System.EventHandler(this.btnSortLuas_Click);
            txtSisi.TextChanged += (s, e) => HitungOtomatis();
            txtPanjang.TextChanged += (s, e) => HitungOtomatis();
            txtLebar.TextChanged += (s, e) => HitungOtomatis();
            txtJari.TextChanged += (s, e) => HitungOtomatis();

            conn = new MySqlConnection(connStr);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbTipe.Items.Add("Persegi");
            cmbTipe.Items.Add("Persegi Panjang");
            cmbTipe.Items.Add("Lingkaran");

            cbFilter.Items.Add("Semua");
            cbFilter.Items.Add("Persegi");
            cbFilter.Items.Add("Persegi Panjang");
            cbFilter.Items.Add("Lingkaran");

            cbFilter.SelectedIndex = 0;

            cbPageSize.Items.Add("5");
            cbPageSize.Items.Add("10");
            cbPageSize.Items.Add("15");
            cbPageSize.Items.Add("20");
            cbPageSize.Items.Add("Semua");

            cbPageSize.SelectedIndex = 0;
            dgvBangun.CellClick += dgvBangun_CellClick;
            lblHalaman.Text = "Halaman 1";
            this.Text = "Aplikasi Geometri";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                int offset = (currentPage - 1) * pageSize;

                string sql = @"SELECT *
                       FROM bangun_geometri
                       ORDER BY id DESC
                       LIMIT @limit OFFSET @offset";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@limit", pageSize);
                    cmd.Parameters.AddWithValue("@offset", offset);

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvBangun.AutoGenerateColumns = true;
                        dgvBangun.DataSource = dt;
                        dgvBangun.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgvBangun.ClearSelection();

                        lblHalaman.Text = $"Halaman {currentPage}";
                    }
                }

                HitungStatistik();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat data.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void ResetForm()
        {
            idBangun = 0;

            txtNama.Clear();
            txtSisi.Clear();
            txtPanjang.Clear();
            txtLebar.Clear();
            txtJari.Clear();
            txtCari.Clear();

            cmbTipe.SelectedIndex = -1;

            txtNama.Focus();
        }

        private void HitungStatistik()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string sql = @"SELECT 
                        COUNT(*) AS jumlah,
                        IFNULL(SUM(luas),0) AS totalLuas,
                        IFNULL(SUM(keliling),0) AS totalKeliling
                       FROM bangun_geometri";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        lblTotalData.Text = $"Total Data : {rd["jumlah"]}";
                        lblTotalLuas.Text = $"Total Luas : {Convert.ToDouble(rd["totalLuas"]):N2}";
                        lblTotalKeliling.Text = $"Total Keliling : {Convert.ToDouble(rd["totalKeliling"]):N2}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menghitung statistik.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }


        private double LuasBangun()
        {
            double sisi = 0;
            double panjang = 0;
            double lebar = 0;
            double jari = 0;

            double.TryParse(txtSisi.Text, out sisi);
            double.TryParse(txtPanjang.Text, out panjang);
            double.TryParse(txtLebar.Text, out lebar);
            double.TryParse(txtJari.Text, out jari);

            switch (cmbTipe.Text)
            {
                case "Persegi":
                    return sisi * sisi;

                case "Persegi Panjang":
                    return panjang * lebar;

                case "Lingkaran":
                    return Math.PI * jari * jari;

                default:
                    return 0;
            }
        }


        private double KelilingBangun()
        {
            double sisi = 0;
            double panjang = 0;
            double lebar = 0;
            double jari = 0;

            double.TryParse(txtSisi.Text, out sisi);
            double.TryParse(txtPanjang.Text, out panjang);
            double.TryParse(txtLebar.Text, out lebar);
            double.TryParse(txtJari.Text, out jari);

            switch (cmbTipe.Text)
            {
                case "Persegi":
                    return 4 * sisi;

                case "Persegi Panjang":
                    return 2 * (panjang + lebar);

                case "Lingkaran":
                    return 2 * Math.PI * jari;

                default:
                    return 0;
            }
        }

        private bool ValidasiAngka(TextBox txt, string namaField)
        {
            if (!string.IsNullOrWhiteSpace(txt.Text))
            {
                if (!double.TryParse(txt.Text, out _))
                {
                    MessageBox.Show(namaField + " harus berupa angka.");
                    txt.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool DataDipilih()
        {
            if (idBangun == 0)
            {
                MessageBox.Show("Silakan pilih data terlebih dahulu.");
                return false;
            }

            return true;
        }


        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama bangun belum diisi.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            if (cmbTipe.SelectedIndex == -1)
            {
                MessageBox.Show("Silakan pilih tipe bangun.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbTipe.Focus();
                return;
            }

            if (!ValidasiAngka(txtSisi, "Sisi")) return;
            if (!ValidasiAngka(txtPanjang, "Panjang")) return;
            if (!ValidasiAngka(txtLebar, "Lebar")) return;
            if (!ValidasiAngka(txtJari, "Jari-jari")) return;

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string sql = @"INSERT INTO bangun_geometri
                       (nama, tipe, sisi, panjang, lebar, jari, luas, keliling)
                       VALUES
                       (@nama, @tipe, @sisi, @panjang, @lebar, @jari, @luas, @keliling)";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    double.TryParse(txtSisi.Text, out double sisi);
                    double.TryParse(txtPanjang.Text, out double panjang);
                    double.TryParse(txtLebar.Text, out double lebar);
                    double.TryParse(txtJari.Text, out double jari);

                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@tipe", cmbTipe.Text);
                    cmd.Parameters.AddWithValue("@sisi", sisi);
                    cmd.Parameters.AddWithValue("@panjang", panjang);
                    cmd.Parameters.AddWithValue("@lebar", lebar);
                    cmd.Parameters.AddWithValue("@jari", jari);
                    cmd.Parameters.AddWithValue("@luas", LuasBangun());
                    cmd.Parameters.AddWithValue("@keliling", KelilingBangun());

                    int hasil = cmd.ExecuteNonQuery();

                    if (hasil > 0)
                    {
                        MessageBox.Show("Data berhasil ditambahkan.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        ResetForm();
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Data gagal ditambahkan.",
                            "Gagal",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!DataDipilih())
                return;

            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama bangun belum diisi.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }

            if (cmbTipe.SelectedIndex == -1)
            {
                MessageBox.Show("Silakan pilih tipe bangun.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                "Yakin ingin mengubah data ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            if (!ValidasiAngka(txtSisi, "Sisi")) return;
            if (!ValidasiAngka(txtPanjang, "Panjang")) return;
            if (!ValidasiAngka(txtLebar, "Lebar")) return;
            if (!ValidasiAngka(txtJari, "Jari-jari")) return;

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string sql = @"UPDATE bangun_geometri SET
                        nama=@nama,
                        tipe=@tipe,
                        sisi=@sisi,
                        panjang=@panjang,
                        lebar=@lebar,
                        jari=@jari,
                        luas=@luas,
                        keliling=@keliling
                       WHERE id=@id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    double.TryParse(txtSisi.Text, out double sisi);
                    double.TryParse(txtPanjang.Text, out double panjang);
                    double.TryParse(txtLebar.Text, out double lebar);
                    double.TryParse(txtJari.Text, out double jari);

                    cmd.Parameters.AddWithValue("@id", idBangun);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@tipe", cmbTipe.Text);
                    cmd.Parameters.AddWithValue("@sisi", sisi);
                    cmd.Parameters.AddWithValue("@panjang", panjang);
                    cmd.Parameters.AddWithValue("@lebar", lebar);
                    cmd.Parameters.AddWithValue("@jari", jari);
                    cmd.Parameters.AddWithValue("@luas", LuasBangun());
                    cmd.Parameters.AddWithValue("@keliling", KelilingBangun());

                    int hasil = cmd.ExecuteNonQuery();

                    if (hasil > 0)
                    {
                        MessageBox.Show("Data berhasil diubah.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        ResetForm();
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Data tidak ditemukan atau gagal diubah.",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }


        private void HanyaAngka(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }

            TextBox txt = sender as TextBox;

            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (!DataDipilih())
                return;

            DialogResult hasil = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus data ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil == DialogResult.No)
                return;

            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string sql = "DELETE FROM bangun_geometri WHERE id=@id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idBangun);

                    int rowAffected = cmd.ExecuteNonQuery();

                    if (rowAffected > 0)
                    {
                        MessageBox.Show(
                            "Data berhasil dihapus.",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        ResetForm();
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Data tidak ditemukan.",
                            "Peringatan",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan saat menghapus data.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string keyword = txtCari.Text.Trim();

                string sql = @"SELECT *
                       FROM bangun_geometri
                       WHERE nama LIKE @keyword
                          OR tipe LIKE @keyword
                       ORDER BY id DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvBangun.DataSource = dt;
                        dgvBangun.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgvBangun.ClearSelection();
                    }
                }

                HitungStatistik();

                if (((DataTable)dgvBangun.DataSource).Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Data tidak ditemukan.",
                        "Pencarian",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan saat mencari data.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            currentPage = 1;

            lblHalaman.Text = "Halaman 1";

            ResetForm();

            LoadData();
        }

        private void btnSortNama_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dgvBangun.DataSource;
            dt.DefaultView.Sort = "nama ASC";
        }

        private void btnSortLuas_Click(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dgvBangun.DataSource;
            dt.DefaultView.Sort = "luas DESC";
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                string sql = @"SELECT *
                       FROM bangun_geometri";

                if (cbFilter.Text != "Semua")
                {
                    sql += " WHERE tipe = @tipe";
                }

                sql += " ORDER BY id DESC";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    if (cbFilter.Text != "Semua")
                    {
                        cmd.Parameters.AddWithValue("@tipe", cbFilter.Text);
                    }

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvBangun.DataSource = dt;
                        dgvBangun.AutoGenerateColumns = true;
                        dgvBangun.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgvBangun.ClearSelection();
                    }
                }

                HitungStatistik();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan saat memfilter data.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private void cbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageSize.Text == "Semua")
            {
                pageSize = 1000;
            }
            else
            {
                pageSize = Convert.ToInt32(cbPageSize.Text);
            }

            currentPage = 1;
            lblHalaman.Text = "Halaman 1";

            LoadData();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            currentPage++;

            lblHalaman.Text = "Halaman " + currentPage;

            LoadData();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;

                lblHalaman.Text = "Halaman " + currentPage;

                LoadData();
            }
        }

        private void dgvBangun_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvBangun.Rows[e.RowIndex];

            object idVal = row.Cells["id"].Value;

            if (idVal == null || idVal == DBNull.Value)
            {
                idBangun = 0;
            }
            else
            {
                idBangun = Convert.ToInt32(idVal);
            }

            txtNama.Text = row.Cells["nama"].Value?.ToString() ?? "";
            cmbTipe.Text = row.Cells["tipe"].Value?.ToString() ?? "";
            txtSisi.Text = row.Cells["sisi"].Value?.ToString() ?? "";
            txtPanjang.Text = row.Cells["panjang"].Value?.ToString() ?? "";
            txtLebar.Text = row.Cells["lebar"].Value?.ToString() ?? "";
            txtJari.Text = row.Cells["jari"].Value?.ToString() ?? "";
        }

        private void cmbTipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSisi.Enabled = false;
            txtPanjang.Enabled = false;
            txtLebar.Enabled = false;
            txtJari.Enabled = false;

            txtSisi.Clear();
            txtPanjang.Clear();
            txtLebar.Clear();
            txtJari.Clear();

            switch (cmbTipe.Text)
            {
                case "Persegi":
                    txtSisi.Enabled = true;
                    txtSisi.Focus();
                    break;

                case "Persegi Panjang":
                    txtPanjang.Enabled = true;
                    txtLebar.Enabled = true;
                    txtPanjang.Focus();
                    break;

                case "Lingkaran":
                    txtJari.Enabled = true;
                    txtJari.Focus();
                    break;
            }
        }
        private void HitungOtomatis()
        {
            try
            {
                double luas = LuasBangun();
                double keliling = KelilingBangun();

                // Ganti dengan label yang sesuai jika Anda memiliki
                // lblLuas dan lblKeliling.
            }
            catch
            {

            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
            LoadData();
        }

        private void lblFilter_Click(object sender, EventArgs e)
        {
            // Label click intentionally left empty. Designer hooked event; no action required.
        }

        private void lblPageSize_Click(object sender, EventArgs e)
        {
            // Label click intentionally left empty. Designer hooked event; no action required.
        }

        private void lblTotalData_Click(object sender, EventArgs e)
        {

        }

       

        private void lblNama_Click(object sender, EventArgs e)
        {

        }

        private void txtPanjang_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
