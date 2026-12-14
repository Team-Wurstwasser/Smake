using Smake.Enums;
using Smake.Speicher;
using Smake.Values;

namespace Smake.Game
{
    // Schreibt nach einer Runde Coins, XP und Statistik gut
    public static class Belohnung
    {
        public static void Vergeben()
        {
            if (Spielvalues.Gamemode.IstBabymode())
            {
                int bonus = GameData.MaxPunkte / 2;
                Spielstatus.Gesamtcoins += bonus;
                Spielstatus.Coins += bonus;
                return;
            }

            // Spieler 2 zählt nur im Multiplayer (sonst stünden dort Punkte der letzten Runde)
            int punkteSpieler1 = Spielrunde.Player.Punkte;
            int punkteSpieler2 = Spielvalues.Multiplayer ? Spielrunde.Player2.Punkte : 0;

            Spielstatus.Highscore = Math.Max(Spielstatus.Highscore, Math.Max(punkteSpieler1, punkteSpieler2));
            Spielstatus.SpieleGesamt++;

            int gewinn = Faktor(Spielvalues.Difficulty) * (punkteSpieler1 + punkteSpieler2);

            Spielstatus.Gesamtcoins += gewinn;
            Spielstatus.Coins += gewinn;
            Spielstatus.Xp += gewinn;
        }

        // Je schneller das Spiel, desto mehr Coins/XP pro Punkt
        static int Faktor(Difficultys schwierigkeit) => schwierigkeit switch
        {
            Difficultys.Slow => 1,
            Difficultys.Medium => 2,
            Difficultys.Fast => 3,
            _ => 0
        };
    }
}
