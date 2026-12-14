using Smake.Enums;

namespace Smake
{
    // Run() blockiert, bis der Bildschirm verlassen wird, und liefert die Ansicht, die danach folgt.
    public interface IView
    {
        ViewType Run();
    }
}
