namespace WinFormsApp4
{
    // Paleta de colors fosca de l'aplicació. Cada formulari crida Tema.Aplicar(this) després d'InitializeComponent().
    public static class Tema
    {
        public static Color Fons = Color.FromArgb(30, 30, 36);
        public static Color FonsCaixa = Color.FromArgb(45, 45, 54);
        public static Color Text = Color.FromArgb(230, 230, 235);
        public static Color TextSuau = Color.FromArgb(150, 150, 160);
        public static Color Accent = Color.FromArgb(0, 120, 215);
        public static Color AccentClar = Color.FromArgb(30, 145, 235);
        public static Color Vora = Color.FromArgb(70, 70, 82);
        public static Color Correcte = Color.LimeGreen;
        public static Color Error = Color.Tomato;
        public static Color FilaConflicte = Color.FromArgb(120, 35, 35);
        public static bool Fosc = true;

        // Passa del mode fosc al clar o al revés. Les finestres que s'obrin després ja surten amb el mode nou.
        public static void CanviarMode()
        {
            Fosc = !Fosc;
            if (Fosc)
            {
                Fons = Color.FromArgb(30, 30, 36);
                FonsCaixa = Color.FromArgb(45, 45, 54);
                Text = Color.FromArgb(230, 230, 235);
                Vora = Color.FromArgb(70, 70, 82);
                Correcte = Color.LimeGreen;
                FilaConflicte = Color.FromArgb(120, 35, 35);
            }
            else
            {
                Fons = Color.FromArgb(245, 246, 250);
                FonsCaixa = Color.White;
                Text = Color.FromArgb(30, 30, 36);
                Vora = Color.FromArgb(200, 200, 210);
                Correcte = Color.Green;
                FilaConflicte = Color.LightCoral;
            }
        }

        // Pinta el formulari i tots els seus controls amb la paleta fosca.
        public static void Aplicar(Form formulari)
        {
            formulari.BackColor = Fons;
            formulari.ForeColor = Text;
            AplicarControls(formulari.Controls);
        }

        // Recorre els controls (i els que hi ha a dins) i els posa els colors segons el tipus.
        private static void AplicarControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Button boto)
                {
                    boto.FlatStyle = FlatStyle.Flat;
                    boto.FlatAppearance.BorderColor = Vora;
                    boto.FlatAppearance.MouseOverBackColor = AccentClar;
                    boto.BackColor = Accent;
                    boto.ForeColor = Color.White;
                    boto.Cursor = Cursors.Hand;
                }
                else if (c is TextBox || c is ListBox)
                {
                    c.BackColor = FonsCaixa;
                    c.ForeColor = Text;
                }
                else if (c is ComboBox combo)
                {
                    combo.FlatStyle = FlatStyle.Flat;
                    combo.BackColor = FonsCaixa;
                    combo.ForeColor = Text;
                }
                else if (c is DataGridView taula)
                {
                    taula.BackgroundColor = Fons;
                    taula.GridColor = Vora;
                    taula.BorderStyle = BorderStyle.None;
                    taula.EnableHeadersVisualStyles = false;
                    taula.ColumnHeadersDefaultCellStyle.BackColor = FonsCaixa;
                    taula.ColumnHeadersDefaultCellStyle.ForeColor = Text;
                    taula.RowHeadersDefaultCellStyle.BackColor = FonsCaixa;
                    taula.DefaultCellStyle.BackColor = Fons;
                    taula.DefaultCellStyle.ForeColor = Text;
                    taula.DefaultCellStyle.SelectionBackColor = Accent;
                    taula.DefaultCellStyle.SelectionForeColor = Color.White;
                }
                else if (c is MenuStrip menu)
                {
                    menu.Renderer = new ToolStripProfessionalRenderer(new ColorsMenu());
                    menu.BackColor = FonsCaixa;
                    menu.ForeColor = Text;
                    foreach (ToolStripMenuItem item in menu.Items)
                        foreach (ToolStripItem subitem in item.DropDownItems)
                            subitem.ForeColor = Text;
                }

                // Els mapes (Panel i PictureBox) ja tenen el fons negre; només es recorren els controls de dins.
                AplicarControls(c.Controls);
            }
        }

        // Colors del menú: sense això el menú es pinta clar en passar-hi el ratolí per sobre.
        private class ColorsMenu : ProfessionalColorTable
        {
            public override Color MenuItemSelected { get { return Accent; } }
            public override Color MenuItemSelectedGradientBegin { get { return Accent; } }
            public override Color MenuItemSelectedGradientEnd { get { return Accent; } }
            public override Color MenuItemPressedGradientBegin { get { return FonsCaixa; } }
            public override Color MenuItemPressedGradientEnd { get { return FonsCaixa; } }
            public override Color MenuItemBorder { get { return Accent; } }
            public override Color MenuBorder { get { return Vora; } }
            public override Color ToolStripDropDownBackground { get { return FonsCaixa; } }
            public override Color ImageMarginGradientBegin { get { return FonsCaixa; } }
            public override Color ImageMarginGradientMiddle { get { return FonsCaixa; } }
            public override Color ImageMarginGradientEnd { get { return FonsCaixa; } }
        }
    }
}
