using Smake.Enums;
using Smake.Game.Struct;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Game
{
    public class Player(Position startPosition, int tailStartLaenge)
    {
        // Maximale Segmentanzahl: jede Zelle ist 2 Zeichen breit, der Rand zählt nicht
        static int MaxSegmente => (GameData.Hoehe - 2) * ((GameData.Weite - 2) / Spielfeld.ZellBreite);

        public Position Richtung { get; set; }
        public bool BewegtSich => Richtung != default;

        // Wird vom Input-Thread gelesen und vom Spiel-Thread gesetzt
        public volatile bool Aenderung;

        // Ein einzelnes Array für alle Segmentpositionen (Index 0 = Kopf)
        public Position[] Positionen { get; } = new Position[MaxSegmente];
        public Position Kopf => Positionen[0];

        // Feld, auf das der Kopf im nächsten Schritt wandert (horizontal eine ganze Zelle = 2 Zeichen)
        public Position NaechsteKopfPosition =>
            new(Kopf.X + Spielfeld.ZellBreite * Richtung.X, Kopf.Y + Richtung.Y);

        public bool IstKollidiert { get; set; }
        public int Punkte;
        public string? Name;

        public char HeadSkin;
        public char TailSkin;
        public ConsoleColor HeadFarbe;
        public ConsoleColor TailFarbe;

        public Position StartPosition { get; } = startPosition;

        public int TailLaenge { get; private set; }

        public void Neustart()
        {
            IstKollidiert = false;
            TailLaenge = tailStartLaenge;
            Punkte = 0;

            // Alle Segmente ungültig markieren, nur der Kopf steht auf der Startposition
            Array.Fill(Positionen, Position.Invalid);
            Positionen[0] = StartPosition;

            HeadSkin = TailSkin;
            Richtung = default;
            Aenderung = true;

            Spielfeld.Setze(StartPosition, HeadSkin);
        }

        // Bewegt den Spieler und liefert zurück, ob er tot ist bzw. die Maximalpunkte erreicht hat
        public (bool spielerTot, bool maxPunkte) Update(Position neuePosition, Player gegner)
        {
            if (!IstKollidiert || Spielvalues.Gamemode.IstBabymode())
            {
                TailShift();
                TailBewegung();
                Bewegung(neuePosition);

                foreach (var futter in Spielrunde.Essen)
                {
                    futter.EsseFutter(this);
                }
            }

            return PruefeSpielende(gegner);
        }

        (bool spielerTot, bool maxPunkte) PruefeSpielende(Player gegner)
        {
            var modus = Spielvalues.Gamemode;

            // Im Babymode kann man nicht sterben
            bool spielerTot = IstKollidiert && !modus.IstBabymode();
            bool maxPunkte = !spielerTot && (modus.IstUnendlich() ? IstSpielfeldVoll(gegner) : Punkte >= GameData.MaxPunkte);

            return (spielerTot, maxPunkte);
        }

        bool IstSpielfeldVoll(Player gegner)
        {
            return Spielvalues.Multiplayer
                ? TailLaenge + gegner.TailLaenge >= MaxSegmente - Spielvalues.Maxfutter - 2
                : TailLaenge >= MaxSegmente - Spielvalues.Maxfutter - 1;
        }

        void Bewegung(Position ziel)
        {
            int neuX = ziel.X;
            int neuY = ziel.Y;

            // Babymode: Beim Berühren des Rands auf der gegenüberliegenden Seite wieder erscheinen
            if (IstKollidiert && Spielvalues.Gamemode.IstBabymode())
            {
                if (Richtung.X == 1) neuX = 2;
                else if (Richtung.X == -1) neuX = GameData.Weite - 3;
                else if (Richtung.Y == -1) neuY = GameData.Hoehe - 2;
                else if (Richtung.Y == 1) neuY = 1;
            }

            Position neu = new(neuX, neuY);

            Spielfeld.Setze(neu, HeadSkin);
            Positionen[0] = neu;
        }

        // Alle Segmente um eins nach hinten schieben (Kopf-Platz wird frei)
        void TailShift()
        {
            TailLaenge = Punkte + tailStartLaenge;

            for (int i = TailLaenge + 1; i > 0; i--)
            {
                Positionen[i] = Positionen[i - 1];
            }
        }

        void TailBewegung()
        {
            Position altesEnde = Positionen[TailLaenge + 1];

            // Schwanz zeichnen
            for (int i = 0; i <= TailLaenge; i++)
            {
                if (Positionen[i].IstGueltig)
                {
                    Spielfeld.Setze(Positionen[i], TailSkin);
                }
            }

            // Altes Ende nur leeren, wenn dort kein Segment mehr liegt und es kein Rand ist
            bool liegtNochAufSpieler = Array.IndexOf(Positionen, altesEnde, 0, TailLaenge + 1) >= 0;

            if (altesEnde.IstGueltig
                && !liegtNochAufSpieler
                && Spielfeld.Lese(altesEnde) != Skinvalues.RandSkin)
            {
                Spielfeld.Setze(altesEnde, Spielfeld.Leer);
            }
        }
    }
}
