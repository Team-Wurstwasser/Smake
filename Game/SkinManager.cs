using Smake.Speicher;
using Smake.Values;

namespace Smake.Game
{
    public static class SkinManager
    {
        // Setzt alle Farben auf die Grundfarbe (immer freigeschaltet)
        public static void SetzeFarbenZurueck()
        {
            ConsoleColor standard = GameData.Farben[0];

            Skinvalues.RandFarbe = standard;
            Skinvalues.FoodFarbe = standard;
            Skinvalues.FoodfarbeRandom = false;

            foreach (var spieler in new[] { Spielrunde.Player, Spielrunde.Player2 })
            {
                spieler.TailFarbe = standard;
                spieler.HeadFarbe = standard;
            }
        }
    }
}
