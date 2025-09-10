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
    public partial class frmAlbuns : Form
    {
        public frmAlbuns()
        {
            InitializeComponent();
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            this.Hide();
            form.ShowDialog();
        }

        private void btn_exibeAlbuns_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=bd_musica; Uid=root; Pwd=root";
            string query = "Select cd_album, nm_album, ano_lancamento from album";

            using (MySqlConnection con = new MySqlConnection(conexao))
            {
                try
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dVG_exibeAlbuns.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }

            }
        }

        private void dVG_exibeAlbuns_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btn_vwAlbumAno_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=bd_musica; Uid=root; Pwd=root";
            string query = "select * from vw_album_por_ano;";

            using (MySqlConnection con = new MySqlConnection(conexao))
            {
                try
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dVG_exibeAlbuns.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }
    }
}
