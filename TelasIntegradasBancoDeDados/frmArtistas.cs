using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace TelasIntegradasBancoDeDados
{
    public partial class frmArtistas : Form
    {
        public frmArtistas()
        {
            InitializeComponent();
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            this.Hide();
            form.ShowDialog();
        }

        private void btn_exibeArtistas_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=bd_musica; Uid=root; Pwd=root";
            string query = "Select * from cantor";

            using (MySqlConnection con = new MySqlConnection(conexao))
            {
                try
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dVG_exibeArtistas.DataSource = dt;
                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show("Erro: " + ex.Message);
                    }
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btn_vwBandas20Anos_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=bd_musica; Uid=root; Pwd=root";
            string query = "Select * from vw_banda20anos";

            using (MySqlConnection con = new MySqlConnection(conexao))
            {
                try
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dVG_exibeArtistas.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }

            }
        }
    }
}
