using System.Drawing.Drawing2D;
using FlightLib;

namespace WinFormsApp4
{
    // ===== FUNCIONALITAT EXTRA =====
    // Finestra de tempestes: es posen tempestes (fixes o que es mouen) clicant al mapa, es veu quins vols hi
    // entraran i es poden proposar canvis de velocitat per esquivar-les. La barra de temps mostra on seran
    // els avions i les tempestes a cada minut.
    public partial class Extra_Tempestes : Form
    {
        FlightPlanList vuelos;
        ListaTempestes tempestes;
        double distanciaSeguridad;
        double tiempoCiclo;
        Extra_Mapa mapa = new Extra_Mapa();

        // Trajectòria de cada vol (es recalculen quan canvien les velocitats) i vols que entraran en una tempesta
        List<TrajectoriaPrevista> trajectories = new List<TrajectoriaPrevista>();
        List<int> volsAfectats = new List<int>();

        public Extra_Tempestes()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        // Rep els vols, la llista de tempestes (la del formulari principal, perquè no es perdin en tancar)
        // i els paràmetres de simulació. Cal cridar-la abans d'obrir la finestra.
        public void pon_datos(FlightPlanList vuelos, ListaTempestes tempestes, double distanciaSeguridad, double tiempoCiclo)
        {
            this.vuelos = vuelos;
            this.tempestes = tempestes;
            this.distanciaSeguridad = distanciaSeguridad;
            this.tiempoCiclo = tiempoCiclo;
        }

        // Prepara la taula de vols afectats i la barra de temps (fins al minut en què arriba l'últim vol).
        private void Extra_Tempestes_Load(object sender, EventArgs e)
        {
            tablaAfectats.ColumnCount = 4;
            tablaAfectats.Columns[0].HeaderText = "Vol";
            tablaAfectats.Columns[1].HeaderText = "Companyia";
            tablaAfectats.Columns[2].HeaderText = "Tempesta";
            tablaAfectats.Columns[3].HeaderText = "Hi entra al minut";

            MostrarTempestes();
            AnalitzarVols();
        }

        // Escriu a la llista de l'esquerra les dades de cada tempesta.
        private void MostrarTempestes()
        {
            listBoxTempestes.Items.Clear();
            int i = 0;
            while (i < tempestes.GetNumero())
            {
                Tempesta t = tempestes.GetTempesta(i);
                string text = t.GetNom() + ": centre (" + t.GetX().ToString("0") + ", " + t.GetY().ToString("0") + "), radi " + t.GetRadi();
                if (t.GetVelocitat() == 0)
                    text = text + ", fixa";
                else
                    text = text + ", velocitat " + t.GetVelocitat() + " cap a " + t.GetRumb() + "°";
                listBoxTempestes.Items.Add(text);
                i++;
            }
        }

        // Calcula la trajectòria de cada vol, omple la taula amb els vols que entraran en alguna tempesta
        // i ajusta la barra de temps fins al minut en què arriba l'últim vol.
        private void AnalitzarVols()
        {
            trajectories.Clear();
            volsAfectats.Clear();
            tablaAfectats.Rows.Clear();
            double ultimaArribada = 0;

            int i = 0;
            while (i < vuelos.GetNumber())
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                TrajectoriaPrevista t = new TrajectoriaPrevista(vuelo);
                trajectories.Add(t);
                if (t.GetMinutArribada() > ultimaArribada)
                    ultimaArribada = t.GetMinutArribada();

                ConflictePrevist c = tempestes.PrimeraTempesta(vuelo);
                if (c != null)
                {
                    volsAfectats.Add(i);
                    tablaAfectats.Rows.Add(vuelo.GetId(), vuelo.GetCompania(), c.GetNomB(), c.GetMinutInici().ToString("0.0"));
                }
                i++;
            }
            tablaAfectats.ClearSelection();

