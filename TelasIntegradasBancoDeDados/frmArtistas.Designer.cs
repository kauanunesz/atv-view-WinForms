namespace TelasIntegradasBancoDeDados
{
    partial class frmArtistas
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
            btn_exibeArtistas = new Button();
            btn_voltar = new Button();
            dVG_exibeArtistas = new DataGridView();
            btn_vwBandas20Anos = new Button();
            ((System.ComponentModel.ISupportInitialize)dVG_exibeArtistas).BeginInit();
            SuspendLayout();
            // 
            // btn_exibeArtistas
            // 
            btn_exibeArtistas.Font = new Font("Segoe UI", 14F);
            btn_exibeArtistas.Location = new Point(203, 154);
            btn_exibeArtistas.Margin = new Padding(3, 2, 3, 2);
            btn_exibeArtistas.Name = "btn_exibeArtistas";
            btn_exibeArtistas.Size = new Size(276, 53);
            btn_exibeArtistas.TabIndex = 0;
            btn_exibeArtistas.Text = "Exibir Artistas";
            btn_exibeArtistas.UseVisualStyleBackColor = true;
            btn_exibeArtistas.Click += btn_exibeArtistas_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 14F);
            btn_voltar.Location = new Point(203, 274);
            btn_voltar.Margin = new Padding(3, 2, 3, 2);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(276, 53);
            btn_voltar.TabIndex = 1;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // dVG_exibeArtistas
            // 
            dVG_exibeArtistas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dVG_exibeArtistas.Location = new Point(137, 9);
            dVG_exibeArtistas.Margin = new Padding(3, 2, 3, 2);
            dVG_exibeArtistas.Name = "dVG_exibeArtistas";
            dVG_exibeArtistas.RowHeadersWidth = 51;
            dVG_exibeArtistas.Size = new Size(421, 141);
            dVG_exibeArtistas.TabIndex = 2;
            // 
            // btn_vwBandas20Anos
            // 
            btn_vwBandas20Anos.Font = new Font("Segoe UI", 14F);
            btn_vwBandas20Anos.Location = new Point(203, 211);
            btn_vwBandas20Anos.Margin = new Padding(3, 2, 3, 2);
            btn_vwBandas20Anos.Name = "btn_vwBandas20Anos";
            btn_vwBandas20Anos.Size = new Size(276, 61);
            btn_vwBandas20Anos.TabIndex = 3;
            btn_vwBandas20Anos.Text = "Exibe Bandas por mais de 20 anos";
            btn_vwBandas20Anos.UseVisualStyleBackColor = true;
            btn_vwBandas20Anos.Click += btn_vwBandas20Anos_Click;
            // 
            // frmArtistas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(btn_vwBandas20Anos);
            Controls.Add(dVG_exibeArtistas);
            Controls.Add(btn_voltar);
            Controls.Add(btn_exibeArtistas);
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmArtistas";
            Text = "frmArtistas";
            ((System.ComponentModel.ISupportInitialize)dVG_exibeArtistas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btn_exibeArtistas;
        private Button btn_voltar;
        private DataGridView dVG_exibeArtistas;
        private Button btn_vwBandas20Anos;
    }
}