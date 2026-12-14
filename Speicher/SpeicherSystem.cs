using Smake.Enums;
using Smake.Game;
using Smake.Helper;
using Smake.SFX;
using Smake.Values;

namespace Smake.Speicher
{
    // Speichert und lädt den Spielstand (verschlüsselt, mit Backup).
    public static class SpeicherSystem
    {
        const string SpeicherDatei = "spielstand.bin";
        const string BackupDatei = "spielstand.bak";

        // Ein gespeicherter Wert: Schlüssel plus Lese-/Schreibzugriff als Text.
        // Speichern und Laden nutzen dieselbe Tabelle, ein neuer Wert muss also nur einmal ergänzt werden.
        sealed record Eintrag(string Schluessel, Func<string> Lesen, Action<string> Schreiben);

        // Erst beim ersten Zugriff gebaut, weil die Größe der Freischalt-Arrays aus den JSON-Dateien stammt
        static Eintrag[]? tabelle;
        static Eintrag[] Tabelle => tabelle ??= [.. BaueTabelle()];

        // ----- Öffentliche Aktionen -----

        // Lädt den Spielstand; fehlt die Hauptdatei oder ist sie beschädigt, wird das Backup verwendet
        public static void Laden()
        {
            if (!File.Exists(SpeicherDatei) && !File.Exists(BackupDatei))
            {
                Zuruecksetzen();
            }
            else if (!File.Exists(SpeicherDatei))
            {
                Melde("saveLoad.mainMissing");
                LadeAusBackup("saveLoad.backupCorrupt");
                return;
            }

            if (LeseDatei(SpeicherDatei))
            {
                File.Copy(SpeicherDatei, BackupDatei, true);
            }
            else
            {
                Melde("saveLoad.loadError");
                LadeAusBackup("saveLoad.backupAlsoCorrupt");
            }
        }

        public static void Speichern()
        {
            string klartext = string.Join(Environment.NewLine, Tabelle.Select(e => $"{e.Schluessel}={e.Lesen()}"));

            File.WriteAllBytes(SpeicherDatei, CryptoHelper.Encrypt(klartext));
        }

        // Setzt alles auf die Startwerte zurück und speichert
        public static void Zuruecksetzen()
        {
            SetzeStandardwerte();
            Speichern();
        }

        // ----- Intern -----

        static void LadeAusBackup(string fehlerKey)
        {
            if (LeseDatei(BackupDatei))
            {
                File.Copy(BackupDatei, SpeicherDatei, true);
            }
            else
            {
                Melde(fehlerKey);
                Zuruecksetzen();
            }
        }

        static void Melde(string key)
        {
            Console.WriteLine(LanguageSystem.Get(key));
            Console.ReadKey(true);
        }

        // Liest eine Spielstand-Datei in die Spielwerte; false bei fehlender/beschädigter Datei
        static bool LeseDatei(string datei)
        {
            if (!File.Exists(datei))
                return false;

            string klartext;

            try
            {
                klartext = CryptoHelper.Decrypt(File.ReadAllBytes(datei));
            }
            catch
            {
                return false;
            }

            var nachSchluessel = Tabelle.ToDictionary(e => e.Schluessel);

            foreach (var zeile in klartext.Split(Environment.NewLine))
            {
                var teile = zeile.Split('=', 2);

                if (teile.Length != 2 || !nachSchluessel.TryGetValue(teile[0], out var eintrag))
                    continue;

                try
                {
                    eintrag.Schreiben(teile[1]);
                }
                catch
                {
                    return false;
                }
            }

            return true;
        }

        static void SetzeStandardwerte()
        {
            Sounds.Musikplay = true;
            Sounds.Soundplay = true;

            // Erst alles sperren, dann die Grundausstattung freischalten
            Array.Clear(Freischaltungen.Tail);
            Array.Clear(Freischaltungen.Food);
            Array.Clear(Freischaltungen.Rand);
            Array.Clear(Freischaltungen.Farben);

            Freischaltungen.Tail[0] = true;
            Freischaltungen.Tail[1] = true;
            Freischaltungen.Food[0] = true;
            Freischaltungen.Rand[0] = true;
            Freischaltungen.Farben[0] = true;

            Spielvalues.Performancemode = false;
            Spielvalues.Maxfutter = 1;
            Spielvalues.Difficulty = Difficultys.Medium;
            Spielvalues.Gamemode = Gamemodes.Normal;
            Spielvalues.Multiplayer = false;

            Spielstatus.Coins = 0;
            Spielstatus.Xp = 0;
            Spielstatus.Gesamtcoins = 0;
            Spielstatus.Highscore = 0;
            Spielstatus.SpieleGesamt = 0;

            Skinvalues.RandSkin = GameData.RandSkins[0];
            Skinvalues.FoodSkin = GameData.FoodSkins[0];
            Spielrunde.Player.TailSkin = GameData.TailSkins[0];
            Spielrunde.Player2.TailSkin = GameData.TailSkins[1];

            SkinManager.SetzeFarbenZurueck();
        }

