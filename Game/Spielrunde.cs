using Smake.Enums;
using Smake.Game.Gegenstaende;
using Smake.Game.Struct;
using Smake.Speicher;
using Smake.Speicher.Config;

namespace Smake.Game
{
    // Zustand der laufenden Spielrunde, der von Spiellogik, Steuerung, Spielern, Gegenständen
    // und Speicherung gemeinsam genutzt wird
    public static class Spielrunde
    {
        static volatile GameOverType gameovertype;

        // Wird auch vom Eingabe-Thread gesetzt (Escape), deshalb volatile
        public static GameOverType Gameovertype
        {
            get => gameovertype;
            set => gameovertype = value;
        }

        public static Player Player { get; } = ErstelleSpieler(GameData.Startpositionen.Spieler1);

        public static Player Player2 { get; } = ErstelleSpieler(GameData.Startpositionen.Spieler2);

        public static List<Futter> Essen { get; private set; } = [];

        public static List<Gegenstand> Mauer { get; private set; } = [];

        // Futter und Mauern der letzten Runde vergessen
        public static void Zuruecksetzen()
        {
            Essen = [];
            Mauer = [];
        }

        static Player ErstelleSpieler(SpielerPosition start) =>
            new(new Position(start.X, start.Y), GameData.TailStartLaenge);
    }
}
