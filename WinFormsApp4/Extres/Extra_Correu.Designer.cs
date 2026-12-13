namespace WinFormsApp4
{
    partial class Extra_Correu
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
            labelAjuda = new Label();
            tablaCompanyies = new DataGridView();
            labelText = new Label();
            textBoxCorreu = new TextBox();
            buttonObrir = new Button();
            buttonCopiar = new Button();
            buttonTancar = new Button();
            ((System.ComponentModel.ISupportInitialize)tablaCompanyies).BeginInit();
            SuspendLayout();
            //
            // labelAjuda
            //
            labelAjuda.Location = new Point(12, 12);
            labelAjuda.Name = "labelAjuda";
            labelAjuda.Size = new Size(776, 36);
            labelAjuda.TabIndex = 0;
            labelAjuda.Text = "Companyies que tenen algun vol amb la velocitat canviada. Clica'n una per veure el correu que se li enviarà i obre'l amb el programa de correu de l'ordinador.";
            //
            // tablaCompanyies
            //
            tablaCompanyies.AllowUserToAddRows = false;
            tablaCompanyies.AllowUserToDeleteRows = false;
            tablaCompanyies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablaCompanyies.Location = new Point(12, 52);
            tablaCompanyies.MultiSelect = false;
            tablaCompanyies.Name = "tablaCompanyies";
            tablaCompanyies.ReadOnly = true;
            tablaCompanyies.RowHeadersVisible = false;
            tablaCompanyies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablaCompanyies.Size = new Size(776, 160);
            tablaCompanyies.TabIndex = 1;
            tablaCompanyies.SelectionChanged += tablaCompanyies_SelectionChanged;
            //
            // labelText
            //
            labelText.AutoSize = true;
            labelText.Location = new Point(12, 222);
            labelText.Name = "labelText";
            labelText.Size = new Size(95, 15);
            labelText.TabIndex = 2;
            labelText.Text = "Text del correu:";
            //
            // textBoxCorreu
            //
            textBoxCorreu.Location = new Point(12, 242);
            textBoxCorreu.Multiline = true;
            textBoxCorreu.Name = "textBoxCorreu";
            textBoxCorreu.ReadOnly = true;
            textBoxCorreu.ScrollBars = ScrollBars.Vertical;
            textBoxCorreu.Size = new Size(776, 200);
            textBoxCorreu.TabIndex = 3;
            //
            // buttonObrir
            //
            buttonObrir.Location = new Point(12, 454);
            buttonObrir.Name = "buttonObrir";
            buttonObrir.Size = new Size(300, 42);
            buttonObrir.TabIndex = 4;
            buttonObrir.Text = "Obrir el correu per a aquesta companyia";
            buttonObrir.UseVisualStyleBackColor = true;
            buttonObrir.Click += buttonObrir_Click;
            //
            // buttonCopiar
            //
            buttonCopiar.Location = new Point(322, 454);
            buttonCopiar.Name = "buttonCopiar";
            buttonCopiar.Size = new Size(300, 42);
            buttonCopiar.TabIndex = 5;
            buttonCopiar.Text = "Copiar el text";
            buttonCopiar.UseVisualStyleBackColor = true;
            buttonCopiar.Click += buttonCopiar_Click;
            //
            // buttonTancar
            //
            buttonTancar.Location = new Point(632, 454);
            buttonTancar.Name = "buttonTancar";
            buttonTancar.Size = new Size(156, 42);
            buttonTancar.TabIndex = 6;
            buttonTancar.Text = "✖ Tancar";
            buttonTancar.UseVisualStyleBackColor = true;
            buttonTancar.Click += buttonTancar_Click;
            //
            // Extra_Correu
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(800, 508);
            Controls.Add(labelAjuda);
            Controls.Add(tablaCompanyies);
            Controls.Add(labelText);
            Controls.Add(textBoxCorreu);
            Controls.Add(buttonObrir);
            Controls.Add(buttonCopiar);
            Controls.Add(buttonTancar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Extra_Correu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Eines avançades - Avisar les companyies per correu";
            Load += Extra_Correu_Load;
            ((System.ComponentModel.ISupportInitialize)tablaCompanyies).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelAjuda;
        private DataGridView tablaCompanyies;
        private Label labelText;
        private TextBox textBoxCorreu;
        private Button buttonObrir;
        private Button buttonCopiar;
        private Button buttonTancar;
    }
}
