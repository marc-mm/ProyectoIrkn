using System.Collections.Generic;

namespace FlightLib
{
    // ===== FUNCIONALITAT EXTRA =====
    // Llista dels conflictes que hi haurà entre els vols si se simula des de l'inici,
    // ordenada pel minut en què comença cada conflicte (el més urgent primer).
    public class PrediccioConflictes
    {
        List<ConflictePrevist> conflictes = new List<ConflictePrevist>();

        // Calcula la predicció de cada parella de vols de la llista i es queda les que tindran conflicte.
        public PrediccioConflictes(FlightPlanList vuelos, double distanciaSeguridad)
        {
            // La trajectòria de cada vol es calcula un sol cop i es fa servir per a totes les parelles
            List<TrajectoriaPrevista> trajectories = new List<TrajectoriaPrevista>();
            int i = 0;
            while (i < vuelos.GetNumber())
            {
                trajectories.Add(new TrajectoriaPrevista(vuelos.GetFlightPlan(i)));
                i++;
            }

            i = 0;
            while (i < vuelos.GetNumber())
            {
                int j = i + 1;
                while (j < vuelos.GetNumber())
                {
                    ConflictePrevist c = new ConflictePrevist(vuelos.GetFlightPlan(i).GetId(), trajectories[i],
                        vuelos.GetFlightPlan(j).GetId(), trajectories[j], distanciaSeguridad);
                    if (c.HiHaConflicte())
                        AfegirOrdenat(c);
                    j++;
                }
                i++;
            }
        }

        // Afegeix el conflicte a la llista just abans del primer que comenci més tard que ell.
        private void AfegirOrdenat(ConflictePrevist c)
        {
            int k = 0;
            while (k < conflictes.Count && conflictes[k].GetMinutInici() <= c.GetMinutInici())
                k++;
            conflictes.Insert(k, c);
        }

        public int GetNumero()
        {
            return conflictes.Count;
        }

        // Retorna el conflicte de la posició i, o null si no existeix.
        public ConflictePrevist GetConflicte(int i)
        {
            if (i < 0 || i >= conflictes.Count)
                return null;
            return conflictes[i];
        }
    }
}
