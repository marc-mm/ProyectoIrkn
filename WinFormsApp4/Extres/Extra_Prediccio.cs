using FlightLib;

namespace WinFormsApp4
{
    // ===== FUNCIONALITAT EXTRA =====
    // Finestra de predicció de conflictes: per a cada parella de vols que tindrà conflicte mostra quan
    // començarà, a quina distància mínima arribaran i, al mapa, el punt on passarà.
    public partial class Extra_Prediccio : Form
    {
        FlightPlanList vuelos;
        double distanciaSeguridad;
        PrediccioConflictes prediccio;
        Extra_Mapa mapa = new Extra_Mapa();

        public Extra_Prediccio()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        // Rep la llista de vols i la distància de seguretat. Cal cridar-la abans d'obrir la finestra.
        public void pon_datos(FlightPlanList vuelos, double distanciaSeguridad)
        {
            this.vuelos = vuelos;
            this.distanciaSeguridad = distanciaSeguridad;
        }

        // Calcula la predicció i omple la taula amb un conflicte per fila (el més urgent a dalt).
        private void Extra_Prediccio_Load(object sender, EventArgs e)
        {
            prediccio = new PrediccioConflictes(vuelos, distanciaSeguridad);

            tablaConflictes.ColumnCount = 5;
            tablaConflictes.Columns[0].HeaderText = "Vol A";
            tablaConflictes.Columns[1].HeaderText = "Vol B";
            tablaConflictes.Columns[2].HeaderText = "Comença (min)";
            tablaConflictes.Columns[3].HeaderText = "Dist. mínima";
            tablaConflictes.Columns[4].HeaderText = "Més a prop (min)";

            int i = 0;
            while (i < prediccio.GetNumero())
            {
                ConflictePrevist c = prediccio.GetConflicte(i);
                tablaConflictes.Rows.Add(c.GetNomA(), c.GetNomB(), c.GetMinutInici().ToString("0.0"),
                    c.GetDistanciaMinima().ToString("0.00"), c.GetMinutMinim().ToString("0.0"));
                i++;
            }

            if (prediccio.GetNumero() == 0)
            {
                labelResum.Text = "Cap conflicte previst amb la distància de seguretat " + distanciaSeguridad;
                labelResum.ForeColor = Tema.Correcte;
            }
            else
            {
                labelResum.Text = prediccio.GetNumero() + " conflicte(s) previst(s). El primer comença al minut " +
                    prediccio.GetConflicte(0).GetMinutInici().ToString("0.0");
                labelResum.ForeColor = Tema.Error;
            }
        }

        // Retorna la posició a la llista de conflictes de la fila seleccionada, o -1 si no n'hi ha cap.
        private int ConflicteSeleccionat()
        {
            if (tablaConflictes.SelectedRows.Count == 0)
                return -1;
            return tablaConflictes.SelectedRows[0].Index;
        }

        // En canviar la fila seleccionada es redibuixa el mapa per destacar aquell conflicte.
        private void tablaConflictes_SelectionChanged(object sender, EventArgs e)
        {
            pictureMapa.Invalidate();
        }

        // Dibuixa el mapa amb una creu vermella al punt de cada conflicte (el punt mig entre els dos avions
        // quan estan més a prop). Del conflicte seleccionat dibuixa també el minut en què comença, els dos
        // avions i els seus cercles de seguretat, que es trepitgen.
        private void pictureMapa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ScaleTransform(mapa.Escala(pictureMapa), mapa.Escala(pictureMapa));
            mapa.DibuixarFons(g, this.Font);
            mapa.DibuixarRutes(g, vuelos, this.Font);
            if (prediccio == null)
                return;

            Pen lapiz = new Pen(Color.Red, 3);
            SolidBrush pincel = new SolidBrush(Color.Red);
            int seleccionat = ConflicteSeleccionat();
            int i = 0;
            while (i < prediccio.GetNumero())
            {
                ConflictePrevist c = prediccio.GetConflicte(i);
                float x = (float)((c.GetPuntA().GetX() + c.GetPuntB().GetX()) / 2);
                float y = (float)((c.GetPuntA().GetY() + c.GetPuntB().GetY()) / 2);
                float mida = 7;
                if (i == seleccionat)
                    mida = 12;
                g.DrawLine(lapiz, x - mida, y - mida, x + mida, y + mida);
                g.DrawLine(lapiz, x - mida, y + mida, x + mida, y - mida);
                i++;
            }

            if (seleccionat != -1)
            {
                ConflictePrevist c = prediccio.GetConflicte(seleccionat);
                float r = (float)(distanciaSeguridad / 2);
                float x = (float)((c.GetPuntA().GetX() + c.GetPuntB().GetX()) / 2);
                float y = (float)((c.GetPuntA().GetY() + c.GetPuntB().GetY()) / 2);
                g.DrawString(c.GetNomA() + " - " + c.GetNomB() + ": comença al minut " + c.GetMinutInici().ToString("0.0"),
                    this.Font, pincel, x + 15, y + 10);
                lapiz.Color = Color.Yellow;
                lapiz.Width = 2;
                pincel.Color = Color.Yellow;
                g.FillEllipse(pincel, (float)c.GetPuntA().GetX() - 5, (float)c.GetPuntA().GetY() - 5, 10, 10);
                g.FillEllipse(pincel, (float)c.GetPuntB().GetX() - 5, (float)c.GetPuntB().GetY() - 5, 10, 10);
                g.DrawEllipse(lapiz, (float)c.GetPuntA().GetX() - r, (float)c.GetPuntA().GetY() - r, 2 * r, 2 * r);
                g.DrawEllipse(lapiz, (float)c.GetPuntB().GetX() - r, (float)c.GetPuntB().GetY() - r, 2 * r, 2 * r);
            }

            lapiz.Dispose();
            pincel.Dispose();
        }

        // Obre la gràfica distància-temps amb els dos vols del conflicte seleccionat.
        private void buttonGrafica_Click(object sender, EventArgs e)
        {
            int seleccionat = ConflicteSeleccionat();
            if (seleccionat == -1)
            {
                MessageBox.Show("Primer clica un conflicte de la llista");
                return;
            }
            ConflictePrevist c = prediccio.GetConflicte(seleccionat);
            Extra_Grafica F = new Extra_Grafica();
            F.pon_datos(vuelos, distanciaSeguridad);
            F.pon_parella(c.GetNomA(), c.GetNomB());
            F.ShowDialog();
        }

        private void buttonTancar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
