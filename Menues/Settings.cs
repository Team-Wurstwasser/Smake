using Smake.Enums;
using Smake.Helper;
using Smake.SFX;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Menues
{
    public class Settings : MenuBase
    {
        // Ein Menüeintrag: angezeigter Text und die Aktion bei Enter
        sealed record Eintrag(string Text, Action Aktion);

        protected override int ItemCount => BaueEintraege().Count;

        protected override int MusikId => GameData.MusikDaten.Menue?.Einstellungen ?? 0;

        protected override void OnSelect(int auswahl) => BaueEintraege()[auswahl - 1].Aktion();

        protected override void Draw()
        {
            var eintraege = BaueEintraege();

            Console.WriteLine(LanguageSystem.Get("settings.title"));
            Console.WriteLine(ConsoleUi.Linie);

            for (int i = 0; i < eintraege.Count; i++)
            {
                Console.WriteLine($"{Zeiger(i + 1)} {eintraege[i].Text,-70}");
            }

            Console.WriteLine(ConsoleUi.Linie);
        }

        // Baut die Einträge passend zum aktuellen Zustand (Texte ändern sich mit den Einstellungen).
        // Musik/Sound erscheinen nur, wenn Audio verfügbar ist.
        List<Eintrag> BaueEintraege()
        {
            var texte = LanguageSystem.GetArray("settings.items");
            var spielmodi = LanguageSystem.GetArray("settings.gamemodes");
            var schwierigkeiten = LanguageSystem.GetArray("settings.difficultys");

            List<Eintrag> eintraege =
            [
                new(LanguageSystem.Fuelle(texte[0], ("difficulty", schwierigkeiten[(int)Spielvalues.Difficulty])), AendereSchwierigkeit),
                new(LanguageSystem.Fuelle(texte[1], ("multiplayer", AnAus(Spielvalues.Multiplayer))), () => Spielvalues.Multiplayer = !Spielvalues.Multiplayer),
                new(LanguageSystem.Fuelle(texte[2], ("gamemode", spielmodi[(int)Spielvalues.Gamemode])), AendereSpielmodus),
                new(LanguageSystem.Fuelle(texte[3], ("maxfutter", Spielvalues.Maxfutter)), AendereMaxFutter),
                new(LanguageSystem.Fuelle(texte[4], ("performance", AnAus(Spielvalues.Performancemode))), () => Spielvalues.Performancemode = !Spielvalues.Performancemode)
            ];

            if (Sounds.AudioAvailable)
            {
                eintraege.Add(new(LanguageSystem.Fuelle(texte[5], ("music", AnAus(Sounds.Musikplay))), () =>
                {
                    Sounds.Musikplay = !Sounds.Musikplay;
                    SpieleMenuemusik();
                }));

                eintraege.Add(new(LanguageSystem.Fuelle(texte[6], ("sounds", AnAus(Sounds.Soundplay))), () =>
                {
                    Sounds.Soundplay = !Sounds.Soundplay;
                    SpieleMenuemusik();
                }));
            }

            eintraege.Add(new(LanguageSystem.Fuelle(texte[7], ("language", LanguageSystem.Language?.ToUpper())), AendereSprache));
            eintraege.Add(new(texte[8], ResetSpielstand));
            eintraege.Add(new(texte[9], Beenden));

            return eintraege;
        }

        static string AnAus(bool an) => LanguageSystem.Get(an ? "settings.on" : "settings.off");

        static void SpieleMenuemusik() => Sounds.Melodie(GameData.MusikDaten.Menue?.Einstellungen ?? 0);

        // ----- Einfache Umschalter -----

        static void AendereSchwierigkeit()
        {
            Spielvalues.Difficulty = Spielvalues.Difficulty switch
            {
                Difficultys.Slow => Difficultys.Medium,
                Difficultys.Medium => Difficultys.Fast,
                Difficultys.Fast => Difficultys.Slow,
                _ => Difficultys.Medium
            };
        }

        // ----- Dialoge mit Texteingabe -----

        static void AendereSprache()
        {
            var sprachen = LanguageSystem.GetAvailableLanguages();

            FrageBisGueltig(() =>
            {
                ZeichneDialogKopf("settings.languageMenuTitle");

                for (int i = 0; i < sprachen.Count; i++)
                {
                    var (code, name) = sprachen[i];
                    string text = $"[{i + 1}] {name,-10} ({code})";
                    bool aktuell = LanguageSystem.Language == code;

                    ZeichneDialogZeile(aktuell ? $"{text} ← {LanguageSystem.Get("settings.current")}" : text, aktuell);
                }

                Console.WriteLine(ConsoleUi.DialogUnten);
                Console.Write(LanguageSystem.Get("settings.languageMenuPrompt"));

                // Eingabe ist entweder die Nummer oder der Sprachcode
                string eingabe = Console.ReadLine()!.Trim().ToLower();
                string? neueSprache = int.TryParse(eingabe, out int nummer) && nummer >= 1 && nummer <= sprachen.Count
                    ? sprachen[nummer - 1].Code
                    : sprachen.FirstOrDefault(s => string.Equals(s.Code, eingabe, StringComparison.OrdinalIgnoreCase)).Code;

                if (neueSprache == null)
                    return UngueltigeAuswahl();

                LanguageSystem.Wechseln(neueSprache);
                ConsoleUi.WriteLine($"\n✔ {LanguageSystem.Get("settings.languageChanged", ("lang", neueSprache.ToUpper()))}", ConsoleColor.Green);
                return true;
            });
        }

        static void AendereSpielmodus()
        {
            var spielmodi = LanguageSystem.GetArray("settings.gamemodes");

            FrageBisGueltig(() =>
            {
                ZeichneDialogKopf("settings.gamemodeHeaderTitle");

                for (int i = 0; i < spielmodi.Length; i++)
                {
                    string text = $"[{i + 1}] {spielmodi[i],-25}";
                    bool aktuell = (int)Spielvalues.Gamemode == i;

                    ZeichneDialogZeile(aktuell ? $"{text} ← {LanguageSystem.Get("settings.current")}" : $"[{i + 1}] {spielmodi[i]}", aktuell);
                }

                Console.WriteLine(ConsoleUi.DialogUnten);
                Console.Write(LanguageSystem.Get("settings.gamemodePrompt"));

                if (!int.TryParse(Console.ReadLine(), out int nummer) || nummer < 1 || nummer > spielmodi.Length)
                    return UngueltigeAuswahl();

                Spielvalues.Gamemode = (Gamemodes)(nummer - 1);
                ConsoleUi.WriteLine($"\n✔ {LanguageSystem.Get("settings.gamemodeChanged")} {Spielvalues.Gamemode}", ConsoleColor.Green);
                return true;
            });
        }

        static void AendereMaxFutter()
        {
            FrageBisGueltig(() =>
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.WriteLine(ConsoleUi.DialogOben);
                Console.WriteLine(LanguageSystem.Get("settings.maxFoodHeaderTitle"));
                Console.WriteLine(ConsoleUi.DialogTrenner);
                Console.WriteLine(LanguageSystem.Get("settings.maxFoodLimit", ("limit", GameData.MaxFutterconfig.ToString().PadRight(17))));
                Console.WriteLine(ConsoleUi.DialogUnten);
                Console.Write(LanguageSystem.Get("settings.maxFoodPrompt"));

                if (!int.TryParse(Console.ReadLine(), out int wert) || wert <= 0)
                {
                    ConsoleUi.WriteLine("\n" + LanguageSystem.Get("settings.invalidInput"), ConsoleColor.Red);
                    return false;
                }

                if (wert > GameData.MaxFutterconfig)
                {
                    ConsoleUi.WriteLine("\n" + LanguageSystem.Get("settings.maxFoodTooHigh", ("limit", GameData.MaxFutterconfig)), ConsoleColor.Yellow);
                    return false;
                }

                Spielvalues.Maxfutter = wert;
                ConsoleUi.WriteLine("\n" + LanguageSystem.Get("settings.maxFoodChanged", ("value", wert)), ConsoleColor.Green);
                return true;
            });
        }

        // Spielstand nach dreifacher Bestätigung zurücksetzen
        static void ResetSpielstand()
        {
            Console.Clear();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine(LanguageSystem.Get("settings.resetPrompt", ("count", i)));
                string? eingabe = Console.ReadLine()?.Trim().ToLower();
                Console.Clear();

                if (eingabe != LanguageSystem.Get("settings.resetConfirm"))
                {
                    Console.WriteLine(LanguageSystem.Get("settings.resetCancelled"));
                    Console.ReadKey(true);
                    Console.Clear();
                    return;
                }
            }

            SpeicherSystem.Zuruecksetzen();
            Console.WriteLine(LanguageSystem.Get("settings.resetDone"));
            Console.WriteLine(LanguageSystem.Get("settings.pressAnyKey"));
            Console.ReadKey(true);
            Console.Clear();
        }

        // ----- Hilfsmethoden für die Dialoge -----

        // Zeigt den Dialog so lange erneut, bis zeigeDialog true (= gültige Eingabe) liefert.
        // Der Dialog gibt seine Erfolgs-/Fehlermeldung selbst aus.
        static void FrageBisGueltig(Func<bool> zeigeDialog)
        {
            while (!zeigeDialog())
            {
                WarteAufTaste();
            }

            WarteAufTaste();
            Console.Clear();
        }

        static void WarteAufTaste()
        {
            Console.WriteLine("\n" + LanguageSystem.Get("settings.pressAnyKey"));
            Console.ReadKey(true);
        }

        static bool UngueltigeAuswahl()
        {
            ConsoleUi.WriteLine("\n" + LanguageSystem.Get("settings.invalidSelection"), ConsoleColor.Red);
            return false;
        }

        static void ZeichneDialogKopf(string titelKey)
        {
            Console.Clear();
            Console.WriteLine(ConsoleUi.DialogOben);
            Console.WriteLine(LanguageSystem.Get(titelKey));
            Console.WriteLine(ConsoleUi.DialogTrenner);
        }

        // Eine Zeile der Auswahlliste; die aktuell gewählte Option wird grün hervorgehoben
        static void ZeichneDialogZeile(string text, bool hervorheben)
        {
            Console.Write("║ ");

            if (hervorheben)
                Console.ForegroundColor = ConsoleColor.Green;

            Console.Write(text.PadRight(ConsoleUi.DialogZeilenBreite));
            Console.ResetColor();

            Console.WriteLine("║");
        }
    }
}
