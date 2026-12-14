#if XINPUT
using SharpDX.XInput;
#endif

namespace Smake.Input
{
    // XInput existiert nur unter Windows: Der Linux-Build wird ohne das Symbol XINPUT
    // und ohne SharpDX gebaut und liefert immer "kein Controller verbunden".
    public sealed class GamepadController
    {
#if XINPUT
        readonly Controller? controller;
#endif

        public GamepadController(int index)
        {
#if XINPUT
            if (OperatingSystem.IsWindows())
                controller = new Controller((UserIndex)index);
#endif
        }

        // Liest den Zustand; false, wenn keiner verbunden ist oder er genau in diesem Moment getrennt wurde
        public bool TryRead(out GamepadState state)
        {
            state = default;

#if XINPUT
            if (controller == null)
                return false;

            try
            {
                if (!controller.IsConnected)
                    return false;

                Gamepad pad = controller.GetState().Gamepad;
                state = new GamepadState(Konvertiere(pad.Buttons), pad.LeftThumbX, pad.LeftThumbY);
                return true;
            }
            catch
            {
                return false;
            }
#else
            return false;
#endif
        }

#if XINPUT
        static GamepadButtons Konvertiere(GamepadButtonFlags flags)
        {
            GamepadButtons buttons = GamepadButtons.None;

            if (flags.HasFlag(GamepadButtonFlags.DPadUp)) buttons |= GamepadButtons.DPadUp;
            if (flags.HasFlag(GamepadButtonFlags.DPadDown)) buttons |= GamepadButtons.DPadDown;
            if (flags.HasFlag(GamepadButtonFlags.DPadLeft)) buttons |= GamepadButtons.DPadLeft;
            if (flags.HasFlag(GamepadButtonFlags.DPadRight)) buttons |= GamepadButtons.DPadRight;
            if (flags.HasFlag(GamepadButtonFlags.A)) buttons |= GamepadButtons.A;
            if (flags.HasFlag(GamepadButtonFlags.B)) buttons |= GamepadButtons.B;
            if (flags.HasFlag(GamepadButtonFlags.Start)) buttons |= GamepadButtons.Start;
            if (flags.HasFlag(GamepadButtonFlags.Back)) buttons |= GamepadButtons.Back;

            return buttons;
        }
#endif
    }
}
