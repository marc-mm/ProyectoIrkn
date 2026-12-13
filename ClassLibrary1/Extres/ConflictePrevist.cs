using System;

namespace FlightLib
{
    // ===== FUNCIONALITAT EXTRA =====
    // Predicció de la trobada entre dues trajectòries (dos avions, o un avió i una tempesta):
    // a quin minut estaran més a prop, a quina distància i a quin minut començarà el conflicte.
    public class ConflictePrevist
    {
        string nomA;
        string nomB;
        double distanciaSeguridad;
        double distanciaMinima;
        double minutMinim;      // minut en què estan més a prop
        double minutInici;      // minut en què comença el conflicte (-1 si no n'hi ha)
        Position puntA;         // on és A al minut de distància mínima
        Position puntB;         // on és B al minut de distància mínima

        // Calcula la predicció per a les trajectòries a i b (amb els seus noms) i la distància de seguretat.
        // Com a ConflictoFuturo, el temps es divideix en dos trams: 1) es mouen tots dos,
        // 2) des que arriba el primer fins que arriba el segon.
        public ConflictePrevist(string nomA, TrajectoriaPrevista a, string nomB, TrajectoriaPrevista b, double distanciaSeguridad)
        {
            this.nomA = nomA;
            this.nomB = nomB;
            this.distanciaSeguridad = distanciaSeguridad;
            distanciaMinima = double.MaxValue;
            minutMinim = 0;
            minutInici = -1;

            double primeraArribada = Math.Min(a.GetMinutArribada(), b.GetMinutArribada());
            double segonaArribada = Math.Max(a.GetMinutArribada(), b.GetMinutArribada());
            AnalitzarTram(a, b, 0, primeraArribada);
            AnalitzarTram(a, b, primeraArribada, segonaArribada);

            puntA = a.PosicioAlMinut(minutMinim);
            puntB = b.PosicioAlMinut(minutMinim);
        }

        // Estudia el tram entre els minuts inici i fi, en què la separació canvia a velocitat constant.
        // Separació: x(t) = dx + vx·t, y(t) = dy + vy·t, i d²(t) = v²·t² + 2·p·t + (dx² + dy²), amb p = dx·vx + dy·vy.
        // Actualitza la distància mínima i, si encara no se sap, el minut en què comença el conflicte.
        private void AnalitzarTram(TrajectoriaPrevista a, TrajectoriaPrevista b, double inici, double fi)
        {
            Position posA = a.PosicioAlMinut(inici);
            Position posB = b.PosicioAlMinut(inici);
            double dx = posB.GetX() - posA.GetX();
            double dy = posB.GetY() - posA.GetY();

            // Velocitat relativa de B respecte d'A (el que ja ha arribat no es mou)
            double vx = 0;
            double vy = 0;
            if (b.EsMouAlMinut(inici))
            {
                vx = vx + b.GetVx();
                vy = vy + b.GetVy();
            }
            if (a.EsMouAlMinut(inici))
            {
                vx = vx - a.GetVx();
                vy = vy - a.GetVy();
            }

            double v2 = vx * vx + vy * vy;
            double p = dx * vx + dy * vy;
            double duracio = fi - inici;

            // Mínim de la paràbola (derivada = 0). Si cau fora del tram, el punt més proper és un extrem.
            double t = 0;
            if (v2 > 0)
                t = -p / v2;
            if (t < 0)
                t = 0;
            if (t > duracio)
                t = duracio;

            double x = dx + vx * t;
            double y = dy + vy * t;
            double d = Math.Sqrt(x * x + y * y);
            if (d < distanciaMinima)
            {
                distanciaMinima = d;
                minutMinim = inici + t;
            }

            // Inici del conflicte: quan d²(t) = s², és a dir v²·t² + 2·p·t + (dx² + dy² - s²) = 0.
            // De les dues solucions ens quedem la petita, que és quan s'apropen a menys de s.
            if (minutInici == -1)
            {
                double c = dx * dx + dy * dy - distanciaSeguridad * distanciaSeguridad;
                if (c < 0)
                    minutInici = inici;     // ja estan en conflicte quan comença el tram
                else if (v2 > 0)
                {
                    double discriminant = 4 * p * p - 4 * v2 * c;
                    if (discriminant >= 0)
                    {
                        double t1 = (-2 * p - Math.Sqrt(discriminant)) / (2 * v2);
                        if (t1 >= 0 && t1 <= duracio)
                            minutInici = inici + t1;
                    }
                }
            }
        }

        // Retorna true si en algun moment estaran més a prop que la distància de seguretat.
        public bool HiHaConflicte()
        {
            return distanciaMinima < distanciaSeguridad;
        }

        public string GetNomA()
        { return nomA; }

        public string GetNomB()
        { return nomB; }

        public double GetDistanciaMinima()
        { return distanciaMinima; }

        public double GetMinutMinim()
        { return minutMinim; }

        public double GetMinutInici()
        { return minutInici; }

        public Position GetPuntA()
        { return puntA; }

        public Position GetPuntB()
        { return puntB; }
    }
}
