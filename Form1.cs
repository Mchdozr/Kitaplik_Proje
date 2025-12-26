using System;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Data;

namespace Kitaplik_Proje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\kacma\\OneDrive\\Masaüstü\\Kitaplik.mdb");

        void Listele()
        {
            DataTable dt = new DataTable();
            OleDbDataAdapter da = new OleDbDataAdapter("Select * From Kitaplar", baglanti);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        string durum ;
        
        //silme
        private void button3_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut2 = new OleDbCommand("delete from Kitaplar where Kitapid=@p1", baglanti);
            komut2.Parameters.AddWithValue("@p1", idtxt.Text);
            komut2.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap Silindi");
            Listele();
        }

        private void btnlistele_Click(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnkaydet_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut1 = new OleDbCommand("insert into Kitaplar (KitapAd,Yazar,Sayfa,Tur,Durum) values (@p1,@p2,@p3,@p4,@p5)", baglanti);
            komut1.Parameters.AddWithValue("@p1", adtxt.Text);
            komut1.Parameters.AddWithValue("@p2", yzrtxt.Text);
            komut1.Parameters.AddWithValue("@p3", syftxt.Text);
            komut1.Parameters.AddWithValue("@p4", turcmbobox.Text);
            komut1.Parameters.AddWithValue("@p5", durum);
            komut1.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap Eklendi");
            Listele();
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            durum = "0";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            durum = "1";
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        //temizleme
        private void temizlebttn_Click(object sender, EventArgs e)
        {
            idtxt.Text = "";
            adtxt.Text = "";
            yzrtxt.Text = "";
            turcmbobox.Text = "";
            syftxt.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            baglanti.Open();
            OleDbCommand komut3 = new OleDbCommand("update Kitaplar set KitapAd=@p1,Yazar=@p2,Tur=@p3,Sayfa=@p4,Durum=@p5 where Kitapid=@p6 ", baglanti);
            komut3.Parameters.AddWithValue("@p1",adtxt.Text);
            komut3.Parameters.AddWithValue("@p2", yzrtxt.Text);
            komut3.Parameters.AddWithValue("@p3", turcmbobox.Text);
            komut3.Parameters.AddWithValue("@p4", syftxt.Text);
            if(radioButton1.Checked==true)
            {
                komut3.Parameters.AddWithValue("@p5", "0");
            }
            else
            {
                komut3.Parameters.AddWithValue("@p5", "1");
            }
            komut3.Parameters.AddWithValue("@p6", idtxt.Text);
            komut3.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Kitap Güncellendi");
            Listele();
        }
        //data grid viewden verileri çekme
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;

            idtxt.Text= dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            adtxt.Text= dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            yzrtxt.Text= dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            turcmbobox.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            syftxt.Text= dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            if (dataGridView1.Rows[secilen].Cells[5].Value.ToString() == "True")
            {
                radioButton2.Checked = true;
            }
            else
            {
                radioButton1.Checked = true;
            }
        }
    }
}
