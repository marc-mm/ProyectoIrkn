using FlightLib;

namespace WinFormsApp4
{
    // ===== FUNCIONALITAT EXTRA =====
    // Dibuixa el mapa de l'espai aeri (de 0 a 800) que fan servir les finestres de les eines avançades:
    // una quadrícula com la d'un radar, les rutes dels vols i els avions.
    public class Extra_Mapa
    {
        Color[] colores = { Color.DodgerBlue, Color.LimeGreen, Color.Orange, Color.Magenta, Color.Cyan, Color.Yellow, Color.White, Color.HotPink };

        // Retorna l'escala per dibuixar l'espai aeri de 800 x 800 dins del control rebut (on es dibuixa el mapa).
        public float Escala(Control mapa)
        {
            return mapa.Width / 800F;
        }

        // Retorna el color del vol de la posició i (els mateixos colors que a la simulació).
        public Color ColorVuelo(int i)
        {
            return colores[i % colores.Length];
        }

        // Dibuixa una línia de la quadrícula cada 100 unitats, amb el valor de la coordenada.
        public void DibuixarFons(Graphics g, Font font)
        {
            Pen lapiz = new Pen(Color.FromArgb(0, 70, 0));
            SolidBrush pincel = new SolidBrush(Color.FromArgb(0, 150, 0));
            int c = 100;
            while (c < 800)
            {
                g.DrawLine(lapiz, c, 0, c, 800);
                g.DrawLine(lapiz, 0, c, 800, c);
                g.DrawString(c.ToString(), font, pincel, c + 2, 2);
                g.DrawString(c.ToString(), font, pincel, 2, c + 2);
                c = c + 100;
            }
            lapiz.Dispose();
            pincel.Dispose();
        }

        // Dibuixa la ruta de cada vol amb el seu color, un punt a l'origen i el seu identificador.
        public void DibuixarRutes(Graphics g, FlightPlanList vuelos, Font font)
        {
            Pen lapiz = new Pen(Color.White);
            SolidBrush pincel = new SolidBrush(Color.White);
            int i = 0;
            while (i < vuelos.GetNumber())
            {
                FlightPlan vuelo = vuelos.GetFlightPlan(i);
                float ix = (float)vuelo.GetInitialPosition().GetX();
                float iy = (float)vuelo.GetInitialPosition().GetY();
                lapiz.Color = ColorVuelo(i);
                pincel.Color = ColorVuelo(i);
                g.DrawLine(lapiz, ix, iy, (float)vuelo.GetFinalPosition().GetX(), (float)vuelo.GetFinalPosition().GetY());
                g.FillEllipse(pincel, ix - 4, iy - 4, 8, 8);
                g.DrawString(vuelo.GetId(), font, pincel, ix + 6, iy - 20);
                i++;
            }
            lapiz.Dispose();
            pincel.Dispose();
        }

        // Dibuixa l'avió del vol a la posició p com un triangle que apunta cap al seu destí.
        // (ux, uy) és la direcció del vol i (-uy, ux) la perpendicular, per fer les ales.
        public void DibuixarAvio(Graphics g, FlightPlan vuelo, Position p, Color color)
        {
            double ux = 0;
            double uy = -1;
            double llargada = vuelo.GetInitialPosition().Distancia(vuelo.GetFinalPosition());
            if (llargada > 0)
            {
                ux = (vuelo.GetFinalPosition().GetX() - vuelo.GetInitialPosition().GetX()) / llargada;
                uy = (vuelo.GetFinalPosition().GetY() - vuelo.GetInitialPosition().GetY()) / llargada;
            }

            float x = (float)p.GetX();
            float y = (float)p.GetY();
            PointF[] triangle = new PointF[3];
            triangle[0] = new PointF(x + (float)(ux * 12), y + (float)(uy * 12));
            triangle[1] = new PointF(x - (float)(ux * 8 - uy * 8), y - (float)(uy * 8 + ux * 8));
            triangle[2] = new PointF(x - (float)(ux * 8 + uy * 8), y - (float)(uy * 8 - ux * 8));

            SolidBrush pincel = new SolidBrush(color);
            g.FillPolygon(pincel, triangle);
            pincel.Dispose();
        }
    }
}
