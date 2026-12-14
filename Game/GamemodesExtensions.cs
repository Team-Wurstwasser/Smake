using Smake.Enums;

namespace Smake.Game
{
    // Kleine Helfer, damit die Modus-Abfragen nicht überall ausgeschrieben werden müssen
    public static class GamemodesExtensions
    {
        public static bool IstBabymode(this Gamemodes modus) =>
            modus is Gamemodes.Babymode or Gamemodes.BabymodeUnendlich;

        public static bool IstUnendlich(this Gamemodes modus) =>
            modus is Gamemodes.Unendlich or Gamemodes.BabymodeUnendlich;
    }
}
