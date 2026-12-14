namespace Smake.Game.Struct
{
    public readonly record struct Position(int X, int Y)
    {
        public static Position Invalid => new(-1, -1);

        public bool IstGueltig => X >= 0 && Y >= 0;
    }
}
