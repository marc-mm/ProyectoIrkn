using System.Data;
using System.Diagnostics;
using FlightLib;

namespace WinFormsApp4
{
    // ===== FUNCIONALITAT EXTRA =====
    // Finestra per avisar per correu les companyies que tenen algun vol amb la velocitat canviada.
    // Obre el programa de correu de l'ordinador amb el destinatari, l'assumpte i el text ja escrits.
    public partial class Extra_Correu : Form
    {
        FlightPlanList vuelos;
        AvisosCompanyies avisos;

        public Extra_Correu()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        // Rep la llista de vols. Cal cridar-la abans d'obrir la finestra.
        public void pon_vuelos(FlightPlanList vuelos)
        {
            this.vuelos = vuelos;
        }

        // Omple la taula amb una fila per companyia afectada: nom, telèfon i email (de la base de dades)
        // i els vols amb la velocitat canviada.
        private void Extra_Correu_Load(object sender, EventArgs e)
        {
            avisos = new AvisosCompanyies(vuelos);
            List<string> companyies = avisos.CompanyiesAfectades();

            tablaCompanyies.ColumnCount = 4;
            tablaCompanyies.Columns[0].HeaderText = "Companyia";
            tablaCompanyies.Columns[1].HeaderText = "Telèfon";
            tablaCompanyies.Columns[2].HeaderText = "Email";
            tablaCompanyies.Columns[3].HeaderText = "Vols afectats";

            GestionCompanias bd = new GestionCompanias();
            bool bdOberta = bd.Iniciar() == 0;
            if (!bdOberta)
                MessageBox.Show("No s'ha trobat la base de dades de companyies (usuarios.db): no es podrà saber l'email");

            foreach (string compania in companyies)
            {
                string telefono = "no consta";
                string email = "no consta";
                if (bdOberta)
                {
                    DataTable dades = bd.BuscarCompania(compania);
                    if (dades != null && dades.Rows.Count == 1)
                    {
                        telefono = dades.Rows[0][1].ToString();
                        email = dades.Rows[0][2].ToString();
                    }
                }
                tablaCompanyies.Rows.Add(compania, telefono, email, avisos.VolsAfectats(compania));
            }
            if (bdOberta)
                bd.Cerrar();
        }

        // Retorna la fila seleccionada de la taula, o null si no n'hi ha cap.
        private DataGridViewRow FilaSeleccionada()
        {
            if (tablaCompanyies.SelectedRows.Count == 0)
                return null;
            return tablaCompanyies.SelectedRows[0];
        }

        // En triar una companyia es mostra el text del correu que se li enviarà.
        private void tablaCompanyies_SelectionChanged(object sender, EventArgs e)
        {
            DataGridViewRow fila = FilaSeleccionada();
            if (fila == null)
                textBoxCorreu.Text = "";
            else
                textBoxCorreu.Text = avisos.TextCorreu(fila.Cells[0].Value.ToString());
        }

        // Obre el programa de correu amb un missatge per a la companyia seleccionada. El text es codifica
        // amb Uri.EscapeDataString perquè els espais i els salts de línia es puguin posar dins l'adreça mailto.
        private void buttonObrir_Click(object sender, EventArgs e)
        {
            DataGridViewRow fila = FilaSeleccionada();
            if (fila == null)
            {
                MessageBox.Show("Primer clica una companyia de la llista");
                return;
            }
            string compania = fila.Cells[0].Value.ToString();
            string email = fila.Cells[2].Value.ToString();
            if (email == "no consta")
            {
                MessageBox.Show("La companyia " + compania + " no és a la base de dades. Afegeix-la al menú Companyies.");
                return;
            }

            string adreca = "mailto:" + email + "?subject=" + Uri.EscapeDataString(avisos.AssumpteCorreu(compania)) +
                "&body=" + Uri.EscapeDataString(avisos.TextCorreu(compania));
            try
            {
                ProcessStartInfo info = new ProcessStartInfo(adreca);
                info.UseShellExecute = true;
                Process.Start(info);
            }
            catch (Exception)
            {
                MessageBox.Show("No s'ha pogut obrir cap programa de correu. Pots copiar el text amb el botó \"Copiar el text\".");
            }
        }

        // Copia el text del correu al porta-retalls per poder-lo enganxar on calgui.
        private void buttonCopiar_Click(object sender, EventArgs e)
        {
            if (textBoxCorreu.Text == "")
            {
                MessageBox.Show("Primer clica una companyia de la llista");
                return;
            }
            Clipboard.SetText(textBoxCorreu.Text);
            MessageBox.Show("Text copiat");
        }

        private void buttonTancar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
