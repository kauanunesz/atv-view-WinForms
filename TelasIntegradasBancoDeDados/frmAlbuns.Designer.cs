namespace TelasIntegradasBancoDeDados
{
    partial class frmAlbuns
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dVG_exibeAlbuns = new DataGridView();
            btn_exibeAlbuns = new Button();
            btn_voltar = new Button();
            btn_vwAlbumAno = new Button();
            ((System.ComponentModel.ISupportInitialize)dVG_exibeAlbuns).BeginInit();
            SuspendLayout();
            // 
            // dVG_exibeAlbuns
            // 
            dVG_exibeAlbuns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dVG_exibeAlbuns.Location = new Point(113, 16);
            dVG_exibeAlbuns.Margin = new Padding(3, 2, 3, 2);
            dVG_exibeAlbuns.Name = "dVG_exibeAlbuns";
            dVG_exibeAlbuns.RowHeadersWidth = 51;
            dVG_exibeAlbuns.Size = new Size(454, 154);
            dVG_exibeAlbuns.TabIndex = 0;
            dVG_exibeAlbuns.CellContentClick += dVG_exibeAlbuns_CellContentClick;
            // 
            // btn_exibeAlbuns
            // 
            btn_exibeAlbuns.Font = new Font("Segoe UI", 14F);
            btn_exibeAlbuns.Location = new Point(149, 174);
            btn_exibeAlbuns.Margin = new Padding(3, 2, 3, 2);
            btn_exibeAlbuns.Name = "btn_exibeAlbuns";
            btn_exibeAlbuns.Size = new Size(378, 62);
            btn_exibeAlbuns.TabIndex = 1;
            btn_exibeAlbuns.Text = "Exibir Álbuns";
            btn_exibeAlbuns.UseVisualStyleBackColor = true;
            btn_exibeAlbuns.Click += btn_exibeAlbuns_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 14F);
            btn_voltar.Location = new Point(149, 307);
            btn_voltar.Margin = new Padding(3, 2, 3, 2);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(378, 62);
            btn_voltar.TabIndex = 2;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // btn_vwAlbumAno
            // 
            btn_vwAlbumAno.Font = new Font("Segoe UI", 14F);
            btn_vwAlbumAno.Location = new Point(149, 241);
            btn_vwAlbumAno.Margin = new Padding(3, 2, 3, 2);
            btn_vwAlbumAno.Name = "btn_vwAlbumAno";
            btn_vwAlbumAno.Size = new Size(378, 62);
            btn_vwAlbumAno.TabIndex = 3;
            btn_vwAlbumAno.Text = "Exibir quantidade de álbuns por ano";
            btn_vwAlbumAno.UseVisualStyleBackColor = true;
            btn_vwAlbumAno.Click += btn_vwAlbumAno_Click;
            // 
            // frmAlbuns
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 389);
            Controls.Add(btn_vwAlbumAno);
            Controls.Add(btn_voltar);
            Controls.Add(btn_exibeAlbuns);
            Controls.Add(dVG_exibeAlbuns);
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmAlbuns";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dVG_exibeAlbuns).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dVG_exibeAlbuns;
        private Button btn_exibeAlbuns;
        private Button btn_voltar;
        private Button btn_vwAlbumAno;
    }
}