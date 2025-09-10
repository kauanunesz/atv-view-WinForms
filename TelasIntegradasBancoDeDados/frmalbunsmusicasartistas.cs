using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TelasIntegradasBancoDeDados
{
    public partial class frmalbunsmusicasartistas : Form
    {
        public frmalbunsmusicasartistas()
        {
            InitializeComponent();
        }

        private void exb_albumnsartistasmusc_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=bd_musica; Uid=root; Pwd=root";
            string query = "Select * from vw_musicaalbumcantor";

            using (MySqlConnection con = new MySqlConnection(conexao))
            {
                try
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dvg_albumartistamusica.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }

            }

        }

        private void back_albumsmucisacanto_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            this.Hide();
            form.ShowDialog();
        }
    }
}
