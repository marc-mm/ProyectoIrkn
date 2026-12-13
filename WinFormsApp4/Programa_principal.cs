using FlightLib;

namespace WinFormsApp4
{
    // Finestra principal: menú de l'aplicació i dades de la simulació.
    public partial class Programa_principal : Form
    {
        FlightPlanList vuelos = new FlightPlanList();
        double distanciaSeguridad = 0;
        double tiempoCiclo = 0;
        string usuario;

        // Rep el nom de l'usuari que ha iniciat sessió.
        public Programa_principal(string usuario)
        {
            InitializeComponent();
            Tema.Aplicar(this);
            this.usuario = usuario;
            MostrarEstado();
            MostrarData();
        }

        // Escriu la data i l'hora actuals a dalt a la dreta.
        private void MostrarData()
        {
            labelData.Text = DateTime.Now.ToString("dddd, d MMMM yyyy") + "\n" + DateTime.Now.ToString("HH:mm:ss");
        }

        // Cada segon actualitza el rellotge.
        private void timerRellotge_Tick(object sender, EventArgs e)
        {
            MostrarData();
        }

        // Canvia entre mode fosc i mode clar i torna a pintar la finestra.
        private void buttonMode_Click(object sender, EventArgs e)
        {
            Tema.CanviarMode();
            Tema.Aplicar(this);
            if (Tema.Fosc)
            {
                buttonMode.Text = "☀ Mode clar";
                menuExtres.ForeColor = Color.LightSkyBlue;
            }
            else
            {
                buttonMode.Text = "🌙 Mode fosc";
                menuExtres.ForeColor = Color.DarkBlue;
            }
        }

        // Mostra a la finestra la salutació, els vols carregats i els paràmetres de simulació.
        private void MostrarEstado()
        {
            string salutacio = "Bona nit";
            if (DateTime.Now.Hour >= 6 && DateTime.Now.Hour < 14)
                salutacio = "Bon dia";
            else if (DateTime.Now.Hour >= 14 && DateTime.Now.Hour < 21)
                salutacio = "Bona tarda";
            string estado = "👋 " + salutacio + ", " + usuario + "!\n\n";
            estado = estado + "Plans de vol carregats: " + vuelos.GetNumber() + "\n";
            if (distanciaSeguridad > 0)
                estado = estado + "Distància de seguretat: " + distanciaSeguridad + "\nTemps de cicle: " + tiempoCiclo + "\n";
            else
                estado = estado + "Distància de seguretat i temps de cicle: sense introduir\n";
            estado = estado + "\nPassos: 1) Carregar o introduir vols   2) Dades simulació   3) Simulació";
            labelEstado.Text = estado;
        }

        // Deixa triar un fitxer de plans de vol i el carrega. Si té errors, avisa i no canvia els vols actuals.
        private void menuCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Fitxers de text (*.txt)|*.txt";
            if (dialogo.ShowDialog() != DialogResult.OK)
                return;

            FlightPlanList nuevaLista = new FlightPlanList();
            int resultado = nuevaLista.CargarFichero(dialogo.FileName);

            if (resultado == -1)
                MessageBox.Show("No s'ha trobat el fitxer");
            else if (resultado > 0)
                MessageBox.Show("Error a la línia " + resultado + " del fitxer.\nCada línia ha de ser: id companyia xInicial yInicial xFinal yFinal velocitat\n(coordenades entre 0 i 799 i velocitat més gran que 0)");
            else if (nuevaLista.GetNumber() == 0)
                MessageBox.Show("El fitxer no conté cap pla de vol");
            else
            {
                vuelos = nuevaLista;
                MessageBox.Show("S'han carregat " + vuelos.GetNumber() + " plans de vol");
            }
            MostrarEstado();
        }

        // Obre la finestra per escriure plans de vol a mà. Els vols s'afegeixen a la llista actual.
        private void menuIntroducir_Click(object sender, EventArgs e)
        {
            Introducir_vuelos F2 = new Introducir_vuelos();
            F2.pon_vuelos(vuelos);
            F2.ShowDialog();
            MostrarEstado();
        }

        // Obre la finestra de paràmetres i, si s'han acceptat, guarda la distància de seguretat i el temps de cicle.
        private void menuDades_Click(object sender, EventArgs e)
        {
            Introducir_Parametros_Simulacion F3 = new Introducir_Parametros_Simulacion();
            F3.ShowDialog();

            if (F3.dame_distancia() > 0)
            {
                distanciaSeguridad = F3.dame_distancia();
                tiempoCiclo = F3.dame_ciclo();
            }
            MostrarEstado();
        }

