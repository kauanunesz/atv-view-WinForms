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
    public partial class frmMusicas : Form
    {
        public frmMusicas()
        {
            InitializeComponent();
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            this.Hide();
            form.ShowDialog();
        }

        private void bnt_vwmsc200_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=bd_musica; Uid=root; Pwd=root";
            string query = "Select * from vw_musicasbf2000";

            using (MySqlConnection con = new MySqlConnection(conexao))
            {
                try
                {
                    con.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dGV_musicas.DataSource = dt;
                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show("Erro: " + ex.Message);
                    }
                }

            }
        }
    }
}