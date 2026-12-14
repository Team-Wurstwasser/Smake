using Smake.Helper;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Menues
{
    public class Instructions : InfoSeite
    {
        protected override int MusikId => GameData.MusikDaten.Menue?.Anleitung ?? 0;

        protected override void Draw()
        {
            Console.Clear();
            Console.WriteLine(LanguageSystem.Get("anleitung.title"));
            Console.WriteLine(ConsoleUi.Linie);
            Console.WriteLine(LanguageSystem.Get("anleitung.goal", ("food", Skinvalues.FoodSkin)));
            Console.WriteLine();
            Console.WriteLine(LanguageSystem.Get("anleitung.controls"));
            Console.WriteLine();
            Console.WriteLine(LanguageSystem.Get("anleitung.player1"));
            Console.WriteLine(LanguageSystem.Get("anleitung.player2"));
            Console.WriteLine(LanguageSystem.Get("anleitung.collision"));
            Console.WriteLine(ConsoleUi.Linie);
            Console.WriteLine(LanguageSystem.Get("anleitung.back"));
        }
    }
}
