using SharpDX.XInput;
using Smake.Enums;
using Smake.Input;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Game
{
    // Ergebnisanzeige nach einer Runde und Auswahl, wie es weitergeht
    public static class GameOverScreen
    {
        static readonly string Doppellinie = new('═', 37);

        // Zeigt das Ergebnis und liefert die Ansicht, die der Spieler danach gewählt hat
        // (Game = neue Runde, MainMenu = zurück ins Menü)
        public static ViewType Zeige()
        {
            Console.Clear();
            Console.WriteLine(Doppellinie);
            Console.WriteLine("            GAME OVER              ");
            Console.WriteLine(Doppellinie);
            Console.WriteLine();

            ZeigeErgebnis();

            if (Spielrunde.Gameovertype != GameOverType.Exit)
            {
                Console.WriteLine();
                Console.WriteLine(Doppellinie);
            }
            Console.WriteLine(LanguageSystem.Get("gameover.backToMenu"));
            Console.WriteLine(LanguageSystem.Get("gameover.restart"));

            return WarteAufAuswahl();
        }

        static void ZeigeErgebnis()
        {
            var spieler1 = Spielrunde.Player;
            var spieler2 = Spielrunde.Player2;
            bool multiplayer = Spielvalues.Multiplayer;

            switch (Spielrunde.Gameovertype)
            {
                case GameOverType.Draw:
                    Console.WriteLine(LanguageSystem.Get("gameover.draw"));
                    if (multiplayer)
                    {
                        ZeigePunkte(spieler1);
                        ZeigePunkte(spieler2);
                    }
                    break;

                // Spieler 1 ist gestorben -> Spieler 2 gewinnt
                case GameOverType.Player1:
                    if (multiplayer)
                        ZeigeGewinner(gewinner: spieler2, verlierer: spieler1);
                    else
                        ZeigeEinzelspielerErgebnis(gewonnen: false);
                    break;

                // Spieler 2 ist gestorben (oder Spieler 1 hat die Maximalpunkte) -> Spieler 1 gewinnt
                case GameOverType.Player2:
                    if (multiplayer)
                        ZeigeGewinner(gewinner: spieler1, verlierer: spieler2);
                    else
                        ZeigeEinzelspielerErgebnis(gewonnen: true);
                    break;
            }
        }

        static void ZeigeEinzelspielerErgebnis(bool gewonnen)
        {
            string schluessel = gewonnen ? "gameover.win" : "gameover.lose";

            Console.WriteLine(LanguageSystem.Get(schluessel));
            Console.WriteLine(LanguageSystem.Get(schluessel + "Points", ("points", Spielrunde.Player.Punkte)));
        }

        static void ZeigeGewinner(Player gewinner, Player verlierer)
        {
            Console.WriteLine(LanguageSystem.Get("gameover.playerWins", ("player", gewinner.Name)));
            Console.WriteLine(LanguageSystem.Get("gameover.points", ("points", gewinner.Punkte)));
            ZeigePunkte(verlierer);
        }

        static void ZeigePunkte(Player spieler)
        {
            Console.WriteLine(LanguageSystem.Get("gameover.playerPoints", ("player", spieler.Name), ("points", spieler.Punkte)));
        }

        // Wartet auf Enter/A (neue Runde) oder Escape/Start/Back/B (Menü)
        static ViewType WarteAufAuswahl()
        {
            Controller controller = new(UserIndex.One);

            // Vorherige Tastatur-Reste im Puffer leeren
            LeerePuffer();

            ViewType? auswahl = null;

            while (auswahl == null)
            {
                if (Console.KeyAvailable)
                {
                    auswahl = LeseTaste(Console.ReadKey(true).Key);
                }
                else if (GamepadHelper.TryRead(controller, out var gamepad))
                {
                    auswahl = LeseController(gamepad);
                }

                if (auswahl == null)
                {
                    Thread.Sleep(5); // CPU schonen
                }
            }

            LeerePuffer();

            return auswahl.Value;
        }

        static void LeerePuffer()
        {
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }
        }

        static ViewType? LeseTaste(ConsoleKey key) => key switch
        {
            ConsoleKey.Enter => ViewType.Game,
            ConsoleKey.Escape => ViewType.MainMenu,
            _ => null
        };

        static ViewType? LeseController(Gamepad gamepad)
        {
            // Abbrechen hat Vorrang vor Bestätigen
            ViewType? auswahl = gamepad.IstAbbrechen() ? ViewType.MainMenu
                : gamepad.IstBestaetigen() ? ViewType.Game
                : null;

            if (auswahl != null)
            {
                Thread.Sleep(200); // Taste nicht ins nächste Menü durchreichen
            }

            return auswahl;
        }
    }
}
