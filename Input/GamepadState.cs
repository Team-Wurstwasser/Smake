namespace Smake.Input
{
    // Plattformunabhängige Tasten eines Controllers
    [Flags]
    public enum GamepadButtons
    {
        None = 0,
        DPadUp = 1 << 0,
        DPadDown = 1 << 1,
        DPadLeft = 1 << 2,
        DPadRight = 1 << 3,
        A = 1 << 4,
        B = 1 << 5,
        Start = 1 << 6,
        Back = 1 << 7
    }

    // Momentaufnahme eines Controllers
    public readonly record struct GamepadState(GamepadButtons Buttons, short LeftThumbX, short LeftThumbY);
}
