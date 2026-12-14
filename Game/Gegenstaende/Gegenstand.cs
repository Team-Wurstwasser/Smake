using Smake.Game.Struct;
using Smake.Helper;
using Smake.Speicher;

namespace Smake.Game.Gegenstaende
{
    public class Gegenstand
    {
        public Position Pos { get; private set; }

        public char Skin { get; }

        public Gegenstand(char skin)
        {
            Skin = skin;
            Setze();
            Zeichne();
        }

        // Sucht eine zufällige freie Position
        protected virtual void Setze()
        {
            int x, y;

            do
            {
                x = RandomHelper.Next(1, GameData.Weite - 2);
                if (x % Spielfeld.ZellBreite != 0)
                    x++;

                y = RandomHelper.Next(1, GameData.Hoehe - 2);
            } while (Spielfeld.Grid[y, x] != Spielfeld.Leer);

            Pos = new Position(x, y);
        }

        protected virtual void Zeichne()
        {
            Spielfeld.Setze(Pos, Skin);
        }

        public bool WirdBeruehrtVon(Player spieler)
        {
            for (int i = 0; i < spieler.TailLaenge; i++)
            {
                if (spieler.Positionen[i] == Pos)
                    return true;
            }
            return false;
        }
    }
}
