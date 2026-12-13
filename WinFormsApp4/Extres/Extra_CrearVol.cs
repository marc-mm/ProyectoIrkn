using System.Data;
using FlightLib;

namespace WinFormsApp4
{
    // ===== FUNCIONALITAT EXTRA =====
    // Finestra per crear plans de vol clicant al mapa: el primer clic és l'origen i el segon el destí.
    // La companyia es tria d'entre les de la base de dades.
    public partial class Extra_CrearVol : Form
    {
        FlightPlanList vuelos;
        Extra_Mapa mapa = new Extra_Mapa();
        Position origen = null;     // null mentre no s'hagi clicat
        Position desti = null;

        public Extra_CrearVol()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        // Rep la llista on s'afegiran els vols (la del formulari principal). Cal cridar-la abans d'obrir la finestra.
        public void pon_vuelos(FlightPlanList vuelos)
        {
            this.vuelos = vuelos;
        }

        // Omple la llista desplegable amb les companyies de la base de dades. Si no es pot llegir,
        // es deixa escriure la companyia a mà.
        private void Extra_CrearVol_Load(object sender, EventArgs e)
        {
            GestionCompanias bd = new GestionCompanias();
            DataTable companias = null;
            if (bd.Iniciar() == 0)
            {
                companias = bd.DameCompanias();
                bd.Cerrar();
            }

            if (companias == null)
            {
                MessageBox.Show("No s'ha pogut llegir la base de dades de companyies: hauràs d'escriure la companyia a mà");
                comboCompanyia.DropDownStyle = ComboBoxStyle.DropDown;
            }
            else
            {
                int i = 0;
                while (i < companias.Rows.Count)
                {
                    comboCompanyia.Items.Add(companias.Rows[i][0].ToString());
                    i++;
                }
            }
            MostrarPunts();
        }

        // Escriu a les etiquetes l'origen i el destí triats i quants vols hi ha a la llista.
        private void MostrarPunts()
        {
            if (origen == null)
                labelOrigen.Text = "Origen: sense triar";
            else
                labelOrigen.Text = "Origen: (" + origen.GetX() + ", " + origen.GetY() + ")";

            if (desti == null)
                labelDesti.Text = "Destí: sense triar";
            else
                labelDesti.Text = "Destí: (" + desti.GetX() + ", " + desti.GetY() + ")";

            labelVols.Text = "Plans de vol a la llista: " + vuelos.GetNumber();
            pictureMapa.Invalidate();
        }

        // El primer clic posa l'origen i el segon el destí. Un tercer clic torna a començar amb un origen nou.
        // Les coordenades es passen de píxels a unitats de l'espai aeri i es limiten de 0 a 799.
        private void pictureMapa_MouseClick(object sender, MouseEventArgs e)
        {
            float escala = mapa.Escala(pictureMapa);
            double x = Math.Min(799, Math.Max(0, Math.Round(e.X / escala)));
            double y = Math.Min(799, Math.Max(0, Math.Round(e.Y / escala)));

            if (origen == null || desti != null)
            {
                origen = new Position(x, y);
                desti = null;
            }
            else
                desti = new Position(x, y);
            MostrarPunts();
        }

        // Retorna true si ja hi ha algun vol amb aquest identificador.
        private bool ExisteixId(string id)
        {
            bool existeix = false;
            int i = 0;
            while (i < vuelos.GetNumber() && !existeix)
            {
                if (vuelos.GetFlightPlan(i).GetId() == id)
                    existeix = true;
                i++;
            }
            return existeix;
        }

        // Comprova les dades i, si són correctes, afegeix el vol a la llista.
        private void buttonAfegir_Click(object sender, EventArgs e)
        {
            string id = textBoxId.Text;
            string compania = comboCompanyia.Text;

            if (origen == null || desti == null)
            {
                MessageBox.Show("Primer clica al mapa l'origen i el destí del vol");
                return;
            }
            if (origen.Distancia(desti) == 0)
            {
                MessageBox.Show("L'origen i el destí no poden ser el mateix punt");
                return;
            }
            if (id == "" || compania == "" || id.Contains(" ") || compania.Contains(" "))
            {
                MessageBox.Show("Has d'escriure l'identificador i triar la companyia, sense espais");
                return;
            }
            if (ExisteixId(id))
            {
                MessageBox.Show("Ja hi ha un vol amb l'identificador " + id);
                return;
            }

            double velocidad;
            try
            {
                velocidad = Convert.ToDouble(textBoxVelocitat.Text);
            }
            catch (FormatException)
            {
                MessageBox.Show("Error de format: la velocitat ha de ser un número");
                return;
            }
            if (velocidad <= 0)
            {
                MessageBox.Show("La velocitat ha de ser més gran que 0");
                return;
            }

            vuelos.AddFlightPlan(new FlightPlan(id, compania, origen.GetX(), origen.GetY(), desti.GetX(), desti.GetY(), velocidad));
            MessageBox.Show("Vol " + id + " afegit");
            origen = null;
            desti = null;
            textBoxId.Text = "";
            MostrarPunts();
        }

        // Esborra l'origen i el destí triats.
        private void buttonEsborrar_Click(object sender, EventArgs e)
        {
            origen = null;
            desti = null;
            MostrarPunts();
        }

        // Dibuixa les rutes dels vols que ja hi ha i, en blanc, el vol que s'està creant
        // (origen en verd i destí en vermell).
        private void pictureMapa_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.ScaleTransform(mapa.Escala(pictureMapa), mapa.Escala(pictureMapa));
            mapa.DibuixarFons(g, this.Font);
            mapa.DibuixarRutes(g, vuelos, this.Font);

            SolidBrush pincel = new SolidBrush(Color.LimeGreen);
            if (origen != null)
            {
                g.FillEllipse(pincel, (float)origen.GetX() - 7, (float)origen.GetY() - 7, 14, 14);
                g.DrawString("Origen", this.Font, pincel, (float)origen.GetX() + 9, (float)origen.GetY() - 9);
            }
            if (origen != null && desti != null)
            {
                Pen lapiz = new Pen(Color.White, 3);
                g.DrawLine(lapiz, (float)origen.GetX(), (float)origen.GetY(), (float)desti.GetX(), (float)desti.GetY());
                lapiz.Dispose();
                pincel.Color = Color.Red;
                g.FillEllipse(pincel, (float)desti.GetX() - 7, (float)desti.GetY() - 7, 14, 14);
                g.DrawString("Destí", this.Font, pincel, (float)desti.GetX() + 9, (float)desti.GetY() - 9);
            }
            pincel.Dispose();
        }

        private void buttonTancar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
