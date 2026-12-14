using Smake.Enums;
using Smake.SFX;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Game.Gegenstaende
{
    public class Futter(char food, ConsoleColor foodfarbe) : Gegenstand(food)
    {
        public ConsoleColor FoodFarbe { get; } = foodfarbe;

        Schluessel? schluessel;
        Bombe? bombe;

        // Für Sprungfutter-Modus
        int teleportCounter;
        readonly int teleportInterval = GameData.TeleportInterval;

        protected override void Setze()
        {
            base.Setze();

            // Eigene Zelle reservieren, damit Schlüssel/Bombe nicht auf dem Futter landen
            Spielfeld.Setze(Pos, Skin);

            switch (Spielvalues.Gamemode)
            {
                case Gamemodes.SchluesselModus:
                    schluessel = new();
                    break;
                case Gamemodes.SprungfutterModus:
                    teleportCounter = 0;
                    break;
                case Gamemodes.BombenModus:
                    bombe = new();
                    break;
            }
        }

        protected override void Zeichne()
        {
            if (Spielvalues.Gamemode == Gamemodes.SchluesselModus)
            {
                // Solange der Schlüssel fehlt, ist das Futter als Mauer "verschlossen"
                if (schluessel != null)
                {
                    Spielfeld.Setze(Pos, schluessel.Collected ? Skin : Skinvalues.MauerSkin);
                }
                return;
            }

            Spielfeld.Setze(Pos, Skin);
        }

        public void EsseFutter(Player p)
        {
            if (Spielvalues.Gamemode == Gamemodes.SchluesselModus && schluessel is { Collected: false } key)
            {
                key.EsseSchluessel(p);
            }
            else if (WirdBeruehrtVon(p))
            {
                WurdeGegessen(p);
            }

            Tick();
            Zeichne();
        }

        void WurdeGegessen(Player p)
        {
            p.Punkte++;
            Sounds.Playbeep();

            switch (Spielvalues.Gamemode)
            {
                case Gamemodes.MauerModus:
                    Spielrunde.Mauer.Add(new Gegenstand(Skinvalues.MauerSkin));
                    break;
                case Gamemodes.BombenModus:
                    bombe?.Loesche();
                    break;
            }

            Setze();
        }

        void Tick()
        {
            if (Spielvalues.Gamemode != Gamemodes.SprungfutterModus)
                return;

            teleportCounter++;
            if (teleportCounter >= teleportInterval)
            {
                // Alte Position löschen, dann neu setzen
                Spielfeld.Setze(Pos, Spielfeld.Leer);
                Setze();
            }
        }
    }
}
