using Smake.Enums;
using Smake.SFX;

namespace Smake.Menues
{
    // Einfache Seite ohne Auswahl: wird angezeigt, bis eine Taste gedrückt wird, dann zurück ins Hauptmenü
    public abstract class InfoSeite : IView
    {
        // Index der Hintergrundmusik in GameData.Filenames
        protected abstract int MusikId { get; }

        protected abstract void Draw();

        public ViewType Run()
        {
            Sounds.Melodie(MusikId);

            Draw();
            Console.ReadKey(true);

            return ViewType.MainMenu;
        }
    }
}
