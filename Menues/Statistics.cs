using Smake.Helper;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Menues
{
    public class Statistics : InfoSeite
    {
        const int BalkenLaenge = 20;

        protected override int MusikId => GameData.MusikDaten.Menue?.Statistiken ?? 0;

        protected override void Draw()
        {
            Console.Clear();
            Console.WriteLine(LanguageSystem.Get("stats.title") + "\n ");
            Console.WriteLine(ConsoleUi.Linie + "\n ");

            int xpImLevel = Spielstatus.XpImAktuellenLevel;
            int gefuellt = xpImLevel * BalkenLaenge / Spielstatus.XpProLevel;
            string balken = new string('█', gefuellt).PadRight(BalkenLaenge, '-');

            // Durchschnittliche XP pro Spiel (0, solange noch kein Spiel gespielt wurde)
            int durchschnittXp = Spielstatus.SpieleGesamt > 0 ? Spielstatus.Xp / Spielstatus.SpieleGesamt : 0;

            Console.WriteLine(LanguageSystem.Get("stats.level", ("level", Spielstatus.Level)));
            Console.WriteLine(LanguageSystem.Get("stats.progress", ("bar", balken), ("points", xpImLevel)));
            Console.WriteLine();
            Console.WriteLine(ConsoleUi.Linie);
            Console.WriteLine(LanguageSystem.Get("stats.totalGames", ("games", Spielstatus.SpieleGesamt)));
            Console.WriteLine(LanguageSystem.Get("stats.highscore", ("highscore", Spielstatus.Highscore)));
            Console.WriteLine(LanguageSystem.Get("stats.avgXp", ("avgxp", durchschnittXp)));
            Console.WriteLine(LanguageSystem.Get("stats.totalCoins", ("totalcoins", Spielstatus.Gesamtcoins)));
            Console.WriteLine(LanguageSystem.Get("stats.currentCoins", ("coins", Spielstatus.Coins)));
            Console.WriteLine(ConsoleUi.Linie);
            Console.WriteLine(LanguageSystem.Get("stats.back"));
        }
    }
}
