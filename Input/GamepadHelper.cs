using SharpDX.XInput;

namespace Smake.Input
{
    // Gemeinsame Controller-Abfragen für Menüs, Spiel und Game-Over-Bildschirm
    public static class GamepadHelper
    {
        // Ab dieser Stick-Auslenkung gilt eine Richtung als gedrückt
        public const int MenuDeadzone = 18000;
        public const int GameDeadzone = 15000;

        // Liest den Zustand eines Controllers; false, wenn keiner verbunden ist
        // oder er genau in diesem Moment getrennt wurde
        public static bool TryRead(Controller controller, out Gamepad gamepad)
        {
            gamepad = default;

            try
            {
                if (!controller.IsConnected)
                    return false;

                gamepad = controller.GetState().Gamepad;
                return true;
            }
            catch
            {
                return false;
            }
        }

        // A entspricht Enter
        public static bool IstBestaetigen(this Gamepad pad) =>
            pad.Buttons.HasFlag(GamepadButtonFlags.A);

        // Start/Back/B entsprechen Escape
        public static bool IstAbbrechen(this Gamepad pad) =>
            pad.Buttons.HasFlag(GamepadButtonFlags.Start)
            || pad.Buttons.HasFlag(GamepadButtonFlags.Back)
            || pad.Buttons.HasFlag(GamepadButtonFlags.B);
    }
}
