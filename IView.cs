using Smake.Enums;

namespace Smake
{
    // Ein Bildschirm der Anwendung (Menü, Spiel, Statistik, ...).
    // Run() blockiert, bis der Bildschirm verlassen wird, und liefert die Ansicht, die danach folgt.
    public interface IView
    {
        ViewType Run();
    }
}
