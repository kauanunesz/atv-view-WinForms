namespace TelasIntegradasBancoDeDados
{
    partial class frmalbunsmusicasartistas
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
            dvg_albumartistamusica = new DataGridView();
            exb_albumnsartistasmusc = new Button();
            back_albumsmucisacanto = new Button();
            ((System.ComponentModel.ISupportInitialize)dvg_albumartistamusica).BeginInit();
            SuspendLayout();
            // 
            // dvg_albumartistamusica
            // 
            dvg_albumartistamusica.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvg_albumartistamusica.Location = new Point(189, 71);
            dvg_albumartistamusica.Name = "dvg_albumartistamusica";
            dvg_albumartistamusica.Size = new Size(402, 162);
            dvg_albumartistamusica.TabIndex = 0;
            // 
            // exb_albumnsartistasmusc
            // 
            exb_albumnsartistasmusc.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exb_albumnsartistasmusc.Location = new Point(266, 254);
            exb_albumnsartistasmusc.Name = "exb_albumnsartistasmusc";
            exb_albumnsartistasmusc.Size = new Size(248, 78);
            exb_albumnsartistasmusc.TabIndex = 1;
            exb_albumnsartistasmusc.Text = "Exibir";
            exb_albumnsartistasmusc.UseVisualStyleBackColor = true;
            exb_albumnsartistasmusc.Click += exb_albumnsartistasmusc_Click;
            // 
            // back_albumsmucisacanto
            // 
            back_albumsmucisacanto.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            back_albumsmucisacanto.Location = new Point(266, 352);
            back_albumsmucisacanto.Name = "back_albumsmucisacanto";
            back_albumsmucisacanto.Size = new Size(248, 67);
            back_albumsmucisacanto.TabIndex = 2;
            back_albumsmucisacanto.Text = "Voltar";
            back_albumsmucisacanto.UseVisualStyleBackColor = true;
            back_albumsmucisacanto.Click += back_albumsmucisacanto_Click;
            // 
            // frmalbunsmusicasartistas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(back_albumsmucisacanto);
            Controls.Add(exb_albumnsartistasmusc);
            Controls.Add(dvg_albumartistamusica);
            Name = "frmalbunsmusicasartistas";
            Text = "frmalbunsmusicasartistas";
            ((System.ComponentModel.ISupportInitialize)dvg_albumartistamusica).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dvg_albumartistamusica;
        private Button exb_albumnsartistasmusc;
        private Button back_albumsmucisacanto;
    }
}