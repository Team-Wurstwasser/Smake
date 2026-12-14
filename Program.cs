using Smake.Enums;
using Smake.Game;
using Smake.Menues;
using Smake.SFX;
using Smake.Speicher;

namespace Smake
{
    public static class Program
    {
        // Welche Ansicht zu welchem ViewType gehört. ViewType.Exit hat keine Ansicht und beendet das Programm.
        static readonly Dictionary<ViewType, Func<IView>> Ansichten = new()
        {
            [ViewType.MainMenu] = () => new MainMenu(),
            [ViewType.Game] = () => new Spiellogik(),
            [ViewType.Settings] = () => new Settings(),
            [ViewType.Shop] = () => new Shop(),
            [ViewType.SkinColors] = () => new SkinColors(),
            [ViewType.Statistics] = () => new Statistics(),
            [ViewType.Instructions] = () => new Instructions()
        };

        static void Main()
        {
            Initialisiere();
            FrageSpielernamen();

            // Jede Ansicht läuft, bis sie verlassen wird, und nennt die nächste
            ViewType aktuell = ViewType.MainMenu;
            while (Ansichten.TryGetValue(aktuell, out var erzeugeAnsicht))
            {
                aktuell = erzeugeAnsicht().Run();
            }
        }

        // Reihenfolge ist wichtig: Sprache vor allen Texten, Konfiguration vor Sound und Spielstand
        static void Initialisiere()
        {
            Logger.Log.LoggerLevel = Logger.Log.Level.Disabled;

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Smake";

            LanguageSystem.Laden();

            // Mauszeiger im Konsolenfenster ausblenden
            Console.CursorVisible = false;

            GameData.LoadAllConfigs();
            Sounds.Init();

            SpeicherSystem.Laden();
        }

        // Eingaben für Spielernamen
        static void FrageSpielernamen()
        {
            Sounds.Melodie(GameData.MusikDaten.Menue?.Eingabe ?? 0);

            Console.Clear();

            Console.Write(LanguageSystem.Get("input.player1"));
            Spielrunde.Player.Name = Console.ReadLine();

            Console.Clear();

            Console.Write(LanguageSystem.Get("input.player2"));
            Spielrunde.Player2.Name = Console.ReadLine();

            Console.Clear();
        }
    }
}
