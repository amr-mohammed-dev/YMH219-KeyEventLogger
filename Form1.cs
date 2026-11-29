namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        bool kayitAktif = false;

        public Form1()
        {
            InitializeComponent();

            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += BtnDurdur_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKaydet.Click += BtnKaydet_Click;
            this.KeyDown += Form1_KeyDown;

            DurumGuncelle();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void DurumGuncelle()
        {
            if (kayitAktif)
            {
                lblDurum.Text = "Durum: Kayıt Aktif";
                lblDurum.ForeColor = Color.Green;
            }
            else
            {
                lblDurum.Text = "Durum: Durduruldu";
                lblDurum.ForeColor = Color.Red;
            }
        }

        private void BtnBaslat_Click(object? sender, EventArgs e)
        {
            kayitAktif = true;
            DurumGuncelle();
        }

        private void BtnDurdur_Click(object? sender, EventArgs e)
        {
            kayitAktif = false;
            DurumGuncelle();
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!kayitAktif)
                return;

            string satir = DateTime.Now.ToString("HH:mm:ss.fff") + " - " + e.KeyCode + " tuşuna basıldı";
            lstKayitlar.Items.Add(satir);
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (lstKayitlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok!");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
            dialog.FileName = "tus_kayitlari";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    List<string> satirlar = new List<string>();
                    foreach (object item in lstKayitlar.Items)
                        satirlar.Add(item.ToString() ?? "");

                    File.WriteAllLines(dialog.FileName, satirlar);
                    MessageBox.Show("Kayıtlar dosyaya kaydedildi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Kayıt hatası: " + ex.Message);
                }
            }
        }
    }
}