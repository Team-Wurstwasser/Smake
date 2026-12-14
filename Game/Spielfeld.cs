using Smake.Game.Struct;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Game
{
    // Das Spielfeld als zweidimensionales Zeichen-Array (Zeile = Y, Spalte = X)
    public static class Spielfeld
    {
        public const char Leer = ' ';

        // Jede Zelle ist 2 Zeichen breit, damit sie in der Konsole quadratisch wirkt
        public const int ZellBreite = 2;

        public static char[,] Grid { get; } = new char[GameData.Hoehe, GameData.Weite];

        public static char Lese(Position pos) => Grid[pos.Y, pos.X];

        public static void Setze(Position pos, char zeichen) => Grid[pos.Y, pos.X] = zeichen;

        public static bool IstRand(int x, int y) =>
            y == 0 || y == Grid.GetLength(0) - 1 || x == 0 || x >= Grid.GetLength(1) - 1;

        // Rahmen setzen, Innenfläche leeren
        public static void Initialisiere()
        {
            for (int y = 0; y < Grid.GetLength(0); y++)
            {
                for (int x = 0; x < Grid.GetLength(1); x++)
                {
                    Grid[y, x] = IstRand(x, y) ? Skinvalues.RandSkin : Leer;
                }
            }
        }
    }
}
