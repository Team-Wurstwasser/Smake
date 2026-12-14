using Smake.Speicher;
using Smake.Values;

namespace Smake.Helper
{
    public static class MusikSelector
    {
        const int DefaultMusik = 1;

        // Musik-Index für den aktuellen Spielmodus und die aktuelle Schwierigkeit
        public static int Selector()
        {
            var tracks = GameData.MusikDaten.Game?.Fuer(Spielvalues.Gamemode);

            return tracks?.Fuer(Spielvalues.Difficulty) ?? DefaultMusik;
        }
    }
}
