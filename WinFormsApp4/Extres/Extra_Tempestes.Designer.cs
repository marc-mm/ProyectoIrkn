namespace WinFormsApp4
{
    partial class Extra_Tempestes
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
            components = new System.ComponentModel.Container();
            pictureMapa = new PictureBox();
            labelNova = new Label();
            labelRadi = new Label();
            textBoxRadi = new TextBox();
            labelVelocitat = new Label();
            textBoxVelocitat = new TextBox();
            labelRumb = new Label();
            textBoxRumb = new TextBox();
            labelAjudaDades = new Label();
            listBoxTempestes = new ListBox();
            buttonEsborrar = new Button();
            labelResultat = new Label();
            tablaAfectats = new DataGridView();
            buttonProposar = new Button();
            labelMinut = new Label();
            buttonReproduir = new Button();
            trackBarMinut = new TrackBar();
            buttonTancar = new Button();
            timerReproduir = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureMapa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tablaAfectats).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarMinut).BeginInit();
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
            // labelNova
            //
            labelNova.AutoSize = true;
            labelNova.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelNova.Location = new Point(586, 12);
            labelNova.Name = "labelNova";
            labelNova.Size = new Size(480, 19);
            labelNova.TabIndex = 1;
            labelNova.Text = "Nova tempesta: escriu-ne les dades i clica al mapa on la vols posar";
            //
            // labelRadi
            //
            labelRadi.AutoSize = true;
            labelRadi.Location = new Point(586, 45);
            labelRadi.Name = "labelRadi";
            labelRadi.Size = new Size(33, 15);
            labelRadi.TabIndex = 2;
            labelRadi.Text = "Radi:";
            //
            // textBoxRadi
            //
            textBoxRadi.Location = new Point(626, 42);
            textBoxRadi.Name = "textBoxRadi";
            textBoxRadi.Size = new Size(55, 23);
            textBoxRadi.TabIndex = 3;
            textBoxRadi.Text = "60";
            //
            // labelVelocitat
            //
            labelVelocitat.AutoSize = true;
            labelVelocitat.Location = new Point(696, 45);
            labelVelocitat.Name = "labelVelocitat";
            labelVelocitat.Size = new Size(58, 15);
            labelVelocitat.TabIndex = 4;
            labelVelocitat.Text = "Velocitat:";
            //
            // textBoxVelocitat
            //
            textBoxVelocitat.Location = new Point(760, 42);
            textBoxVelocitat.Name = "textBoxVelocitat";
            textBoxVelocitat.Size = new Size(55, 23);
            textBoxVelocitat.TabIndex = 5;
            textBoxVelocitat.Text = "0";
            //
            // labelRumb
            //
            labelRumb.AutoSize = true;
            labelRumb.Location = new Point(830, 45);
            labelRumb.Name = "labelRumb";
            labelRumb.Size = new Size(84, 15);
            labelRumb.TabIndex = 6;
            labelRumb.Text = "Rumb (graus):";
            //
            // textBoxRumb
            //
            textBoxRumb.Location = new Point(920, 42);
            textBoxRumb.Name = "textBoxRumb";
            textBoxRumb.Size = new Size(55, 23);
            textBoxRumb.TabIndex = 7;
            textBoxRumb.Text = "90";
            //
            // labelAjudaDades
            //
            labelAjudaDades.ForeColor = Color.DimGray;
            labelAjudaDades.Location = new Point(586, 72);
            labelAjudaDades.Name = "labelAjudaDades";
            labelAjudaDades.Size = new Size(550, 18);
            labelAjudaDades.TabIndex = 8;
            labelAjudaDades.Text = "Velocitat 0 = tempesta fixa.  Rumb: 0 = nord, 90 = est, 180 = sud, 270 = oest.";
            //
            // listBoxTempestes
            //
            listBoxTempestes.ItemHeight = 15;
            listBoxTempestes.Location = new Point(586, 96);
            listBoxTempestes.Name = "listBoxTempestes";
            listBoxTempestes.Size = new Size(400, 94);
            listBoxTempestes.TabIndex = 9;
            //
            // buttonEsborrar
            //
            buttonEsborrar.Location = new Point(996, 96);
            buttonEsborrar.Name = "buttonEsborrar";
            buttonEsborrar.Size = new Size(140, 50);
            buttonEsborrar.TabIndex = 10;
            buttonEsborrar.Text = "Esborrar la tempesta seleccionada";
            buttonEsborrar.UseVisualStyleBackColor = true;
            buttonEsborrar.Click += buttonEsborrar_Click;
            //
            // labelResultat
            //
            labelResultat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelResultat.Location = new Point(586, 198);
            labelResultat.Name = "labelResultat";
            labelResultat.Size = new Size(550, 22);
            labelResultat.TabIndex = 11;
            //
            // tablaAfectats
            //
            tablaAfectats.AllowUserToAddRows = false;
            tablaAfectats.AllowUserToDeleteRows = false;
            tablaAfectats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablaAfectats.Location = new Point(586, 224);
            tablaAfectats.MultiSelect = false;
            tablaAfectats.Name = "tablaAfectats";
            tablaAfectats.ReadOnly = true;
            tablaAfectats.RowHeadersVisible = false;
            tablaAfectats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablaAfectats.Size = new Size(550, 170);
            tablaAfectats.TabIndex = 12;
            //
            // buttonProposar
            //
            buttonProposar.Location = new Point(586, 402);
            buttonProposar.Name = "buttonProposar";
            buttonProposar.Size = new Size(550, 40);
            buttonProposar.TabIndex = 13;
            buttonProposar.Text = "Proposar canvis de velocitat per esquivar les tempestes";
            buttonProposar.UseVisualStyleBackColor = true;
            buttonProposar.Click += buttonProposar_Click;
            //
            // labelMinut
            //
            labelMinut.Location = new Point(586, 454);
            labelMinut.Name = "labelMinut";
            labelMinut.Size = new Size(440, 18);
            labelMinut.TabIndex = 14;
            labelMinut.Text = "Minut 0 (mou la barra per veure on seran els avions i les tempestes)";
            //
            // buttonReproduir
            //
            buttonReproduir.Location = new Point(1036, 448);
            buttonReproduir.Name = "buttonReproduir";
            buttonReproduir.Size = new Size(100, 28);
            buttonReproduir.TabIndex = 15;
            buttonReproduir.Text = "▶ Reproduir";
            buttonReproduir.UseVisualStyleBackColor = true;
            buttonReproduir.Click += buttonReproduir_Click;
            //
            // trackBarMinut
            //
            trackBarMinut.Location = new Point(586, 480);
            trackBarMinut.Name = "trackBarMinut";
            trackBarMinut.Size = new Size(550, 45);
            trackBarMinut.TabIndex = 16;
            trackBarMinut.TickFrequency = 10;
            trackBarMinut.ValueChanged += trackBarMinut_ValueChanged;
            //
            // buttonTancar
            //
            buttonTancar.Location = new Point(586, 532);
            buttonTancar.Name = "buttonTancar";
            buttonTancar.Size = new Size(550, 40);
            buttonTancar.TabIndex = 17;
            buttonTancar.Text = "Tancar";
            buttonTancar.UseVisualStyleBackColor = true;
            buttonTancar.Click += buttonTancar_Click;
            //
            // timerReproduir
            //
            timerReproduir.Interval = 150;
            timerReproduir.Tick += timerReproduir_Tick;
            //
            // Extra_Tempestes
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1150, 584);
            Controls.Add(pictureMapa);
            Controls.Add(labelNova);
            Controls.Add(labelRadi);
            Controls.Add(textBoxRadi);
            Controls.Add(labelVelocitat);
            Controls.Add(textBoxVelocitat);
            Controls.Add(labelRumb);
            Controls.Add(textBoxRumb);
            Controls.Add(labelAjudaDades);
            Controls.Add(listBoxTempestes);
            Controls.Add(buttonEsborrar);
            Controls.Add(labelResultat);
            Controls.Add(tablaAfectats);
            Controls.Add(buttonProposar);
            Controls.Add(labelMinut);
            Controls.Add(buttonReproduir);
            Controls.Add(trackBarMinut);
            Controls.Add(buttonTancar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Extra_Tempestes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Eines avançades - Tempestes";
            Load += Extra_Tempestes_Load;
            ((System.ComponentModel.ISupportInitialize)pictureMapa).EndInit();
            ((System.ComponentModel.ISupportInitialize)tablaAfectats).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarMinut).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureMapa;
        private Label labelNova;
        private Label labelRadi;
        private TextBox textBoxRadi;
        private Label labelVelocitat;
        private TextBox textBoxVelocitat;
        private Label labelRumb;
        private TextBox textBoxRumb;
        private Label labelAjudaDades;
        private ListBox listBoxTempestes;
        private Button buttonEsborrar;
        private Label labelResultat;
        private DataGridView tablaAfectats;
        private Button buttonProposar;
        private Label labelMinut;
        private Button buttonReproduir;
        private TrackBar trackBarMinut;
        private Button buttonTancar;
        private System.Windows.Forms.Timer timerReproduir;
    }
}
