using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace KalkulatorGeometri
{
    public partial class Form1 : Form
    {
        struct RiwayatBangun
        {
            public string NamaBangun;
            public double Luas;
            public double Keliling;
            public double Volume;

            public override string ToString()
            {
                return $"{NamaBangun} | Luas = {Luas:F2} | Keliling = {Keliling:F2} | Volume = {Volume:F2}";
            }
        }

        List<RiwayatBangun> riwayat = new List<RiwayatBangun>();

        public Form1()
        {
            InitializeComponent();

            cmbBangun.SelectedIndex = 0;

            btnHitung.Click += btnHitung_Click;
            btnSort.Click += btnSort_Click;
            cmbBangun.SelectedIndexChanged += cmbBangun_SelectedIndexChanged;

            UpdateLabelInput();
        }

        private void cmbBangun_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateLabelInput();
        }

        private void UpdateLabelInput()
        {
            string bangun = cmbBangun.Text;

            lblInput1.Visible = true;
            lblInput2.Visible = true;
            lblInput3.Visible = true;

            txtInput1.Visible = true;
            txtInput2.Visible = true;
            txtInput3.Visible = true;

            switch (bangun)
            {
                case "Persegi":
                    lblInput1.Text = "Sisi";
                    lblInput2.Visible = false;
                    txtInput2.Visible = false;
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    break;

                case "Persegi Panjang":
                    lblInput1.Text = "Panjang";
                    lblInput2.Text = "Lebar";
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    break;

                case "Lingkaran":
                    lblInput1.Text = "Jari-jari";
                    lblInput2.Visible = false;
                    txtInput2.Visible = false;
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    break;

                case "Segitiga":
                    lblInput1.Text = "Alas";
                    lblInput2.Text = "Tinggi";
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    break;

                case "Kubus":
                    lblInput1.Text = "Sisi";
                    lblInput2.Visible = false;
                    txtInput2.Visible = false;
                    lblInput3.Visible = false;
                    txtInput3.Visible = false;
                    break;

                case "Balok":
                    lblInput1.Text = "Panjang";
                    lblInput2.Text = "Lebar";
                    lblInput3.Text = "Tinggi";
                    break;
            }
        }

        private bool Validasi(TextBox txt, out double nilai)
        {
            nilai = 0;

            if (!double.TryParse(txt.Text, out nilai))
            {
                MessageBox.Show("Input harus angka!");
                return false;
            }

            if (nilai <= 0)
            {
                MessageBox.Show("Input harus positif!");
                return false;
            }

            return true;
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            string bangun = cmbBangun.Text;

            double luas = 0;
            double keliling = 0;
            double volume = 0;

            double a, b, c;

            switch (bangun)
            {
                case "Persegi":
                    if (!Validasi(txtInput1, out a)) return;

                    luas = a * a;
                    keliling = 4 * a;
                    break;

                case "Persegi Panjang":
                    if (!Validasi(txtInput1, out a)) return;
                    if (!Validasi(txtInput2, out b)) return;

                    luas = a * b;
                    keliling = 2 * (a + b);
                    break;

                case "Lingkaran":
                    if (!Validasi(txtInput1, out a)) return;

                    luas = Math.PI * a * a;
                    keliling = 2 * Math.PI * a;
                    break;

                case "Segitiga":
                    if (!Validasi(txtInput1, out a)) return;
                    if (!Validasi(txtInput2, out b)) return;

                    luas = 0.5 * a * b;
                    break;

                case "Kubus":
                    if (!Validasi(txtInput1, out a)) return;

                    luas = 6 * a * a;
                    volume = a * a * a;
                    break;

                case "Balok":
                    if (!Validasi(txtInput1, out a)) return;
                    if (!Validasi(txtInput2, out b)) return;
                    if (!Validasi(txtInput3, out c)) return;

                    luas = 2 * ((a * b) + (a * c) + (b * c));
                    volume = a * b * c;
                    break;
            }

            lblHasil.Text =
                $"Bangun : {bangun}\n" +
                $"Luas : {luas:F2}\n" +
                $"Keliling : {keliling:F2}\n" +
                $"Volume : {volume:F2}";

            RiwayatBangun data = new RiwayatBangun
            {
                NamaBangun = bangun,
                Luas = luas,
                Keliling = keliling,
                Volume = volume
            };

            riwayat.Add(data);

            TampilkanRiwayat();
        }

        private void TampilkanRiwayat()
        {
            lstRiwayat.Items.Clear();

            foreach (var item in riwayat)
            {
                lstRiwayat.Items.Add(item);
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            riwayat = riwayat.OrderBy(x => x.Luas).ToList();

            TampilkanRiwayat();

            MessageBox.Show("Riwayat berhasil diurutkan berdasarkan luas.");
        }
    }
}