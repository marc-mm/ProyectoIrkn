namespace WinFormsApp4
{
    partial class Extra_CrearVol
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
            pictureMapa = new PictureBox();
            labelTitol = new Label();
            labelAjuda = new Label();
            labelOrigen = new Label();
            labelDesti = new Label();
            labelId = new Label();
            textBoxId = new TextBox();
            labelCompanyia = new Label();
            comboCompanyia = new ComboBox();
            labelVelocitat = new Label();
            textBoxVelocitat = new TextBox();
            buttonAfegir = new Button();
            buttonEsborrar = new Button();
            labelVols = new Label();
            buttonTancar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureMapa).BeginInit();
            SuspendLayout();
            //
            // pictureMapa
            //
            pictureMapa.BackColor = Color.Black;
            pictureMapa.Cursor = Cursors.Cross;
            pictureMapa.Location = new Point(12, 12);
            pictureMapa.Name = "pictureMapa";
            pictureMapa.Size = new Size(560, 560);
            pictureMapa.TabIndex = 0;
            pictureMapa.TabStop = false;
            pictureMapa.Paint += pictureMapa_Paint;
            pictureMapa.MouseClick += pictureMapa_MouseClick;
            //
            // labelTitol
            //
            labelTitol.AutoSize = true;
            labelTitol.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitol.Location = new Point(586, 12);
            labelTitol.Name = "labelTitol";
            labelTitol.Size = new Size(220, 20);
            labelTitol.TabIndex = 1;
            labelTitol.Text = "Crear un vol clicant al mapa";
            //
            // labelAjuda
            //
            labelAjuda.Location = new Point(586, 42);
            labelAjuda.Name = "labelAjuda";
            labelAjuda.Size = new Size(300, 60);
            labelAjuda.TabIndex = 2;
            labelAjuda.Text = "1r clic: punt d'origen (verd).\n2n clic: punt de destí (vermell).\nUn altre clic torna a començar amb un origen nou.";
            //
            // labelOrigen
            //
            labelOrigen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelOrigen.Location = new Point(586, 110);
            labelOrigen.Name = "labelOrigen";
            labelOrigen.Size = new Size(300, 20);
            labelOrigen.TabIndex = 3;
            //
            // labelDesti
            //
            labelDesti.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelDesti.Location = new Point(586, 135);
            labelDesti.Name = "labelDesti";
            labelDesti.Size = new Size(300, 20);
            labelDesti.TabIndex = 4;
            //
            // labelId
            //
            labelId.AutoSize = true;
            labelId.Location = new Point(586, 178);
            labelId.Name = "labelId";
            labelId.Size = new Size(82, 15);
            labelId.TabIndex = 5;
            labelId.Text = "Identificador:";
            //
            // textBoxId
            //
            textBoxId.Location = new Point(690, 175);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(196, 23);
            textBoxId.TabIndex = 6;
            //
            // labelCompanyia
            //
            labelCompanyia.AutoSize = true;
            labelCompanyia.Location = new Point(586, 213);
            labelCompanyia.Name = "labelCompanyia";
            labelCompanyia.Size = new Size(70, 15);
            labelCompanyia.TabIndex = 7;
            labelCompanyia.Text = "Companyia:";
            //
            // comboCompanyia
            //
            comboCompanyia.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCompanyia.Location = new Point(690, 210);
            comboCompanyia.Name = "comboCompanyia";
            comboCompanyia.Size = new Size(196, 23);
            comboCompanyia.TabIndex = 8;
            //
            // labelVelocitat
            //
            labelVelocitat.AutoSize = true;
            labelVelocitat.Location = new Point(586, 248);
            labelVelocitat.Name = "labelVelocitat";
            labelVelocitat.Size = new Size(58, 15);
            labelVelocitat.TabIndex = 9;
            labelVelocitat.Text = "Velocitat:";
            //
            // textBoxVelocitat
            //
            textBoxVelocitat.Location = new Point(690, 245);
            textBoxVelocitat.Name = "textBoxVelocitat";
            textBoxVelocitat.Size = new Size(196, 23);
            textBoxVelocitat.TabIndex = 10;
            //
            // buttonAfegir
            //
            buttonAfegir.Location = new Point(586, 290);
            buttonAfegir.Name = "buttonAfegir";
            buttonAfegir.Size = new Size(300, 40);
            buttonAfegir.TabIndex = 11;
            buttonAfegir.Text = "Afegir el vol";
            buttonAfegir.UseVisualStyleBackColor = true;
            buttonAfegir.Click += buttonAfegir_Click;
            //
            // buttonEsborrar
            //
            buttonEsborrar.Location = new Point(586, 338);
            buttonEsborrar.Name = "buttonEsborrar";
            buttonEsborrar.Size = new Size(300, 40);
            buttonEsborrar.TabIndex = 12;
            buttonEsborrar.Text = "Esborrar els punts";
            buttonEsborrar.UseVisualStyleBackColor = true;
            buttonEsborrar.Click += buttonEsborrar_Click;
            //
            // labelVols
            //
            labelVols.Location = new Point(586, 395);
            labelVols.Name = "labelVols";
            labelVols.Size = new Size(300, 20);
            labelVols.TabIndex = 13;
            //
            // buttonTancar
            //
            buttonTancar.Location = new Point(586, 532);
            buttonTancar.Name = "buttonTancar";
            buttonTancar.Size = new Size(300, 40);
            buttonTancar.TabIndex = 14;
            buttonTancar.Text = "✖ Tancar";
            buttonTancar.UseVisualStyleBackColor = true;
            buttonTancar.Click += buttonTancar_Click;
            //
            // Extra_CrearVol
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(900, 584);
            Controls.Add(pictureMapa);
            Controls.Add(labelTitol);
            Controls.Add(labelAjuda);
            Controls.Add(labelOrigen);
            Controls.Add(labelDesti);
            Controls.Add(labelId);
            Controls.Add(textBoxId);
            Controls.Add(labelCompanyia);
            Controls.Add(comboCompanyia);
            Controls.Add(labelVelocitat);
            Controls.Add(textBoxVelocitat);
            Controls.Add(buttonAfegir);
            Controls.Add(buttonEsborrar);
            Controls.Add(labelVols);
            Controls.Add(buttonTancar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Extra_CrearVol";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Eines avançades - Crear vol al mapa";
            Load += Extra_CrearVol_Load;
            ((System.ComponentModel.ISupportInitialize)pictureMapa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureMapa;
        private Label labelTitol;
        private Label labelAjuda;
        private Label labelOrigen;
        private Label labelDesti;
        private Label labelId;
        private TextBox textBoxId;
        private Label labelCompanyia;
        private ComboBox comboCompanyia;
        private Label labelVelocitat;
        private TextBox textBoxVelocitat;
        private Button buttonAfegir;
        private Button buttonEsborrar;
        private Label labelVols;
        private Button buttonTancar;
    }
}
