using System.Drawing.Drawing2D;
using FlightLib;

namespace WinFormsApp4
{
    // ===== FUNCIONALITAT EXTRA =====
    // Gràfica de la distància entre dos vols al llarg del temps. La línia vermella és la distància de
    // seguretat: el tros de corba que queda per sota és el conflicte.
    public partial class Extra_Grafica : Form
    {
        FlightPlanList vuelos;
        double distanciaSeguridad;
        string idInicialA = "";
        string idInicialB = "";

        // Marges de la gràfica dins del requadre (en píxels): a l'esquerra i a baix hi van els números
        int margeEsquerra = 60;
        int margeDalt = 30;
        int margeDreta = 20;
        int margeBaix = 40;

        public Extra_Grafica()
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

        // Tria els dos vols que es mostraran en obrir la finestra (si no es crida, es mostren els dos primers).
        public void pon_parella(string idA, string idB)
        {
            idInicialA = idA;
            idInicialB = idB;
        }

        // Omple les dues llistes desplegables amb els identificadors dels vols i selecciona la parella inicial.
        private void Extra_Grafica_Load(object sender, EventArgs e)
        {
            int i = 0;
            while (i < vuelos.GetNumber())
            {
                comboA.Items.Add(vuelos.GetFlightPlan(i).GetId());
                comboB.Items.Add(vuelos.GetFlightPlan(i).GetId());
                i++;
            }

            int a = comboA.Items.IndexOf(idInicialA);
            int b = comboB.Items.IndexOf(idInicialB);
            if (a == -1 || b == -1)
            {
                a = 0;
                b = 1;
            }
            comboA.SelectedIndex = a;
            comboB.SelectedIndex = b;
        }

        // Quan es canvia algun dels dos vols, s'actualitza el text del resultat i es redibuixa la gràfica.
        private void combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int a = comboA.SelectedIndex;
            int b = comboB.SelectedIndex;
            if (a == -1 || b == -1)
                return;

            if (a == b)
            {
                labelResultat.Text = "Tria dos vols diferents";
                labelResultat.ForeColor = Tema.Text;
            }
            else
            {
                ConflictePrevist c = new ConflictePrevist(vuelos.GetFlightPlan(a).GetId(), new TrajectoriaPrevista(vuelos.GetFlightPlan(a)),
                    vuelos.GetFlightPlan(b).GetId(), new TrajectoriaPrevista(vuelos.GetFlightPlan(b)), distanciaSeguridad);
                string text = "Distància mínima: " + c.GetDistanciaMinima().ToString("0.00") +
                    " al minut " + c.GetMinutMinim().ToString("0.0") + " (distància de seguretat: " + distanciaSeguridad + ").  ";
                if (c.HiHaConflicte())
                {
                    labelResultat.Text = text + "CONFLICTE a partir del minut " + c.GetMinutInici().ToString("0.0");
                    labelResultat.ForeColor = Tema.Error;
                }
                else
                {
                    labelResultat.Text = text + "Sense conflicte";
                    labelResultat.ForeColor = Tema.Correcte;
                }
            }
            pictureGrafica.Invalidate();
        }

        // Converteix un minut en la coordenada X del requadre.
        private float XMinut(double minut, double durada)
        {
            return (float)(margeEsquerra + minut / durada * (pictureGrafica.Width - margeEsquerra - margeDreta));
        }

        // Converteix una distància en la coordenada Y del requadre (la Y creix cap avall).
        private float YDistancia(double distancia, double maxDistancia)
        {
            return (float)(pictureGrafica.Height - margeBaix - distancia / maxDistancia * (pictureGrafica.Height - margeDalt - margeBaix));
        }

        // Dibuixa els eixos, la línia de la distància de seguretat i la corba de la distància entre els dos vols
        // des del minut 0 fins que arriba l'últim dels dos. Els trossos de corba en conflicte es pinten de vermell.
        private void pictureGrafica_Paint(object sender, PaintEventArgs e)
        {
            int a = comboA.SelectedIndex;
            int b = comboB.SelectedIndex;
            if (a == -1 || b == -1 || a == b)
                return;

            Graphics g = e.Graphics;
            TrajectoriaPrevista ta = new TrajectoriaPrevista(vuelos.GetFlightPlan(a));
            TrajectoriaPrevista tb = new TrajectoriaPrevista(vuelos.GetFlightPlan(b));
            double durada = Math.Max(ta.GetMinutArribada(), tb.GetMinutArribada());
            if (durada <= 0)
                durada = 1;

            // Es calcula la distància en 200 punts i es busca la més gran per saber l'escala vertical
            int punts = 200;
            double[] distancies = new double[punts + 1];
            double maxDistancia = distanciaSeguridad;
            int k = 0;
            while (k <= punts)
            {
                distancies[k] = ta.DistanciaAlMinut(tb, durada * k / punts);
                if (distancies[k] > maxDistancia)
                    maxDistancia = distancies[k];
                k++;
            }
            maxDistancia = maxDistancia * 1.1;

            // Eixos amb 5 divisions (minuts a baix i distància a l'esquerra)
            Pen lapiz = new Pen(Color.Gray);
            SolidBrush pincel = new SolidBrush(Color.White);
            int d = 0;
            while (d <= 5)
            {
                float x = XMinut(durada * d / 5, durada);
                float y = YDistancia(maxDistancia * d / 5, maxDistancia);
                g.DrawLine(lapiz, x, margeDalt, x, pictureGrafica.Height - margeBaix);
                g.DrawLine(lapiz, margeEsquerra, y, pictureGrafica.Width - margeDreta, y);
                g.DrawString((durada * d / 5).ToString("0"), this.Font, pincel, x - 8, pictureGrafica.Height - margeBaix + 4);
                g.DrawString((maxDistancia * d / 5).ToString("0"), this.Font, pincel, 8, y - 8);
                d++;
            }
            g.DrawString("minuts", this.Font, pincel, pictureGrafica.Width - margeDreta - 45, pictureGrafica.Height - 18);
            g.DrawString("distància", this.Font, pincel, 4, 2);

            // Línia discontínua de la distància de seguretat
            lapiz.Color = Color.Red;
            lapiz.DashStyle = DashStyle.Dash;
            float ySeguretat = YDistancia(distanciaSeguridad, maxDistancia);
            g.DrawLine(lapiz, margeEsquerra, ySeguretat, pictureGrafica.Width - margeDreta, ySeguretat);
            pincel.Color = Color.Red;
            g.DrawString("distància de seguretat", this.Font, pincel, margeEsquerra + 4, ySeguretat - 18);

            // Corba: verda si estan separats, vermella si estan en conflicte
            lapiz.DashStyle = DashStyle.Solid;
            lapiz.Width = 3;
            k = 0;
            while (k < punts)
            {
                if (distancies[k] < distanciaSeguridad && distancies[k + 1] < distanciaSeguridad)
                    lapiz.Color = Color.Red;
                else
                    lapiz.Color = Color.LimeGreen;
                g.DrawLine(lapiz, XMinut(durada * k / punts, durada), YDistancia(distancies[k], maxDistancia),
                    XMinut(durada * (k + 1) / punts, durada), YDistancia(distancies[k + 1], maxDistancia));
                k++;
            }

            lapiz.Dispose();
            pincel.Dispose();
        }

        private void buttonTancar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
