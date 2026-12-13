using System.Collections.Generic;

namespace FlightLib
{
    // ===== FUNCIONALITAT EXTRA =====
    // Prepara els correus per avisar cada companyia dels canvis de velocitat dels seus vols.
    public class AvisosCompanyies
    {
        FlightPlanList vuelos;

        public AvisosCompanyies(FlightPlanList vuelos)
        {
            this.vuelos = vuelos;
        }

        // Retorna el nom de cada companyia que té algun vol amb la velocitat canviada (sense repetir-ne cap).
        public List<string> CompanyiesAfectades()
        {
            List<string> companyies = new List<string>();
            int i = 0;
            while (i < vuelos.GetNumber())
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                if (vuelo.GetVelocidad() != vuelo.GetVelocidadOriginal() && !companyies.Contains(vuelo.GetCompania()))
                    companyies.Add(vuelo.GetCompania());
                i++;
            }
            return companyies;
        }

        // Retorna els vols de la companyia que tenen la velocitat canviada, separats per comes (ex: "IB101, IB204").
        public string VolsAfectats(string compania)
        {
            string vols = "";
            int i = 0;
            while (i < vuelos.GetNumber())
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                if (vuelo.GetCompania() == compania && vuelo.GetVelocidad() != vuelo.GetVelocidadOriginal())
                {
                    if (vols != "")
                        vols = vols + ", ";
                    vols = vols + vuelo.GetId();
                }
                i++;
            }
            return vols;
        }

        // Retorna l'assumpte del correu per a la companyia.
        public string AssumpteCorreu(string compania)
        {
            return "Canvis de velocitat dels vols de " + compania;
        }

        // Retorna el text del correu per a la companyia, amb una línia per a cada vol seu amb la velocitat canviada.
        public string TextCorreu(string compania)
        {
            string text = "Benvolguts,\r\n\r\n";
            text = text + "Per evitar conflictes de separació a l'espai aeri, s'han modificat les velocitats ";
            text = text + "dels vols següents de " + compania + ":\r\n\r\n";

            int i = 0;
            while (i < vuelos.GetNumber())
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                if (vuelo.GetCompania() == compania && vuelo.GetVelocidad() != vuelo.GetVelocidadOriginal())
                {
                    text = text + "   - Vol " + vuelo.GetId() + ": velocitat anterior " + vuelo.GetVelocidadOriginal().ToString("0.00") +
                        ", velocitat nova " + vuelo.GetVelocidad().ToString("0.00") + "\r\n";
                }
                i++;
            }

            text = text + "\r\nSi us plau, informeu-ne les tripulacions.\r\n\r\n";
            text = text + "Salutacions,\r\nControl de trànsit aeri";
            return text;
        }
    }
}
