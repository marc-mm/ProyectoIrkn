using System;

namespace FlightLib
{
    // ===== FUNCIONALITAT EXTRA =====
    // Moviment previst d'un objecte que va en línia recta a velocitat constant (un avió o una tempesta).
    // Permet saber on serà a qualsevol minut sense haver de moure'l de veritat.
    public class TrajectoriaPrevista
    {
        Position inicial;
        double vx;              // unitats que avança en X cada minut
        double vy;              // unitats que avança en Y cada minut
        double minutArribada;   // minut en què s'atura (double.MaxValue si no s'atura mai)

        // Crea la trajectòria d'un vol: surt de la posició inicial i va cap a la final a la seva velocitat (per hora).
        public TrajectoriaPrevista(FlightPlan vuelo)
        {
            inicial = vuelo.GetInitialPosition();
            Position desti = vuelo.GetFinalPosition();
            double distancia = inicial.Distancia(desti);
            double velocidadMinuto = vuelo.GetVelocidad() / 60;

            vx = 0;
            vy = 0;
            minutArribada = 0;
            if (distancia > 0 && velocidadMinuto > 0)
            {
                vx = velocidadMinuto * (desti.GetX() - inicial.GetX()) / distancia;
                vy = velocidadMinuto * (desti.GetY() - inicial.GetY()) / distancia;
                minutArribada = distancia / velocidadMinuto;
            }
        }

        // Crea la trajectòria d'una tempesta: surt de (x, y) i es mou sempre amb (vx, vy) unitats per minut.
        public TrajectoriaPrevista(double x, double y, double vx, double vy)
        {
            inicial = new Position(x, y);
            this.vx = vx;
            this.vy = vy;
            minutArribada = double.MaxValue;
        }

        public double GetVx()
        { return vx; }

        public double GetVy()
        { return vy; }

        public double GetMinutArribada()
        { return minutArribada; }

        // Retorna true si al minut t encara es mou (no ha arribat al destí).
        public bool EsMouAlMinut(double t)
        {
            return t < minutArribada;
        }

        // Retorna la posició on serà al minut t. Si ja ha arribat, es queda al punt d'arribada.
        public Position PosicioAlMinut(double t)
        {
            if (t > minutArribada)
                t = minutArribada;
            return new Position(inicial.GetX() + vx * t, inicial.GetY() + vy * t);
        }

        // Retorna la distància que hi haurà al minut t entre aquesta trajectòria i l'altra.
        public double DistanciaAlMinut(TrajectoriaPrevista altra, double t)
        {
            return PosicioAlMinut(t).Distancia(altra.PosicioAlMinut(t));
        }
    }
}
