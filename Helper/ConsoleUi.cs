namespace Smake.Helper
{
    // Wiederkehrende Konsolenausgaben: Rahmenlinien und farbige Meldungen
    public static class ConsoleUi
    {
        // Einfache Trennlinie, z. B. unter Menütiteln
        public static readonly string Linie = new('═', 30);

        // Rahmen der Auswahldialoge (Sprache, Spielmodus, Futteranzahl)
        const int DialogBreite = 44;
        public const int DialogZeilenBreite = DialogBreite - 1;
        public static readonly string DialogOben = "╔" + new string('═', DialogBreite) + "╗";
        public static readonly string DialogTrenner = "╠" + new string('═', DialogBreite) + "╣";
        public static readonly string DialogUnten = "╚" + new string('═', DialogBreite) + "╝";

        public static void WriteLine(string text, ConsoleColor farbe)
        {
            Console.ForegroundColor = farbe;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}
