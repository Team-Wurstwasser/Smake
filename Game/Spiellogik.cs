using Smake.Enums;
using Smake.Game.Gegenstaende;
using Smake.Game.Struct;
using Smake.Helper;
using Smake.SFX;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Game
{
    // Spielablauf: Runde vorbereiten, Spielschritte ausführen, Kollisionen und Spielende prüfen
    public class Spiellogik : IView
    {
        readonly SpielfeldRenderer renderer = new();

        public ViewType Run()
        {
            Sounds.Melodie(MusikSelector.Selector());

            Neustart();
            renderer.Render();

            Thread.Sleep(5);

            Steuerung input = new();

            do
            {
                Update();           // Spielerpositionen aktualisieren
                renderer.Render();  // Spielfeld neu zeichnen

                Thread.Sleep(Spielvalues.Zeit); // Spieltempo regulieren

                // Eingaben auf 1 pro Tick beschränken
                Spielrunde.Player.Aenderung = true;
                if (Spielvalues.Multiplayer)
                {
                    Spielrunde.Player2.Aenderung = true;
                }
            }
            while (Spielrunde.Gameovertype == GameOverType.None);

            Belohnung.Vergeben();

            input.StopInputStream(); // Auf Ende des Eingabethreads warten, damit das Spiel sauber beendet wird

            return GameOverScreen.Zeige();
        }

        // Alle Variablen auf den Startwert setzen
        void Neustart()
        {
            Spielrunde.Zuruecksetzen();
            SpeicherSystem.Speichern();

            Spielrunde.Gameovertype = GameOverType.None;
            Spielvalues.Zeit = GameData.SpielSchwierigkeit.Fuer(Spielvalues.Difficulty);

            renderer.Initialisiere();

            Spielrunde.Player.Neustart();
            if (Spielvalues.Multiplayer)
            {
                Spielrunde.Player2.Neustart();
            }

            ErzeugeFutter();
        }

        static void ErzeugeFutter()
        {
            // Zufallsfarben nur einmal bestimmen, nicht pro Futter
            List<int> freigeschalteteFarben = FreigeschalteteFarbIndizes();

            for (int i = 0; i < Spielvalues.Maxfutter; i++)
            {
                ConsoleColor farbe = Skinvalues.FoodfarbeRandom
                    ? GameData.Farben[freigeschalteteFarben[RandomHelper.Next(freigeschalteteFarben.Count)]]
                    : Skinvalues.FoodFarbe;

                Spielrunde.Essen.Add(new Futter(Skinvalues.FoodSkin, farbe));
            }
        }

        static List<int> FreigeschalteteFarbIndizes()
        {
            List<int> indizes = [0]; // Weiß ist immer dabei

            for (int i = 1; i < Freischaltungen.Farben.Length; i++)
            {
                if (Freischaltungen.Farben[i])
                    indizes.Add(i);
            }

            return indizes;
        }

        // Aktualisiert die Positionen der Spieler anhand der Eingabe
        static void Update()
        {
            var spieler1 = Spielrunde.Player;
            var spieler2 = Spielrunde.Player2;

            // Zukünftige Positionen berechnen, bevor sich jemand bewegt
            Position neu1 = spieler1.NaechsteKopfPosition;
            Position neu2 = spieler2.NaechsteKopfPosition;

            // Kollisionen für beide Spieler prüfen, bevor sich jemand bewegt
            spieler1.IstKollidiert = PruefeKollision(spieler1, spieler2);
            if (Spielvalues.Multiplayer)
            {
                spieler2.IstKollidiert = PruefeKollision(spieler2, spieler1);
            }

            // Erreicht ein Spieler die Maximalpunkte, hat der andere verloren
            var (p1Tot, p1Max) = spieler1.Update(neu1, spieler2);
            bool spieler1Verliert = p1Tot;
            bool spieler2Verliert = p1Max;

            if (Spielvalues.Multiplayer)
            {
                var (p2Tot, p2Max) = spieler2.Update(neu2, spieler1);
                spieler2Verliert |= p2Tot;
                spieler1Verliert |= p2Max;
            }

            GameoverCheck(spieler1Verliert, spieler2Verliert);
        }

        static bool PruefeKollision(Player spieler, Player gegner)
        {
            Position ziel = spieler.NaechsteKopfPosition;

            // Babymode: nur der Rand zählt
            if (Spielvalues.Gamemode.IstBabymode())
            {
                return Spielfeld.Lese(ziel) == Skinvalues.RandSkin;
            }

            // Kopf-an-Kopf: beide wollen im selben Tick dasselbe Feld betreten
            if (Spielvalues.Multiplayer
                && spieler.BewegtSich
                && gegner.BewegtSich
                && ziel == gegner.NaechsteKopfPosition)
            {
                return true;
            }

            char feld = Spielfeld.Lese(ziel);
            bool istFrei = feld == Spielfeld.Leer
                || feld == Skinvalues.FoodSkin
                || feld == Skinvalues.SchluesselSkin
                || ziel == spieler.Kopf;

            return !istFrei;
        }

        static void GameoverCheck(bool spieler1Tot, bool spieler2Tot)
        {
            if (spieler1Tot && spieler2Tot)
                Spielrunde.Gameovertype = GameOverType.Draw;
            else if (spieler1Tot)
                Spielrunde.Gameovertype = GameOverType.Player1;
            else if (spieler2Tot)
                Spielrunde.Gameovertype = GameOverType.Player2;
        }
    }
}
