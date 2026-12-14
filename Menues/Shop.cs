using Smake.Speicher;
using Smake.Values;

namespace Smake.Menues
{
    public class Shop : MenuBase
    {
        readonly ShopAbschnitt[] skinAbschnitte;
        readonly ShopAbschnitt farbAbschnitt;

        // Zwei Seiten: Skins und Farben (mit Pfeil links/rechts wechseln). Gestartet wird auf der Farben-Seite.
        bool zeigeSkins;

        public Shop()
        {
            // Tail-Skin 0 und 1 sind die Startskins der beiden Spieler und deshalb nicht im Shop
            skinAbschnitte =
            [
                new("tailSkins", 2, GameData.TailSkins, GameData.TailPreis, GameData.TailLevel, Freischaltungen.Tail),
                new("foodSkins", 1, GameData.FoodSkins, GameData.FoodPreis, GameData.FoodLevel, Freischaltungen.Food),
                new("randSkins", 1, GameData.RandSkins, GameData.RandPreis, GameData.RandLevel, Freischaltungen.Rand)
            ];

            farbAbschnitt = new("colors", 1, [], GameData.FarbenPreis, GameData.FarbenLevel, Freischaltungen.Farben);
        }

        ShopAbschnitt[] Abschnitte => zeigeSkins ? skinAbschnitte : [farbAbschnitt];

        // Alle kaufbaren Einträge der aktuellen Seite plus "Zurück"
        protected override int ItemCount => Abschnitte.Sum(a => a.Anzahl) + 1;

        protected override int MusikId => GameData.MusikDaten.Menue?.Shop ?? 0;

        protected override void OnKey(ConsoleKey key)
        {
            if (key is ConsoleKey.LeftArrow or ConsoleKey.RightArrow)
            {
                Console.Clear();
                zeigeSkins = !zeigeSkins;
                WaehleErstenEintrag();
            }
        }

        protected override void OnSelect(int auswahl)
        {
            if (auswahl == ItemCount)
            {
                Beenden();
                return;
            }

            // Auswahl dem passenden Abschnitt und der Position darin zuordnen
            int position = auswahl - 1;

            foreach (var abschnitt in Abschnitte)
            {
                if (position < abschnitt.Anzahl)
                {
                    abschnitt.Kaufen(position);
                    return;
                }

                position -= abschnitt.Anzahl;
            }
        }

        protected override void Draw()
        {
            ZeichneKopf();

            int option = 0;
            foreach (var abschnitt in Abschnitte)
            {
                option = ZeichneAbschnitt(abschnitt, option);
            }

            ZeichneFuss(option);
        }

        static void ZeichneKopf()
        {
            Console.WriteLine(LanguageSystem.Get("shop.title").PadLeft(14));
            Console.WriteLine(LanguageSystem.Get("shop.coins", ("coins", Spielstatus.Coins)).PadRight(50));
            Console.WriteLine(LanguageSystem.Get("shop.level", ("level", Spielstatus.Level)).PadRight(50));
            Console.WriteLine(new string('═', 27));
            Console.WriteLine(LanguageSystem.Get("shop.switchPage"));
        }

        // Zeichnet einen Abschnitt und liefert die Nummer der letzten Option (für die Fortsetzung im nächsten Abschnitt)
        int ZeichneAbschnitt(ShopAbschnitt abschnitt, int option)
        {
            Console.WriteLine($"\n{LanguageSystem.Get("shop." + abschnitt.TitelKey)}:");

            for (int position = 0; position < abschnitt.Anzahl; position++, option++)
            {
                string zeiger = Zeiger(option + 1);
                string status = abschnitt.StatusText(position);
                int index = abschnitt.ArrayIndex(position);

                if (zeigeSkins)
                {
                    Console.WriteLine($"{zeiger} {abschnitt.Zeichen[index]} {status}".PadRight(50));
                }
                else
                {
                    Console.ForegroundColor = GameData.Farben[index];
                    Console.WriteLine($"{zeiger} {GameData.Farben[index],-12} {status}".PadRight(50));
                    Console.ResetColor();
                }
            }

            return option;
        }

        void ZeichneFuss(int option)
        {
            Console.WriteLine($"\n{Zeiger(option + 1)} {LanguageSystem.Get("shop.back")}");
            Console.WriteLine(new string('═', 26));
        }
    }
}
