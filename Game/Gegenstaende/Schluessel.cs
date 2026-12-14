using Smake.Values;
using Smake.SFX;

namespace Smake.Game.Gegenstaende
{
    public class Schluessel() : Gegenstand(Skinvalues.SchluesselSkin)
    {
        public bool Collected { get; private set; }

        public void EsseSchluessel(Player p)
        {
            if (Collected)
                return;

            if (WirdBeruehrtVon(p))
            {
                Collected = true;
                Sounds.Playbeep();
            }

            Zeichne();
        }
    }
}