        // Comprova que s'hagin introduït totes les dades i obre la simulació amb elles.
        private void menuSimulacio_Click(object sender, EventArgs e)
        {
            if (vuelos.GetNumber() == 0)
            {
                MessageBox.Show("Primer has de carregar o introduir plans de vol");
                return;
            }
            if (distanciaSeguridad <= 0 || tiempoCiclo <= 0)
            {
                MessageBox.Show("Primer has d'introduir la distància de seguretat i el temps de cicle");
                return;
            }

            Ventana_simulacion F4 = new Ventana_simulacion();
            F4.pon_vuelos(vuelos);
            F4.pon_distancia(distanciaSeguridad);
            F4.pon_ciclo(tiempoCiclo);
            F4.ShowDialog();
        }

        // Obre la finestra per veure, afegir i esborrar les companyies de la base de dades.
        private void menuCompanias_Click(object sender, EventArgs e)
        {
            Gestion_companias F6 = new Gestion_companias();
            F6.ShowDialog();
        }

        // =====================================================================
        // FUNCIONALITATS EXTRA (menú "Eines avançades")
        // Des d'aquí fins al final de la classe tot és codi de les funcionalitats extra.
        // Les finestres i les classes de les funcionalitats extra són a les carpetes Extres.
        // =====================================================================

        // Tempestes posades a l'espai aeri (es guarden aquí perquè no es perdin en tancar la finestra)
        ListaTempestes tempestes = new ListaTempestes();

        // Retorna true si ja hi ha vols i dades de simulació. Si no, avisa l'usuari.
        private bool DadesPreparades()
        {
            if (vuelos.GetNumber() == 0)
            {
                MessageBox.Show("Primer has de carregar o introduir plans de vol");
                return false;
            }
            if (distanciaSeguridad <= 0 || tiempoCiclo <= 0)
            {
                MessageBox.Show("Primer has d'introduir la distància de seguretat i el temps de cicle");
                return false;
            }
            return true;
        }

        // Obre la predicció de conflictes (quan començarà cada conflicte i on passarà).
        private void menuExtraPrediccio_Click(object sender, EventArgs e)
        {
            if (!DadesPreparades())
                return;
            Extra_Prediccio F = new Extra_Prediccio();
            F.pon_datos(vuelos, distanciaSeguridad);
            F.ShowDialog();
        }

        // Obre la gràfica de la distància entre dos vols al llarg del temps (calen almenys dos vols).
        private void menuExtraGrafica_Click(object sender, EventArgs e)
        {
            if (!DadesPreparades())
                return;
            if (vuelos.GetNumber() < 2)
            {
                MessageBox.Show("Per fer la gràfica calen almenys dos plans de vol");
                return;
            }
            Extra_Grafica F = new Extra_Grafica();
            F.pon_datos(vuelos, distanciaSeguridad);
            F.ShowDialog();
        }

        // Obre la finestra de tempestes.
        private void menuExtraTempestes_Click(object sender, EventArgs e)
        {
            if (!DadesPreparades())
                return;
            Extra_Tempestes F = new Extra_Tempestes();
            F.pon_datos(vuelos, tempestes, distanciaSeguridad, tiempoCiclo);
            F.ShowDialog();
        }

        // Obre la finestra per crear vols clicant al mapa i, en tancar-la, actualitza el nombre de vols.
        private void menuExtraCrearVol_Click(object sender, EventArgs e)
        {
            Extra_CrearVol F = new Extra_CrearVol();
            F.pon_vuelos(vuelos);
            F.ShowDialog();
            MostrarEstado();
        }

        // Obre la finestra per avisar per correu les companyies dels vols amb la velocitat canviada.
        private void menuExtraCorreu_Click(object sender, EventArgs e)
        {
            if (!vuelos.HayCambiosVelocidad())
            {
                MessageBox.Show("Encara no s'ha canviat la velocitat de cap vol");
                return;
            }
            Extra_Correu F = new Extra_Correu();
            F.pon_vuelos(vuelos);
            F.ShowDialog();
        }

        // ===================== FI FUNCIONALITATS EXTRA =====================
    }
}
