using Smake.Enums;

namespace Smake.Values
{
    // Spieleinstellungen
    public static class Spielvalues
    {
        public static int Maxfutter { get; set; }

        // Spielmodi
        public static bool Multiplayer { get; set; }
        public static Difficultys Difficulty { get; set; }
        public static Gamemodes Gamemode { get; set; }

        // Darstellung: nur geänderte Zeichen, keine Farben
        public static bool Performancemode { get; set; }

        // Pause zwischen zwei Spielschritten in ms
        public static int Zeit { get; set; }
    }
}
