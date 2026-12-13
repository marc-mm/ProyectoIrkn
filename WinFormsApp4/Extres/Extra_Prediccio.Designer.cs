namespace WinFormsApp4
{
    partial class Extra_Prediccio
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
            tablaConflictes = new DataGridView();
            labelResum = new Label();
            labelAjuda = new Label();
            buttonGrafica = new Button();
            buttonTancar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureMapa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tablaConflictes).BeginInit();
            SuspendLayout();
            //
            // pictureMapa
            //
            pictureMapa.BackColor = Color.Black;
            pictureMapa.Location = new Point(12, 12);
            pictureMapa.Name = "pictureMapa";
            pictureMapa.Size = new Size(560, 560);
            pictureMapa.TabIndex = 0;
            pictureMapa.TabStop = false;
            pictureMapa.Paint += pictureMapa_Paint;
            //
            // labelTitol
            //
            labelTitol.AutoSize = true;
            labelTitol.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelTitol.Location = new Point(586, 12);
            labelTitol.Name = "labelTitol";
            labelTitol.Size = new Size(380, 20);
            labelTitol.TabIndex = 1;
            labelTitol.Text = "Conflictes previstos des de l'inici de la simulació";
            //
            // tablaConflictes
            //
            tablaConflictes.AllowUserToAddRows = false;
            tablaConflictes.AllowUserToDeleteRows = false;
            tablaConflictes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablaConflictes.Location = new Point(586, 42);
            tablaConflictes.MultiSelect = false;
            tablaConflictes.Name = "tablaConflictes";
            tablaConflictes.ReadOnly = true;
            tablaConflictes.RowHeadersVisible = false;
            tablaConflictes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablaConflictes.Size = new Size(550, 290);
            tablaConflictes.TabIndex = 2;
            tablaConflictes.SelectionChanged += tablaConflictes_SelectionChanged;
            //
            // labelResum
            //
            labelResum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelResum.Location = new Point(586, 340);
            labelResum.Name = "labelResum";
            labelResum.Size = new Size(550, 45);
            labelResum.TabIndex = 3;
            //
            // labelAjuda
            //
            labelAjuda.Location = new Point(586, 390);
            labelAjuda.Name = "labelAjuda";
            labelAjuda.Size = new Size(550, 85);
            labelAjuda.TabIndex = 4;
            labelAjuda.Text = "Cada fila és una parella de vols que tindrà conflicte si no es canvien les velocitats, de més a menys urgent.\n\nAl mapa, cada creu vermella marca on passarà un conflicte. Clica una fila per veure on seran els dos avions quan estiguin més a prop: els seus cercles de seguretat (en groc) es trepitgen.";
            //
            // buttonGrafica
            //
            buttonGrafica.Location = new Point(586, 484);
            buttonGrafica.Name = "buttonGrafica";
            buttonGrafica.Size = new Size(550, 40);
            buttonGrafica.TabIndex = 5;
            buttonGrafica.Text = "Veure la gràfica distància-temps del conflicte seleccionat";
            buttonGrafica.UseVisualStyleBackColor = true;
            buttonGrafica.Click += buttonGrafica_Click;
            //
            // buttonTancar
            //
            buttonTancar.Location = new Point(586, 532);
            buttonTancar.Name = "buttonTancar";
            buttonTancar.Size = new Size(550, 40);
            buttonTancar.TabIndex = 6;
            buttonTancar.Text = "✖ Tancar";
            buttonTancar.UseVisualStyleBackColor = true;
            buttonTancar.Click += buttonTancar_Click;
            //
            // Extra_Prediccio
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1150, 584);
            Controls.Add(pictureMapa);
            Controls.Add(labelTitol);
            Controls.Add(tablaConflictes);
            Controls.Add(labelResum);
            Controls.Add(labelAjuda);
            Controls.Add(buttonGrafica);
            Controls.Add(buttonTancar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Extra_Prediccio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Eines avançades - Predicció de conflictes";
            Load += Extra_Prediccio_Load;
            ((System.ComponentModel.ISupportInitialize)pictureMapa).EndInit();
            ((System.ComponentModel.ISupportInitialize)tablaConflictes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureMapa;
        private Label labelTitol;
        private DataGridView tablaConflictes;
        private Label labelResum;
        private Label labelAjuda;
        private Button buttonGrafica;
        private Button buttonTancar;
    }
}