            trackBarMinut.Maximum = (int)Math.Ceiling(ultimaArribada);
            if (tempestes.GetNumero() == 0)
            {
                labelResultat.Text = "Encara no hi ha cap tempesta";
                labelResultat.ForeColor = Tema.Text;
            }
            else if (volsAfectats.Count == 0)
            {
                labelResultat.Text = "Cap vol entrarà a cap tempesta";
                labelResultat.ForeColor = Tema.Correcte;
            }
            else
            {
                labelResultat.Text = volsAfectats.Count + " vol(s) entraran en una tempesta";
                labelResultat.ForeColor = Tema.Error;
            }
            pictureMapa.Invalidate();
        }

        // En clicar al mapa es crea una tempesta amb el centre al punt clicat i el radi, la velocitat i el rumb
        // escrits. La tempesta es col·loca on és al minut 0, per això la barra de temps torna a 0.
        private void pictureMapa_MouseClick(object sender, MouseEventArgs e)
        {
            double radi, velocitat, rumb;
            try
            {
                radi = Convert.ToDouble(textBoxRadi.Text);
                velocitat = Convert.ToDouble(textBoxVelocitat.Text);
                rumb = Convert.ToDouble(textBoxRumb.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Error de format: el radi, la velocitat i el rumb han de ser números");
                return;
            }

            if (radi <= 0 || radi > 400)
            {
                MessageBox.Show("El radi ha de ser més gran que 0 i com a màxim 400");
                return;
            }
            if (velocitat < 0 || velocitat > 1000)
            {
                MessageBox.Show("La velocitat ha d'estar entre 0 i 1000 (0 vol dir que la tempesta és fixa)");
                return;
            }
            if (rumb < 0 || rumb >= 360)
            {
                MessageBox.Show("El rumb ha d'estar entre 0 i 359 graus");
                return;
            }

            float escala = mapa.Escala(pictureMapa);
            double x = Math.Round(e.X / escala);
            double y = Math.Round(e.Y / escala);

            tempestes.Afegir(new Tempesta(tempestes.NouNom(), x, y, radi, velocitat, rumb));
            trackBarMinut.Value = 0;
            MostrarTempestes();
            AnalitzarVols();
        }

        // Esborra la tempesta seleccionada a la llista.
        private void buttonEsborrar_Click(object sender, EventArgs e)
        {
            int i = listBoxTempestes.SelectedIndex;
            if (i == -1)
            {
                MessageBox.Show("Primer clica a la llista la tempesta que vols esborrar");
                return;
            }
            tempestes.Eliminar(i);
            MostrarTempestes();
            AnalitzarVols();
        }

        // Per a cada vol que entrarà en una tempesta, busca una velocitat que l'esquivi sense crear conflictes
        // amb altres vols i pregunta si es vol aplicar. Si la tempesta és fixa, canviar la velocitat no serveix.
        private void buttonProposar_Click(object sender, EventArgs e)
        {
            timerReproduir.Stop();
            buttonReproduir.Text = "▶ Reproduir";
            if (volsAfectats.Count == 0)
            {
                MessageBox.Show("Cap vol entrarà a cap tempesta, no cal canviar cap velocitat");
                return;
            }

            foreach (int i in volsAfectats)
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                double nova = tempestes.BuscarVelocitat(vuelos, i, distanciaSeguridad, tiempoCiclo);
                if (nova == -1)
                    MessageBox.Show("El vol " + vuelo.GetId() + " no pot esquivar la tempesta canviant només la velocitat " +
                        "(o la tempesta és fixa o qualsevol velocitat crea un conflicte amb un altre vol). Caldria desviar-lo.");
                else
                {
                    DialogResult respuesta = MessageBox.Show("Proposta: canviar la velocitat del vol " + vuelo.GetId() +
                        " de " + vuelo.GetVelocidad().ToString("0.00") + " a " + nova.ToString("0.00") +
                        " per esquivar la tempesta.\nVols aplicar-la?", "Proposta", MessageBoxButtons.YesNo);
                    if (respuesta == DialogResult.Yes)
                        vuelo.SetVelocidad(nova);
                }
            }
            AnalitzarVols();
        }

