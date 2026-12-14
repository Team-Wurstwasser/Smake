using Smake.Enums;
using Smake.Game;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Menues
{
    public class MainMenu : MenuBase
    {
        // Ziel jedes Menüeintrags; die Reihenfolge entspricht "menu.items" in den Sprachdateien
        static readonly ViewType[] Ziele =
        [
            ViewType.Game,
            ViewType.Settings,
            ViewType.Shop,
            ViewType.SkinColors,
            ViewType.Statistics,
            ViewType.Instructions,
            ViewType.Exit
        ];

        string[] eintraege = [];

        protected override int ItemCount => Ziele.Length;

        protected override int MusikId => GameData.MusikDaten.Menue?.Main ?? 0;

        // Aus dem Hauptmenü gibt es kein Zurück
        protected override bool EscapeSchliesst => false;

        protected override void OnOpen()
        {
            SpeicherSystem.Speichern();

            // Im Performance-Modus gibt es keine Farben
            if (Spielvalues.Performancemode)
            {
                SkinManager.SetzeFarbenZurueck();
            }

            eintraege = LanguageSystem.GetArray("menu.items");
        }

        protected override void OnSelect(int auswahl)
        {
            NaechsteAnsicht = Ziele[auswahl - 1];
            Beenden();
        }

        protected override void Draw()
        {
            ZeichneTitel();

            Console.SetCursorPosition(0, 11);
            Console.WriteLine("╔" + new string('═', 30) + "╗");
            Console.WriteLine("║       SMAKE MAIN MENU        ║");
            Console.WriteLine("╠" + new string('═', 30) + "╣");

            for (int i = 0; i < eintraege.Length; i++)
            {
                Console.WriteLine($"║  {Zeiger(i + 1)} {eintraege[i],-25}║");
            }

            Console.WriteLine("╚" + new string('═', 30) + "╝");
        }

        static void ZeichneTitel()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
  ██████  ███▄ ▄███▓ ▄▄▄       ██ ▄█▀▓█████ 
▒██    ▒ ▓██▒▀█▀ ██▒▒████▄     ██▄█▒ ▓█   ▀ 
░ ▓██▄   ▓██    ▓██░▒██  ▀█▄  ▓███▄░ ▒███   
  ▒   ██▒▒██    ▒██ ░██▄▄▄▄██ ▓██ █▄ ▒▓█  ▄ 
▒██████▒▒▒██▒   ░██▒ ▓█   ▓██▒▒██▒ █▄░▒████▒
▒ ▒▓▒ ▒ ░░ ▒░   ░  ░ ▒▒   ▓▒█░▒ ▒▒ ▓▒░░ ▒░ ░
░ ░▒  ░ ░░  ░      ░  ▒   ▒▒ ░░ ░▒ ▒░ ░ ░  ░
░  ░  ░  ░      ░     ░   ▒   ░ ░░ ░    ░   
      ░         ░         ░  ░░  ░      ░  ░
");
            Console.ResetColor();
        }
    }
}
