namespace WinFormsApp4
{
    partial class Extra_Grafica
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
            labelA = new Label();
            comboA = new ComboBox();
            labelB = new Label();
            comboB = new ComboBox();
            pictureGrafica = new PictureBox();
            labelResultat = new Label();
            labelAjuda = new Label();
            buttonTancar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureGrafica).BeginInit();
            SuspendLayout();
            //
            // labelA
            //
            labelA.AutoSize = true;
            labelA.Location = new Point(12, 17);
            labelA.Name = "labelA";
            labelA.Size = new Size(39, 15);
            labelA.TabIndex = 0;
            labelA.Text = "Vol A:";
            //
            // comboA
            //
            comboA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboA.Location = new Point(60, 13);
            comboA.Name = "comboA";
            comboA.Size = new Size(150, 23);
            comboA.TabIndex = 1;
            comboA.SelectedIndexChanged += combo_SelectedIndexChanged;
            //
            // labelB
            //
            labelB.AutoSize = true;
            labelB.Location = new Point(240, 17);
            labelB.Name = "labelB";
            labelB.Size = new Size(38, 15);
            labelB.TabIndex = 2;
            labelB.Text = "Vol B:";
            //
            // comboB
            //
            comboB.DropDownStyle = ComboBoxStyle.DropDownList;
            comboB.Location = new Point(288, 13);
            comboB.Name = "comboB";
            comboB.Size = new Size(150, 23);
            comboB.TabIndex = 3;
            comboB.SelectedIndexChanged += combo_SelectedIndexChanged;
            //
            // pictureGrafica
            //
            pictureGrafica.BackColor = Color.Black;
            pictureGrafica.Location = new Point(12, 48);
            pictureGrafica.Name = "pictureGrafica";
            pictureGrafica.Size = new Size(876, 440);
            pictureGrafica.TabIndex = 4;
            pictureGrafica.TabStop = false;
            pictureGrafica.Paint += pictureGrafica_Paint;
            //
            // labelResultat
            //
            labelResultat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelResultat.Location = new Point(12, 496);
            labelResultat.Name = "labelResultat";
            labelResultat.Size = new Size(876, 45);
            labelResultat.TabIndex = 5;
            //
            // labelAjuda
            //
            labelAjuda.Location = new Point(12, 546);
            labelAjuda.Name = "labelAjuda";
            labelAjuda.Size = new Size(700, 40);
            labelAjuda.TabIndex = 6;
            labelAjuda.Text = "La corba és la distància entre els dos vols des de l'inici fins que arriba l'últim. La línia vermella discontínua és la distància de seguretat: si la corba hi passa per sota (tros vermell), hi ha conflicte durant aquells minuts.";
            //
            // buttonTancar
            //
            buttonTancar.Location = new Point(738, 546);
            buttonTancar.Name = "buttonTancar";
            buttonTancar.Size = new Size(150, 40);
            buttonTancar.TabIndex = 7;
            buttonTancar.Text = "✖ Tancar";
            buttonTancar.UseVisualStyleBackColor = true;
            buttonTancar.Click += buttonTancar_Click;
            //
            // Extra_Grafica
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(900, 598);
            Controls.Add(labelA);
            Controls.Add(comboA);
            Controls.Add(labelB);
            Controls.Add(comboB);
            Controls.Add(pictureGrafica);
            Controls.Add(labelResultat);
            Controls.Add(labelAjuda);
            Controls.Add(buttonTancar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Extra_Grafica";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Eines avançades - Gràfica distància-temps";
            Load += Extra_Grafica_Load;
            ((System.ComponentModel.ISupportInitialize)pictureGrafica).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelA;
        private ComboBox comboA;
        private Label labelB;
        private ComboBox comboB;
        private PictureBox pictureGrafica;
        private Label labelResultat;
        private Label labelAjuda;
        private Button buttonTancar;
    }
}
