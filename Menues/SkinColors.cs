using Smake.Game;
using Smake.Helper;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Menues
{
    public class SkinColors : MenuBase
    {
        // Ein Menüeintrag: aktueller Wert, ob er als Farbe dargestellt wird, und was bei Enter passiert.
        // Die Reihenfolge entspricht "skins.items" in den Sprachdateien.
        sealed record Eintrag(bool IstFarbe, Func<object?> Wert, Action Aktion);

        readonly Eintrag[] eintraege;
        string[] beschriftungen = [];

        public SkinColors()
        {
            var spieler1 = Spielrunde.Player;
            var spieler2 = Spielrunde.Player2;

            eintraege =
            [
                // Skins
                new(false, () => spieler1.TailSkin, () => spieler1.TailSkin = WechselSkin(spieler1.TailSkin, GameData.TailSkins, Freischaltungen.Tail, spieler2.TailSkin)),
                new(false, () => spieler2.TailSkin, () => spieler2.TailSkin = WechselSkin(spieler2.TailSkin, GameData.TailSkins, Freischaltungen.Tail, spieler1.TailSkin)),
                new(false, () => Skinvalues.FoodSkin, () => Skinvalues.FoodSkin = WechselSkin(Skinvalues.FoodSkin, GameData.FoodSkins, Freischaltungen.Food)),
                new(false, () => Skinvalues.RandSkin, () => Skinvalues.RandSkin = WechselSkin(Skinvalues.RandSkin, GameData.RandSkins, Freischaltungen.Rand)),

                // Farben
                new(true, () => spieler1.HeadFarbe, () => spieler1.HeadFarbe = WechselFarbe(spieler1.HeadFarbe)),
                new(true, () => spieler2.HeadFarbe, () => spieler2.HeadFarbe = WechselFarbe(spieler2.HeadFarbe)),
                new(true, () => spieler1.TailFarbe, () => spieler1.TailFarbe = WechselFarbe(spieler1.TailFarbe)),
                new(true, () => spieler2.TailFarbe, () => spieler2.TailFarbe = WechselFarbe(spieler2.TailFarbe)),
                new(true, () => Skinvalues.FoodfarbeRandom ? "Random" : (object)Skinvalues.FoodFarbe, () => Skinvalues.FoodFarbe = WechselFarbe(Skinvalues.FoodFarbe, istFutter: true)),
                new(true, () => Skinvalues.RandFarbe, () => Skinvalues.RandFarbe = WechselFarbe(Skinvalues.RandFarbe)),

                // Zurück
                new(false, () => null, Beenden)
            ];
        }

        protected override int ItemCount => eintraege.Length;

        protected override int MusikId => GameData.MusikDaten.Menue?.SkinFarben ?? 0;

        protected override void OnOpen()
        {
            beschriftungen = LanguageSystem.GetArray("skins.items");
        }

        protected override void OnSelect(int auswahl) => eintraege[auswahl - 1].Aktion();

        protected override void Draw()
        {
            Console.WriteLine(LanguageSystem.Get("skins.title"));
            Console.WriteLine(ConsoleUi.Linie);

            for (int i = 0; i < eintraege.Length; i++)
            {
                Console.Write($"{Zeiger(i + 1)} ");

                // Die Beschriftung enthält den Platzhalter {item} für den aktuellen Wert
                string[] teile = beschriftungen[i].Split(["{item}"], StringSplitOptions.None);
                Console.Write(teile[0]);

                ZeichneWert(eintraege[i]);

                if (teile.Length > 1)
                    Console.Write(teile[1].PadRight(15));

                Console.WriteLine();
            }

            Console.WriteLine(ConsoleUi.Linie);
        }

        static void ZeichneWert(Eintrag eintrag)
        {
            object? wert = eintrag.Wert();

            if (!eintrag.IstFarbe)
            {
                Console.Write(wert?.ToString() ?? "");
                return;
            }

            // Im Performance-Modus gibt es keine Farben
            if (Spielvalues.Performancemode)
            {
                Console.Write(LanguageSystem.Get("skins.performancemode"));
            }
            else if (wert is ConsoleColor farbe)
            {
                Console.ForegroundColor = farbe;
                Console.Write(farbe);
                Console.ResetColor();
            }
            else
            {
                Console.Write(wert?.ToString() ?? "");
            }
        }

        // Nächster freigeschalteter Skin; verbotenerSkin ist der Skin des anderen Spielers
        static char WechselSkin(char aktuellerSkin, char[] skins, bool[] freigeschaltet, char? verbotenerSkin = null)
        {
            if (skins.Length == 0)
                return aktuellerSkin;

            int index = Array.IndexOf(skins, aktuellerSkin);

            do
            {
                index = (index + 1) % skins.Length;
            } while (!freigeschaltet[index] || (verbotenerSkin.HasValue && skins[index] == verbotenerSkin.Value));

            return skins[index];
        }

        // Nächste freigeschaltete Farbe. Beim Futter folgt nach der letzten Farbe "Random" (zufällige Farben).
        static ConsoleColor WechselFarbe(ConsoleColor aktuelleFarbe, bool istFutter = false)
        {
            if (GameData.Farben.Length == 0)
                return aktuelleFarbe;

            if (istFutter && Skinvalues.FoodfarbeRandom)
            {
                Skinvalues.FoodfarbeRandom = false;
                return GameData.Farben[0];
            }

            int index = Array.IndexOf(GameData.Farben, aktuelleFarbe);
            int letzteFreigeschaltete = Array.FindLastIndex(Freischaltungen.Farben, freigeschaltet => freigeschaltet);

            if (istFutter && index == letzteFreigeschaltete)
            {
                Skinvalues.FoodfarbeRandom = true;
                return aktuelleFarbe;
            }

            do
            {
                index = (index + 1) % GameData.Farben.Length;
            } while (!Freischaltungen.Farben[index]);

            return GameData.Farben[index];
        }
    }
}
