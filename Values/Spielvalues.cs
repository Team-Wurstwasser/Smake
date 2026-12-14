using Smake.Enums;

namespace Smake.Values
{
    // Spieleinstellungen (werden gespeichert)
    public static class Spielvalues
    {
        public static int Maxfutter { get; set; }

        // Spielmodi
        public static bool Multiplayer { get; set; }
        public static Difficultys Difficulty { get; set; }
        public static Gamemodes Gamemode { get; set; }

        // Darstellung: nur geänderte Zeichen, keine Farben
        public static bool Performancemode { get; set; }

        // Pause zwischen zwei Spielschritten in ms (aus der Schwierigkeit abgeleitet)
        public static int Zeit { get; set; }
    }
}
