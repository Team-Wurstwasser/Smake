namespace Smake.Values
{
    // Fortschritt des Spielers (wird gespeichert)
    public static class Spielstatus
    {
        public const int XpProLevel = 100;

        // Level und Experience
        public static int Coins { get; set; }
        public static int Xp { get; set; }

        // Wird aus den XP berechnet, damit es nie veraltet sein kann
        public static int Level => Xp / XpProLevel + 1;
        public static int XpImAktuellenLevel => Xp % XpProLevel;

        // Statistik
        public static int SpieleGesamt { get; set; }
        public static int Highscore { get; set; }
        public static int Gesamtcoins { get; set; }
    }
}
