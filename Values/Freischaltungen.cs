using Smake.Speicher;

namespace Smake.Values
{
    // Welche Skins/Farben der Spieler im Shop freigeschaltet hat (Index = Position in GameData)
    public static class Freischaltungen
    {
        public static bool[] Tail { get; } = new bool[GameData.TailSkins.Length];
        public static bool[] Food { get; } = new bool[GameData.FoodSkins.Length];
        public static bool[] Rand { get; } = new bool[GameData.RandSkins.Length];
        public static bool[] Farben { get; } = new bool[GameData.Farben.Length];
    }
}
