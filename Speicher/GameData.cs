using Smake.Helper;
using Smake.Speicher.Config;
using System.Text.Json;

namespace Smake.Speicher
{
    // Zentraler Zugriff auf die (verschlüsselten) JSON-Konfigurationen.
    // LoadAllConfigs() muss einmal beim Start aufgerufen werden, bevor andere Klassen die Werte lesen.
    public static class GameData
    {
        // Sounds
        public static string[] Filenames { get; private set; } = [];
        public static string BeepFile { get; private set; } = "";
        public static Musik MusikDaten { get; private set; } = new();

        // Preise
        public static int[] TailPreis { get; private set; } = [];
        public static int[] FoodPreis { get; private set; } = [];
        public static int[] RandPreis { get; private set; } = [];
        public static int[] FarbenPreis { get; private set; } = [];

        // Level
        public static int[] TailLevel { get; private set; } = [];
        public static int[] FoodLevel { get; private set; } = [];
        public static int[] RandLevel { get; private set; } = [];
        public static int[] FarbenLevel { get; private set; } = [];

        // Skins / Farben
        public static ConsoleColor[] Farben { get; private set; } = [];
        public static char[] TailSkins { get; private set; } = [];
        public static char[] FoodSkins { get; private set; } = [];
        public static char[] RandSkins { get; private set; } = [];

        // Spielkonfiguration
        public static int Weite { get; private set; }
        public static int Hoehe { get; private set; }
        public static int MaxPunkte { get; private set; }
        public static int MaxFutterconfig { get; private set; }
        public static int TeleportInterval { get; private set; }
        public static int TailStartLaenge { get; private set; }
        public static Positionen Startpositionen { get; private set; } = new();
        public static WertProSchwierigkeit SpielSchwierigkeit { get; private set; } = new();

        static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static void LoadAllConfigs()
        {
            var sounds = Lade<SoundConfig>("Jsons/sounds.json");
            Filenames = sounds.Filenames;
            BeepFile = sounds.BeepFile;
            MusikDaten = sounds.Musik;

            var preise = Lade<PreisConfig>("Jsons/preise.json");
            TailPreis = preise.TailPreis;
            FoodPreis = preise.FoodPreis;
            RandPreis = preise.RandPreis;
            FarbenPreis = preise.FarbenPreis;

            var level = Lade<LevelConfig>("Jsons/level.json");
            TailLevel = level.TailLevel;
            FoodLevel = level.FoodLevel;
            RandLevel = level.RandLevel;
            FarbenLevel = level.FarbenLevel;

            var skins = Lade<SkinConfig>("Jsons/skins.json");
            Farben = ParseFarben(skins.Farben);
            TailSkins = skins.TailSkins;
            FoodSkins = skins.FoodSkins;
            RandSkins = skins.RandSkins;

            var spiel = Lade<SpielConfig>("Jsons/game_config.json");
            Weite = spiel.Weite;
            Hoehe = spiel.Hoehe;
            MaxPunkte = spiel.MaxPunkte;
            MaxFutterconfig = spiel.MaxFutterconfig;
            TeleportInterval = spiel.TeleportInterval;
            TailStartLaenge = spiel.TailStartLaenge;
            Startpositionen = spiel.Startpositionen;
            SpielSchwierigkeit = spiel.Difficulty;
        }

        // Unbekannte Farbnamen werden übersprungen
        static ConsoleColor[] ParseFarben(string[] namen) =>
        [
            .. namen
                .Select(name => Enum.TryParse(name, true, out ConsoleColor farbe) ? (ConsoleColor?)farbe : null)
                .Where(farbe => farbe.HasValue)
                .Select(farbe => farbe!.Value)
        ];

        // Lädt und entschlüsselt eine JSON-Datei; bei einem Fehler wird eine Meldung angezeigt
        // und ein leeres Modell (Standardwerte) zurückgegeben
        static T Lade<T>(string pfad) where T : class, new()
        {
            try
            {
                if (!File.Exists(pfad))
                    throw new FileNotFoundException(LanguageSystem.Get("jsonload.fileNotFound", ("path", pfad)));

                string json = XorCryptoHelper.Decrypt(pfad);
                return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
            }
            catch (Exception ex)
            {
                Console.WriteLine(LanguageSystem.Get("jsonload.loadError", ("path", pfad), ("message", ex.Message)));
                Console.ReadKey(true);
                return new T();
            }
        }
    }
}
