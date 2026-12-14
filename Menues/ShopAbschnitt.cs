using Smake.Speicher;
using Smake.Values;

namespace Smake.Menues
{
    // Ein Block im Shop (z. B. alle Tail-Skins): bündelt Preise, Level-Anforderungen und Freischaltungen.
    // position zählt nur die kaufbaren Einträge (0-basiert), arrayIndex die Stelle in den Skin-/Farb-Arrays.
    sealed class ShopAbschnitt(string titelKey, int ersterIndex, char[] zeichen, int[] preise, int[] level, bool[] freigeschaltet)
    {
        public string TitelKey { get; } = titelKey;

        // Anzeige-Zeichen der Skins (bei Farben ungenutzt)
        public char[] Zeichen { get; } = zeichen;

        // Anzahl der kaufbaren Einträge (die ersten Einträge sind von Anfang an freigeschaltet)
        public int Anzahl => freigeschaltet.Length - ersterIndex;

        public int ArrayIndex(int position) => ersterIndex + position;

        public string StatusText(int position)
        {
            if (Spielstatus.Level < level[position])
                return LanguageSystem.Get("shop.requiredLevel", ("level", level[position]));

            if (freigeschaltet[ArrayIndex(position)])
                return LanguageSystem.Get("shop.unlocked");

            return LanguageSystem.Get("shop.price", ("price", preise[position]));
        }

        // Kauft den Eintrag, wenn er noch gesperrt ist und Coins sowie Level reichen
        public void Kaufen(int position)
        {
            if (freigeschaltet[ArrayIndex(position)]
                || Spielstatus.Coins < preise[position]
                || Spielstatus.Level < level[position])
                return;

            freigeschaltet[ArrayIndex(position)] = true;
            Spielstatus.Coins -= preise[position];
        }
    }
}
