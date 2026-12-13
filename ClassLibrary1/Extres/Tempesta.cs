using System;

namespace FlightLib
{
    // ===== FUNCIONALITAT EXTRA =====
    // Tempesta (zona de mal temps) en forma de cercle que es pot moure en línia recta.
    // La velocitat és en unitats per hora (com la dels avions) i el rumb en graus: 0 = nord (amunt),
    // 90 = est (dreta), 180 = sud i 270 = oest.
    public class Tempesta
    {
        string nom;
        double x;
        double y;
        double radi;
        double velocitat;
        double rumb;
        TrajectoriaPrevista trajectoria;

        // Crea la tempesta amb el centre inicial (x, y), el radi, la velocitat i el rumb.
        // El rumb es passa a radians i es descompon en X i Y (a la pantalla la Y creix cap avall,
        // per això el nord és -Y).
        public Tempesta(string nom, double x, double y, double radi, double velocitat, double rumb)
        {
            this.nom = nom;
            this.x = x;
            this.y = y;
            this.radi = radi;
            this.velocitat = velocitat;
            this.rumb = rumb;

            double angle = rumb * Math.PI / 180;
            double vx = velocitat / 60 * Math.Sin(angle);
            double vy = -velocitat / 60 * Math.Cos(angle);
            trajectoria = new TrajectoriaPrevista(x, y, vx, vy);
        }

        public string GetNom()
        { return nom; }

        public double GetX()
        { return x; }

        public double GetY()
        { return y; }

        public double GetRadi()
        { return radi; }

        public double GetVelocitat()
        { return velocitat; }

        public double GetRumb()
        { return rumb; }

        public TrajectoriaPrevista GetTrajectoria()
        { return trajectoria; }
    }
}
