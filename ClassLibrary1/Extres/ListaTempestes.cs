using System;
using System.Collections.Generic;

namespace FlightLib
{
    // ===== FUNCIONALITAT EXTRA =====
    // Llista de tempestes de l'espai aeri. Permet saber quins vols hi entraran i buscar una velocitat
    // perquè un vol les esquivi.
    public class ListaTempestes
    {
        List<Tempesta> tempestes = new List<Tempesta>();
        int creades = 0;    // quantes tempestes s'han creat (per posar-los nom)

        // Retorna el nom per a una tempesta nova: T1, T2, T3... (encara que se n'hagi esborrat alguna).
        public string NouNom()
        {
            creades++;
            return "T" + creades;
        }

        public void Afegir(Tempesta t)
        {
            tempestes.Add(t);
        }

        // Esborra la tempesta de la posició i (si existeix).
        public void Eliminar(int i)
        {
            if (i >= 0 && i < tempestes.Count)
                tempestes.RemoveAt(i);
        }

        // Retorna la tempesta de la posició i, o null si no existeix.
        public Tempesta GetTempesta(int i)
        {
            if (i < 0 || i >= tempestes.Count)
                return null;
            return tempestes[i];
        }

        public int GetNumero()
        {
            return tempestes.Count;
        }

        // Retorna la predicció de la primera tempesta en què entrarà el vol (la de minut d'entrada més petit),
        // o null si no n'entra a cap. El vol entra a una tempesta quan la distància al centre és menor que el radi.
        public ConflictePrevist PrimeraTempesta(FlightPlan vuelo)
        {
            TrajectoriaPrevista trajectoriaVol = new TrajectoriaPrevista(vuelo);
            ConflictePrevist primera = null;
            foreach (Tempesta t in tempestes)
            {
                ConflictePrevist c = new ConflictePrevist(vuelo.GetId(), trajectoriaVol, t.GetNom(), t.GetTrajectoria(), t.GetRadi());
                if (c.HiHaConflicte() && (primera == null || c.GetMinutInici() < primera.GetMinutInici()))
                    primera = c;
            }
            return primera;
        }

        // Retorna true si al minut indicat la posició p és dins d'alguna tempesta.
        public bool DinsTempesta(Position p, double minut)
        {
            bool dins = false;
            int i = 0;
            while (i < tempestes.Count && !dins)
            {
                if (p.Distancia(tempestes[i].GetTrajectoria().PosicioAlMinut(minut)) < tempestes[i].GetRadi())
                    dins = true;
                i++;
            }
            return dins;
        }

        // Busca una velocitat perquè el vol i no entri a cap tempesta ni tingui conflicte amb cap altre vol.
        // Com BuscarVelocidad, prova variacions del 5% en 5% (alternant més lent i més ràpid) fins a ±95%.
        // Retorna la velocitat trobada (arrodonida a 2 decimals) o -1 si no n'hi ha cap.
        // La velocitat del vol no es modifica i la simulació queda reiniciada.
        public double BuscarVelocitat(FlightPlanList vuelos, int i, double distanciaSeguridad, double tiempoCiclo)
        {
            FlightPlan vuelo = vuelos.GetFlightPlan(i);
            double original = vuelo.GetVelocidad();
            double trobada = -1;
            int k = 1;

            while (k <= 19 && trobada == -1)
            {
                double mesLenta = Math.Round(original * (1 - 0.05 * k), 2);
                double mesRapida = Math.Round(original * (1 + 0.05 * k), 2);
                if (VelocitatValida(vuelos, i, mesLenta, distanciaSeguridad, tiempoCiclo))
                    trobada = mesLenta;
                else if (VelocitatValida(vuelos, i, mesRapida, distanciaSeguridad, tiempoCiclo))
                    trobada = mesRapida;
                k++;
            }

            vuelo.SetVelocidad(original);
            return trobada;
        }

        // Posa la velocitat v al vol i i retorna true si així no entra a cap tempesta
        // ni té conflicte amb cap altre vol.
        private bool VelocitatValida(FlightPlanList vuelos, int i, double v, double distanciaSeguridad, double tiempoCiclo)
        {
            vuelos.GetFlightPlan(i).SetVelocidad(v);
            if (PrimeraTempesta(vuelos.GetFlightPlan(i)) != null)
                return false;
            return !vuelos.ConflictoFuturo(i, distanciaSeguridad, tiempoCiclo);
        }
    }
}
