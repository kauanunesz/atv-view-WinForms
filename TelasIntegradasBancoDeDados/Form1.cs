namespace TelasIntegradasBancoDeDados
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmArtistas exibeArtistas = new frmArtistas();
            this.Hide();
            exibeArtistas.ShowDialog();
        }

        private void btn_telaMusicas_Click(object sender, EventArgs e)
        {
            frmMusicas exibeMusicas = new frmMusicas();
            this.Hide();
            exibeMusicas.ShowDialog();
        }

        private void btn_telaAlbuns_Click(object sender, EventArgs e)
        {
            frmAlbuns exibeAlbuns = new frmAlbuns();
            this.Hide();
            exibeAlbuns.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {

        }

        private void bnt_mscalbmcantor_Click(object sender, EventArgs e)
        {
            frmalbunsmusicasartistas exibetudo = new frmalbunsmusicasartistas();
            this.Hide();
            exibetudo.ShowDialog();
        }
    }
}
