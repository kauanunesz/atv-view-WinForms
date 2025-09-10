namespace TelasIntegradasBancoDeDados
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_telaArtistas = new Button();
            btn_telaAlbuns = new Button();
            btn_telaMusicas = new Button();
            bnt_mscalbmcantor = new Button();
            SuspendLayout();
            // 
            // btn_telaArtistas
            // 
            btn_telaArtistas.Font = new Font("Segoe UI", 15F);
            btn_telaArtistas.Location = new Point(181, 20);
            btn_telaArtistas.Margin = new Padding(3, 2, 3, 2);
            btn_telaArtistas.Name = "btn_telaArtistas";
            btn_telaArtistas.Size = new Size(352, 55);
            btn_telaArtistas.TabIndex = 0;
            btn_telaArtistas.Text = "Selecionar Artistas";
            btn_telaArtistas.UseVisualStyleBackColor = true;
            btn_telaArtistas.Click += button1_Click;
            // 
            // btn_telaAlbuns
            // 
            btn_telaAlbuns.Font = new Font("Segoe UI", 15F);
            btn_telaAlbuns.Location = new Point(181, 96);
            btn_telaAlbuns.Margin = new Padding(3, 2, 3, 2);
            btn_telaAlbuns.Name = "btn_telaAlbuns";
            btn_telaAlbuns.Size = new Size(352, 55);
            btn_telaAlbuns.TabIndex = 1;
            btn_telaAlbuns.Text = "Selecionar Álbuns";
            btn_telaAlbuns.UseVisualStyleBackColor = true;
            btn_telaAlbuns.Click += btn_telaAlbuns_Click;
            // 
            // btn_telaMusicas
            // 
            btn_telaMusicas.Font = new Font("Segoe UI", 15F);
            btn_telaMusicas.Location = new Point(181, 170);
            btn_telaMusicas.Margin = new Padding(3, 2, 3, 2);
            btn_telaMusicas.Name = "btn_telaMusicas";
            btn_telaMusicas.Size = new Size(352, 55);
            btn_telaMusicas.TabIndex = 2;
            btn_telaMusicas.Text = "Selecionar Músicas";
            btn_telaMusicas.UseVisualStyleBackColor = true;
            btn_telaMusicas.Click += btn_telaMusicas_Click;
            // 
            // bnt_mscalbmcantor
            // 
            bnt_mscalbmcantor.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bnt_mscalbmcantor.Location = new Point(183, 253);
            bnt_mscalbmcantor.Name = "bnt_mscalbmcantor";
            bnt_mscalbmcantor.Size = new Size(350, 52);
            bnt_mscalbmcantor.TabIndex = 3;
            bnt_mscalbmcantor.Text = "Selecionar Musicas Albuns e Artistas";
            bnt_mscalbmcantor.UseVisualStyleBackColor = true;
            bnt_mscalbmcantor.Click += bnt_mscalbmcantor_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(756, 431);
            Controls.Add(bnt_mscalbmcantor);
            Controls.Add(btn_telaMusicas);
            Controls.Add(btn_telaAlbuns);
            Controls.Add(btn_telaArtistas);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_telaArtistas;
        private Button btn_telaAlbuns;
        private Button btn_telaMusicas;
        private Button bnt_mscalbmcantor;
    }
}
