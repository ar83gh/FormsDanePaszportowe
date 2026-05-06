namespace Forms_DanePaszportowe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtBxNumer_TextChanged(object sender, EventArgs e)
        {
            if (txtBxNumer.Text == "111")
            {

                picBxOsoba.Image = Properties.Resources._111_zdjecie;
                picBxOdcisk.Image = Properties.Resources._111_odcisk;
            }
            if(txtBxNumer.Text == "222")
            {

                picBxOsoba.Image = Properties.Resources._222_zdjecie;
                picBxOdcisk.Image = Properties.Resources._222_odcisk;
            }

            if(txtBxNumer.Text == "333")
            {
                picBxOsoba.Image = Properties.Resources._333_zdjecie;
                picBxOdcisk.Image = Properties.Resources._333_odcisk;
            }

            if(txtBxNumer.Text != "111" && txtBxNumer.Text != "222" && txtBxNumer.Text != "333")
            {
                picBxOsoba.Image = null;
                picBxOdcisk.Image = null;
            }
        }

        private void txtBoxImie_TextChanged(object sender, EventArgs e){}

        private void txtBoxNazwisko_TextChanged(object sender, EventArgs e){}

        private void radioBtnNieb_CheckedChanged(object sender, EventArgs e){}

        private void radioBtnZiel_CheckedChanged(object sender, EventArgs e){}

        private void radioBtnPiw_CheckedChanged(object sender, EventArgs e){}

        private void picBxOsoba_Click(object sender, EventArgs e){}

        private void picBxOdcisk_Click(object sender, EventArgs e){}

        private void btnOK_Click(object sender, EventArgs e)
        {
            string kolorOczu = "";

            if (radioBtnNieb.Checked)
            {
                kolorOczu = "niebieskie";
            }

            if (radioBtnZiel.Checked)
            {
                kolorOczu = "zielone";
            }

            if (radioBtnPiw.Checked)
            {
                kolorOczu = "piwne";
            }

            MessageBox.Show($"{txtBoxImie.Text} {txtBoxNazwisko.Text} kolor oczu {kolorOczu}");
        }
    }
}