        // En moure la barra de temps es redibuixa el mapa amb els avions i les tempestes d'aquell minut.
        private void trackBarMinut_ValueChanged(object sender, EventArgs e)
        {
            labelMinut.Text = "Minut " + trackBarMinut.Value + " (mou la barra per veure on seran els avions i les tempestes)";
            pictureMapa.Invalidate();
        }

        // Engega o atura la reproducció automàtica de la barra de temps.
        private void buttonReproduir_Click(object sender, EventArgs e)
        {
            if (timerReproduir.Enabled)
            {
                timerReproduir.Stop();
                buttonReproduir.Text = "▶ Reproduir";
            }
            else
            {
                if (trackBarMinut.Value == trackBarMinut.Maximum)
                    trackBarMinut.Value = 0;
                timerReproduir.Start();
                buttonReproduir.Text = "■ Aturar";
            }
        }

        // Cada tic avança un minut. En arribar al final, s'atura.
        private void timerReproduir_Tick(object sender, EventArgs e)
        {
            if (trackBarMinut.Value < trackBarMinut.Maximum)
                trackBarMinut.Value = trackBarMinut.Value + 1;
            else
            {
                timerReproduir.Stop();
                buttonReproduir.Text = "▶ Reproduir";
            }
        }

        // Dibuixa el mapa al minut de la barra de temps: les rutes (les dels vols afectats, amb una línia vermella
        // discontínua al damunt), les tempestes i els avions. Un avió que és dins d'una tempesta es pinta de vermell.
        private void pictureMapa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ScaleTransform(mapa.Escala(pictureMapa), mapa.Escala(pictureMapa));
            mapa.DibuixarFons(g, this.Font);
            mapa.DibuixarRutes(g, vuelos, this.Font);
            double minut = trackBarMinut.Value;

            Pen lapiz = new Pen(Color.Red, 3);
            lapiz.DashStyle = DashStyle.Dash;
            foreach (int i in volsAfectats)
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                g.DrawLine(lapiz, (float)vuelo.GetInitialPosition().GetX(), (float)vuelo.GetInitialPosition().GetY(),
                    (float)vuelo.GetFinalPosition().GetX(), (float)vuelo.GetFinalPosition().GetY());
            }

            // Tempestes: cercle taronja semitransparent i, si es mou, una línia que indica cap on va
            SolidBrush pincel = new SolidBrush(Color.FromArgb(110, 255, 140, 0));
            SolidBrush pincelText = new SolidBrush(Color.White);
            lapiz.DashStyle = DashStyle.Solid;
            lapiz.Color = Color.Orange;
            lapiz.Width = 2;
            int k = 0;
            while (k < tempestes.GetNumero())
            {
                Tempesta t = tempestes.GetTempesta(k);
                Position centre = t.GetTrajectoria().PosicioAlMinut(minut);
                float x = (float)centre.GetX();
                float y = (float)centre.GetY();
                float r = (float)t.GetRadi();
                g.FillEllipse(pincel, x - r, y - r, 2 * r, 2 * r);
                g.DrawEllipse(lapiz, x - r, y - r, 2 * r, 2 * r);
                if (t.GetVelocitat() > 0)
                {
                    Position davant = t.GetTrajectoria().PosicioAlMinut(minut + 60 * r / t.GetVelocitat());
                    g.DrawLine(lapiz, x, y, (float)davant.GetX(), (float)davant.GetY());
                }
                g.DrawString(t.GetNom(), this.Font, pincelText, x - 8, y - 8);
                k++;
            }

            // Avions a la posició del minut triat
            int j = 0;
            while (j < vuelos.GetNumber())
            {
                Position p = trajectories[j].PosicioAlMinut(minut);
                Color color = mapa.ColorVuelo(j);
                if (tempestes.DinsTempesta(p, minut))
                    color = Color.Red;
                mapa.DibuixarAvio(g, vuelos.GetFlightPlan(j), p, color);
                j++;
            }

            lapiz.Dispose();
            pincel.Dispose();
            pincelText.Dispose();
        }

        private void buttonTancar_Click(object sender, EventArgs e)
        {
            timerReproduir.Stop();
            Close();
        }
    }
}
