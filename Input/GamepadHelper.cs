namespace Smake.Input
{
    // Gemeinsame Controller-Abfragen für Menüs, Spiel und Game-Over-Bildschirm
    public static class GamepadHelper
    {
        // Ab dieser Stick-Auslenkung gilt eine Richtung als gedrückt
        public const int MenuDeadzone = 18000;
        public const int GameDeadzone = 15000;

        // A entspricht Enter
        public static bool IstBestaetigen(this GamepadState pad) =>
            pad.Buttons.HasFlag(GamepadButtons.A);

        // Start/Back/B entsprechen Escape
        public static bool IstAbbrechen(this GamepadState pad) =>
            pad.Buttons.HasFlag(GamepadButtons.Start)
            || pad.Buttons.HasFlag(GamepadButtons.Back)
            || pad.Buttons.HasFlag(GamepadButtons.B);
    }
}
