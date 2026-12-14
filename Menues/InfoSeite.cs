using Smake.Enums;
using Smake.SFX;

namespace Smake.Menues
{
    // Einfache Seite ohne Auswahl
    public abstract class InfoSeite : IView
    {
        // Index der Hintergrundmusik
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
