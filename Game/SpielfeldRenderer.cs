using Smake.Helper;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Game
{
    // Zeichnet das Spielfeld in die Konsole und aktualisiert dabei nur, was sich seit dem letzten Frame geändert hat
    public class SpielfeldRenderer
    {
        static readonly string Trennlinie = "  " + ConsoleUi.Linie;

        // Zuletzt gezeichnetes Frame, damit nur Änderungen ausgegeben werden
        readonly char[,] prevGrid = new char[GameData.Hoehe, GameData.Weite];
        readonly ConsoleColor[,] prevFarbe = new ConsoleColor[GameData.Hoehe, GameData.Weite];

        // Setzt Spielfeld und Anzeige zurück: Rahmen, leere Fläche
        public void Initialisiere()
        {
            Console.Clear();
            Spielfeld.Initialisiere();

            int rows = Spielfeld.Grid.GetLength(0);
            int cols = Spielfeld.Grid.GetLength(1);

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < cols; x++)
                {
                    prevGrid[y, x] = Spielfeld.IstRand(x, y) ? Skinvalues.RandSkin : '\0';
                    prevFarbe[y, x] = (ConsoleColor)(-1); // erzwingt das erste Zeichnen
                }
            }

            RenderRand();
        }

        static void RenderRand()
        {
            int rows = Spielfeld.Grid.GetLength(0);
            int cols = Spielfeld.Grid.GetLength(1);

            if (Spielvalues.Performancemode)
                Console.ResetColor();
            else
                Console.ForegroundColor = Skinvalues.RandFarbe;

            // Obere und untere Randlinie
            for (int x = 0; x < cols; x++)
            {
                Console.SetCursorPosition(x, 0);
                Console.Write(Skinvalues.RandSkin);

                Console.SetCursorPosition(x, rows - 1);
                Console.Write(Skinvalues.RandSkin);
            }

            // Linke und rechte Randlinie
            for (int y = 1; y < rows - 1; y++)
            {
                Console.SetCursorPosition(0, y);
                Console.Write(Skinvalues.RandSkin);

                Console.SetCursorPosition(cols - 1, y);
                Console.Write(Skinvalues.RandSkin);
            }
        }

        public void Render()
        {
            if (Spielvalues.Performancemode)
                RenderPerformance();
            else
                RenderFull();
        }

        // Normaler Modus: Ausgabe mit Farben + farbiger Legende
        void RenderFull()
        {
            ConsoleColor aktuelleFarbe = Console.ForegroundColor;

            int rows = Spielfeld.Grid.GetLength(0) - 1;
            int cols = Spielfeld.Grid.GetLength(1) - 1;

            for (int y = 1; y < rows; y++)
            {
                for (int x = 2; x < cols - 1; x++)
                {
                    char zeichen = Spielfeld.Grid[y, x];
                    bool istLeer = zeichen == Spielfeld.Leer;
                    ConsoleColor farbe = istLeer ? prevFarbe[y, x] : BestimmeFarbe(x, y, zeichen);

                    // Neu zeichnen, wenn sich das Zeichen oder (bei sichtbaren Zeichen) die Farbe geändert hat
                    if (zeichen == prevGrid[y, x] && (istLeer || farbe == prevFarbe[y, x]))
                        continue;

                    // Bei Leerzeichen ist die Farbe egal, es wird keine Umfärbung nötig
                    if (istLeer)
                        farbe = aktuelleFarbe;

                    if (farbe != aktuelleFarbe)
                    {
                        Console.ForegroundColor = farbe;
                        aktuelleFarbe = farbe;
                    }

                    Console.SetCursorPosition(x, y);
                    Console.Write(zeichen);

                    prevGrid[y, x] = zeichen;
                    prevFarbe[y, x] = farbe;
                }

                var zeile = LegendenZeile(y);
                if (zeile.HasValue)
                {
                    var (text, legendenFarbe) = zeile.Value;

                    Console.SetCursorPosition(GameData.Weite, y);
                    if (legendenFarbe != aktuelleFarbe)
                    {
                        Console.ForegroundColor = legendenFarbe;
                        aktuelleFarbe = legendenFarbe;
                    }
                    Console.Write(text);
                }
            }

            Console.ResetColor();
        }

        // Performance-Modus: nur geänderte Zeichen, keine Farben
        void RenderPerformance()
        {
            int rows = Spielfeld.Grid.GetLength(0) - 1;
            int cols = Spielfeld.Grid.GetLength(1);

            for (int y = 1; y < rows; y++)
            {
                for (int x = 2; x < cols - 1; x++)
                {
                    if (Spielfeld.Grid[y, x] != prevGrid[y, x])
                    {
                        Console.SetCursorPosition(x, y);
                        Console.Write(Spielfeld.Grid[y, x]);
                        prevGrid[y, x] = Spielfeld.Grid[y, x];
                    }
                }

                var zeile = LegendenZeile(y);
                if (zeile.HasValue)
                {
                    Console.SetCursorPosition(cols + 1, y);
                    Console.Write(zeile.Value.Text);
                }
            }
        }

        // Eine Legendenzeile (Text + Farbe) oder null, wenn die Zeile leer bleibt
        static (string Text, ConsoleColor Farbe)? LegendenZeile(int y)
        {
            switch (y)
            {
                case 1:
                case 3:
                case 5:
                    return (Trennlinie, Skinvalues.RandFarbe);
                case 2:
                    return (LanguageSystem.Get("legende"), ConsoleColor.White);
                case 4:
                    return (PunkteZeile(Spielrunde.Player), Spielrunde.Player.HeadFarbe);
                case 6 when Spielvalues.Multiplayer:
                    return (PunkteZeile(Spielrunde.Player2), Spielrunde.Player2.HeadFarbe);
                case 7 when Spielvalues.Multiplayer:
                    return (Trennlinie, Skinvalues.RandFarbe);
                default:
                    return null;
            }
        }

        static string PunkteZeile(Player spieler)
        {
            string maxPunkte = Spielvalues.Gamemode.IstUnendlich() ? "∞" : GameData.MaxPunkte.ToString();
            return $"  {spieler.Name}: {spieler.Punkte}/{maxPunkte}";
        }

        // Farbe eines Zeichens (nur im normalen Modus gebraucht)
        static ConsoleColor BestimmeFarbe(int x, int y, char zeichen)
        {
            var spieler1 = Spielrunde.Player;
            var spieler2 = Spielrunde.Player2;

            if (x == spieler1.Kopf.X && y == spieler1.Kopf.Y)
                return spieler1.HeadFarbe;
            if (Spielvalues.Multiplayer && x == spieler2.Kopf.X && y == spieler2.Kopf.Y)
                return spieler2.HeadFarbe;
            if (zeichen == spieler1.TailSkin)
                return spieler1.TailFarbe;
            if (zeichen == spieler2.TailSkin)
                return spieler2.TailFarbe;
            if (zeichen == Skinvalues.MauerSkin)
                return Skinvalues.MauerFarbe;
            if (zeichen == Skinvalues.BombenSkin)
                return Skinvalues.BombenFarbe;
            if (zeichen == Skinvalues.SchluesselSkin)
                return Skinvalues.SchluesselFarbe;

            foreach (var futter in Spielrunde.Essen)
            {
                if (x == futter.Pos.X && y == futter.Pos.Y)
                    return futter.FoodFarbe;
            }

            return ConsoleColor.White;
        }
    }
}
