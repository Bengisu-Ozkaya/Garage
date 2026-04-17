using System.Windows.Forms;

namespace Proje2
{
    public partial class Form1 : Form
    {
        private Database db = new Database();
        public Form1()
        {
            InitializeComponent();
            db.VeritabaniniOlustur();
            AraclariYukle();
        }

        public void AraclariYukle()
        {
            if(lstCar.Items.Count == 0)
            {
                string uyariMetni = "Garajýnýz Boþ...";
                lstCar.Items.Add(uyariMetni);
            }
            else
            {
                lstCar.Items.Clear();
                var araclar = db.AraclariGetir();
                foreach (var arac in araclar)
                {
                    lstCar.Items.Add(arac);
                }

            }

        }
    
        private void addCarButton_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(this);
            form2.Show();
            this.Hide();
        }
    }
}
