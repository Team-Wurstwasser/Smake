using Smake.Enums;

namespace Smake.Speicher.Config
{
    // Datenmodelle der JSON-Dateien aus Benoetigtedaten/Jsons.
    // Die Property-Namen müssen den JSON-Schlüsseln entsprechen (Groß-/Kleinschreibung egal).

    // Ein Wert je Schwierigkeitsgrad (Spielgeschwindigkeit in ms bzw. Musik-Index)
    public class WertProSchwierigkeit
    {
        public int Langsam { get; set; }
        public int Mittel { get; set; }
        public int Schnell { get; set; }

        public int Fuer(Difficultys schwierigkeit) => schwierigkeit switch
        {
            Difficultys.Slow => Langsam,
            Difficultys.Medium => Mittel,
            _ => Schnell
        };
    }

    // sounds.json
    public class SoundConfig
    {
        public string[] Filenames { get; set; } = [];
        public string BeepFile { get; set; } = "";
        public Musik Musik { get; set; } = new();
    }

    public class Musik
    {
        public GameMusik? Game { get; set; }
        public MenueMusik? Menue { get; set; }
    }

    // Musik je Spielmodus. Die Namen entsprechen den Werten von Gamemodes.
    public class GameMusik
    {
        public WertProSchwierigkeit? Normal { get; set; }
        public WertProSchwierigkeit? Unendlich { get; set; }
        public WertProSchwierigkeit? Babymode { get; set; }
        public WertProSchwierigkeit? BabymodeUnendlich { get; set; }
        public WertProSchwierigkeit? MauerModus { get; set; }
        public WertProSchwierigkeit? SchluesselModus { get; set; }
        public WertProSchwierigkeit? SprungfutterModus { get; set; }
        public WertProSchwierigkeit? BombenModus { get; set; }
        public WertProSchwierigkeit? ChaosSteuerung { get; set; }

        public WertProSchwierigkeit? Fuer(Gamemodes modus) => modus switch
        {
            Gamemodes.Normal => Normal,
            Gamemodes.Unendlich => Unendlich,
            Gamemodes.Babymode => Babymode,
            Gamemodes.BabymodeUnendlich => BabymodeUnendlich,
            Gamemodes.MauerModus => MauerModus,
            Gamemodes.SchluesselModus => SchluesselModus,
            Gamemodes.SprungfutterModus => SprungfutterModus,
            Gamemodes.BombenModus => BombenModus,
            Gamemodes.ChaosSteuerung => ChaosSteuerung,
            _ => null
        };
    }

    public class MenueMusik
    {
        public int Eingabe { get; set; }
        public int Main { get; set; }
        public int Einstellungen { get; set; }
        public int Shop { get; set; }
        public int SkinFarben { get; set; }
        public int Anleitung { get; set; }
        public int Statistiken { get; set; }
    }

    // preise.json
    public class PreisConfig
    {
        public int[] TailPreis { get; set; } = [];
        public int[] FoodPreis { get; set; } = [];
        public int[] RandPreis { get; set; } = [];
        public int[] FarbenPreis { get; set; } = [];
    }

    // level.json
    public class LevelConfig
    {
        public int[] TailLevel { get; set; } = [];
        public int[] FoodLevel { get; set; } = [];
        public int[] RandLevel { get; set; } = [];
        public int[] FarbenLevel { get; set; } = [];
    }

    // skins.json
    public class SkinConfig
    {
        public string[] Farben { get; set; } = [];
        public char[] TailSkins { get; set; } = [];
        public char[] FoodSkins { get; set; } = [];
        public char[] RandSkins { get; set; } = [];
    }

    // game_config.json
    public class SpielConfig
    {
        public int Weite { get; set; }
        public int Hoehe { get; set; }
        public int MaxPunkte { get; set; }
        public int MaxFutterconfig { get; set; }
        public int TeleportInterval { get; set; }
        public int TailStartLaenge { get; set; }
        public Positionen Startpositionen { get; set; } = new();
        public WertProSchwierigkeit Difficulty { get; set; } = new();
    }

    public class Positionen
    {
        public SpielerPosition Spieler1 { get; set; } = new();
        public SpielerPosition Spieler2 { get; set; } = new();
    }

    public class SpielerPosition
    {
        public int X { get; set; }
        public int Y { get; set; }
    }
}
