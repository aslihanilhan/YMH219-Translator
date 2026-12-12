// YMH219 Çok Dilli Sözlük ve Çeviri Uygulaması
// YMH219 Cok Dilli Ceviri Uygulamasi
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi;

        public class DilSecenegi
        {
            public string Ad { get; set; }
            public string Kod { get; set; }
            public override string ToString() => Ad;
        }

        public Form1()
        {
            InitializeComponent();
            _ceviriServisi = new CeviriServisi();
            DilleriYukle();
        }

        private void DilleriYukle()
        {
            var diller = new List<DilSecenegi>
            {
                new DilSecenegi { Ad = "Türkçe", Kod = "tr" },
                new DilSecenegi { Ad = "İngilizce", Kod = "en" },
                new DilSecenegi { Ad = "Almanca", Kod = "de" },
                new DilSecenegi { Ad = "Fransızca", Kod = "fr" },
                new DilSecenegi { Ad = "İspanyolca", Kod = "es" },
                new DilSecenegi { Ad = "İtalyanca", Kod = "it" },
                new DilSecenegi { Ad = "Rusça", Kod = "ru" }
            };

            cmbKaynakDil.DataSource = new List<DilSecenegi>(diller);
            cmbHedefDil.DataSource = new List<DilSecenegi>(diller);

            cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbKaynakDil.SelectedIndex = 0;
            cmbHedefDil.SelectedIndex = 1;
        }

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKaynakMetin.Text))
            {
                MessageBox.Show("Lütfen çevrilecek bir metin giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var kaynak = (DilSecenegi)cmbKaynakDil.SelectedItem;
            var hedef = (DilSecenegi)cmbHedefDil.SelectedItem;

            try
            {
                btnCevir.Enabled = false;
                lblDurum.ForeColor = Color.Blue;
                lblDurum.Text = "Çevriliyor, lütfen bekleyin...";
                txtCeviriSonuc.Clear();

                string sonuc = await _ceviriServisi.CevirAsync(txtKaynakMetin.Text, kaynak.Kod, hedef.Kod);

                txtCeviriSonuc.Text = sonuc;
                lblDurum.ForeColor = Color.Green;
                lblDurum.Text = "Çeviri başarıyla tamamlandı.";
            }
            catch (Exception ex)
            {
                lblDurum.ForeColor = Color.Red;
                lblDurum.Text = "Hata oluştu!";
                MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void txtKaynakMetin_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}