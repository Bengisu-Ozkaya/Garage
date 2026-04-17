using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Proje2
{
    public partial class Form2 : Form
    {
        private Database db = new Database();
        private Form1 form1;
        public Form2(Form1 gelen)
        {
            InitializeComponent();
            form1 = gelen;
        }

        private void addGarage_Click(object sender, EventArgs e)
        {
            string marka = txtMarka.Text.Trim();
            string model = txtModel.Text.Trim();
            string yil = txtYil.Text.Trim();
            string renk = txtRenk.Text.Trim();

            if (string.IsNullOrEmpty(marka) || string.IsNullOrEmpty(model) ||
                string.IsNullOrEmpty(yil) || string.IsNullOrEmpty(renk))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı");
                return;
            }

            if (db.AracEkle(marka, model, yil, renk))
            {
                MessageBox.Show("Araç başarıyla eklendi!", "Başarılı");
                form1.AraclariYukle(); // Form1'deki listeyi güncelle
                form1.Show();
                this.Close();
            }
        }

    }
}
