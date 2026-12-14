using System.Text.Json;

namespace Smake.Speicher
{
    public static class LanguageSystem
    {
        const string ConfigDatei = "language.config";
        const string SprachOrdner = "Languages";
        const string DefaultLanguage = "de";

        // Wurzelobjekt der geladenen Sprachdatei
        static JsonElement texte;

        public static string? Language { get; private set; }

        // Lädt die konfigurierte Sprache; fällt bei einem Fehler auf die Standard-Sprache zurück.
        // Die Meldungen sind bewusst fest verdrahtet, weil noch keine Sprachdatei geladen ist.
        public static void Laden()
        {
            if (!File.Exists(ConfigDatei))
                File.WriteAllText(ConfigDatei, DefaultLanguage);

            if (LadeSprache(File.ReadAllText(ConfigDatei).Trim()))
                return;

            Console.WriteLine($"Fehler beim Laden der konfigurierten Sprache. Versuche Standard-Sprache: {DefaultLanguage.ToUpper()}");
            Console.ReadKey(true);

            // Auch in die Konfiguration schreiben, damit der nächste Start nicht erneut fehlschlägt
            File.WriteAllText(ConfigDatei, DefaultLanguage);

            if (!LadeSprache(DefaultLanguage))
            {
                Console.Error.WriteLine($"Fehler: Das Laden der Standard-Sprache '{DefaultLanguage.ToUpper()}' ist fehlgeschlagen. Das Programm wird beendet.");
                Console.ReadKey(true);
                Environment.Exit(1);
            }

            Console.WriteLine($"Standard-Sprache '{DefaultLanguage.ToUpper()}' erfolgreich geladen.");
            Console.ReadKey(true);
        }

        public static void Wechseln(string sprachcode)
        {
            File.WriteAllText(ConfigDatei, sprachcode);
            LadeSprache(sprachcode);
        }

        static bool LadeSprache(string sprachcode)
        {
            string pfad = $"{SprachOrdner}/{sprachcode}.json";

            if (string.IsNullOrEmpty(sprachcode) || !File.Exists(pfad))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(pfad));

                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    return false;

                texte = doc.RootElement.Clone();
                Language = sprachcode;
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        // Alle Sprachdateien mit Code und Anzeigename (Schlüssel "languageName")
        public static List<(string Code, string Name)> GetAvailableLanguages()
        {
            List<(string Code, string Name)> ergebnis = [];

            if (!Directory.Exists(SprachOrdner))
                return ergebnis;

            foreach (var datei in Directory.GetFiles(SprachOrdner, "*.json"))
            {
                string code = Path.GetFileNameWithoutExtension(datei);

                try
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(datei));

                    string name = doc.RootElement.TryGetProperty("languageName", out var prop)
                        ? prop.GetString() ?? code.ToUpper()
                        : code.ToUpper();

                    ergebnis.Add((code, name));
                }
                catch
                {
                    ergebnis.Add((code, code.ToUpper()));
                }
            }

            return ergebnis;
        }

        // Ersetzt {name}-Platzhalter in einem Text
        public static string Fuelle(string vorlage, params (string Name, object? Wert)[] platzhalter)
        {
            foreach (var (name, wert) in platzhalter)
            {
                vorlage = vorlage.Replace("{" + name + "}", wert?.ToString() ?? "");
            }

            return vorlage;
        }

        // Text zu einem Schlüssel wie "settings.title"; Platzhalter werden direkt eingesetzt,
        // z. B. Get("gameover.points", ("points", 5))
        public static string Get(string key, params (string Name, object? Wert)[] platzhalter)
        {
            if (ResolveKey(key) is { ValueKind: JsonValueKind.String } element)
            {
                return Fuelle(element.GetString() ?? $"[{key}]", platzhalter);
            }

            return $"[{key}]";
        }

        public static string[] GetArray(string key)
        {
            if (ResolveKey(key) is { ValueKind: JsonValueKind.Array } element)
            {
                return [.. element.EnumerateArray().Select(e => e.GetString() ?? "")];
            }

            return [];
        }

        static JsonElement? ResolveKey(string key)
        {
            JsonElement aktuell = texte;

            foreach (var teil in key.Split('.'))
            {
                if (aktuell.ValueKind != JsonValueKind.Object || !aktuell.TryGetProperty(teil, out var kind))
                    return null;

                aktuell = kind;
            }

            return aktuell;
        }
    }
}