        // ----- Tabelle aller gespeicherten Werte -----

        static IEnumerable<Eintrag> BaueTabelle()
        {
            var spieler1 = Spielrunde.Player;
            var spieler2 = Spielrunde.Player2;

            yield return Wahrheitswert("Performancemode", () => Spielvalues.Performancemode, v => Spielvalues.Performancemode = v);

            yield return Zahl("Coins", () => Spielstatus.Coins, v => Spielstatus.Coins = v);
            yield return Zahl("Xp", () => Spielstatus.Xp, v => Spielstatus.Xp = v);
            yield return Zahl("Gesamtcoins", () => Spielstatus.Gesamtcoins, v => Spielstatus.Gesamtcoins = v);
            yield return Zahl("Highscore", () => Spielstatus.Highscore, v => Spielstatus.Highscore = v);
            yield return Zahl("SpieleGesamt", () => Spielstatus.SpieleGesamt, v => Spielstatus.SpieleGesamt = v);
            yield return Zahl("Maxfutter", () => Spielvalues.Maxfutter, v => Spielvalues.Maxfutter = v);

            yield return Aufzaehlung("Difficulty", () => Spielvalues.Difficulty, v => Spielvalues.Difficulty = v);
            yield return Wahrheitswert("Multiplayer", () => Spielvalues.Multiplayer, v => Spielvalues.Multiplayer = v);
            yield return Aufzaehlung("Gamemode", () => Spielvalues.Gamemode, v => Spielvalues.Gamemode = v);

            yield return Zeichen("RandSkin", () => Skinvalues.RandSkin, v => Skinvalues.RandSkin = v);
            yield return Zeichen("FoodSkin", () => Skinvalues.FoodSkin, v => Skinvalues.FoodSkin = v);
            yield return Zeichen("Player1.TailSkin", () => spieler1.TailSkin, v => spieler1.TailSkin = v);
            yield return Zeichen("Player2.TailSkin", () => spieler2.TailSkin, v => spieler2.TailSkin = v);

            yield return Aufzaehlung("RandFarbe", () => Skinvalues.RandFarbe, v => Skinvalues.RandFarbe = v);
            yield return Aufzaehlung("FoodFarbe", () => Skinvalues.FoodFarbe, v => Skinvalues.FoodFarbe = v);
            yield return Wahrheitswert("FoodfarbeRandom", () => Skinvalues.FoodfarbeRandom, v => Skinvalues.FoodfarbeRandom = v);
            yield return Aufzaehlung("Player1.TailFarbe", () => spieler1.TailFarbe, v => spieler1.TailFarbe = v);
            yield return Aufzaehlung("Player2.TailFarbe", () => spieler2.TailFarbe, v => spieler2.TailFarbe = v);
            yield return Aufzaehlung("Player1.HeadFarbe", () => spieler1.HeadFarbe, v => spieler1.HeadFarbe = v);
            yield return Aufzaehlung("Player2.HeadFarbe", () => spieler2.HeadFarbe, v => spieler2.HeadFarbe = v);

            yield return Wahrheitswert("Musikplay", () => Sounds.Musikplay, v => Sounds.Musikplay = v);
            yield return Wahrheitswert("Soundplay", () => Sounds.Soundplay, v => Sounds.Soundplay = v);

            foreach (var e in FreischaltEintraege("FreigeschaltetTail", Freischaltungen.Tail)) yield return e;
            foreach (var e in FreischaltEintraege("FreigeschaltetFood", Freischaltungen.Food)) yield return e;
            foreach (var e in FreischaltEintraege("FreigeschaltetRand", Freischaltungen.Rand)) yield return e;
            foreach (var e in FreischaltEintraege("FreigeschaltetFarben", Freischaltungen.Farben)) yield return e;
        }

        // Ein Eintrag pro Freischaltung: z. B. FreigeschaltetTail0, FreigeschaltetTail1, ...
        static IEnumerable<Eintrag> FreischaltEintraege(string praefix, bool[] freigeschaltet)
        {
            for (int i = 0; i < freigeschaltet.Length; i++)
            {
                int index = i;
                yield return Wahrheitswert($"{praefix}{index}", () => freigeschaltet[index], v => freigeschaltet[index] = v);
            }
        }

        static Eintrag Zahl(string schluessel, Func<int> lesen, Action<int> schreiben) =>
            new(schluessel, () => lesen().ToString(), text => schreiben(int.Parse(text)));

        static Eintrag Wahrheitswert(string schluessel, Func<bool> lesen, Action<bool> schreiben) =>
            new(schluessel, () => lesen().ToString(), text => schreiben(bool.Parse(text)));

        static Eintrag Zeichen(string schluessel, Func<char> lesen, Action<char> schreiben) =>
            new(schluessel, () => lesen().ToString(), text => schreiben(text[0]));

        static Eintrag Aufzaehlung<T>(string schluessel, Func<T> lesen, Action<T> schreiben) where T : struct, Enum =>
            new(schluessel, () => lesen().ToString(), text => schreiben(Enum.Parse<T>(text)));
    }
}
