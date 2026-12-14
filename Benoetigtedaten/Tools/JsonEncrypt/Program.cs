using Smake.Helper;

// Aufruf: JsonEncrypt <Quellordner> <Zielordner>
// Verschlüsselt alle *.json aus dem Quellordner (inkl. Unterordner) in den Zielordner.
if (args.Length != 2)
{
    Console.Error.WriteLine("Aufruf: JsonEncrypt <Quellordner> <Zielordner>");
    return 1;
}

string quelle = Path.GetFullPath(args[0]);
string ziel = Path.GetFullPath(args[1]);

if (!Directory.Exists(quelle))
{
    Console.Error.WriteLine($"Quellordner nicht gefunden: {quelle}");
    return 1;
}

int anzahl = 0;
foreach (var datei in Directory.GetFiles(quelle, "*.json", SearchOption.AllDirectories))
{
    string zieldatei = Path.Combine(ziel, Path.GetRelativePath(quelle, datei));
    XorCryptoHelper.EncryptFile(datei, zieldatei);
    anzahl++;
}

Console.WriteLine($"JsonEncrypt: {anzahl} Datei(en) verschlüsselt -> {ziel}");
return 0;
