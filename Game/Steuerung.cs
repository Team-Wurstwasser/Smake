using SharpDX.XInput;
using Smake.Enums;
using Smake.Game.Struct;
using Smake.Input;
using Smake.Values;

namespace Smake.Game
{
    public class Steuerung
    {
        static readonly Position Hoch = new(0, -1);
        static readonly Position Runter = new(0, 1);
        static readonly Position Links = new(-1, 0);
        static readonly Position Rechts = new(1, 0);

        volatile bool doReadInput = true;
        Thread? inputThread;

        readonly Controller controller1 = new(UserIndex.One);
        readonly Controller controller2 = new(UserIndex.Two);

        public Steuerung()
        {
            StartInputStream();
        }

        // Spieler, der mit WASD bzw. mit Controller 2 gesteuert wird
        // (im Einzelspieler steuern alle Eingaben Spieler 1)
        static Player ZweiterEingabeSpieler => Spielvalues.Multiplayer ? Spielrunde.Player2 : Spielrunde.Player;

        void StartInputStream()
        {
            inputThread = new(ReadInput);
            inputThread.Start();
        }

        public void StopInputStream()
        {
            doReadInput = false;
            inputThread?.Join();
        }

        // Läuft in einem eigenen Thread: verarbeitet Tastatur- und Controller-Eingaben
        void ReadInput()
        {
            while (doReadInput)
            {
                bool tasteGelesen = false;

                if (Console.KeyAvailable)
                {
                    tasteGelesen = true;
                    ProcessKey(Console.ReadKey(true).Key);
                }

                if (GamepadHelper.TryRead(controller1, out var pad1))
                {
                    ProcessControllerInput(pad1, Spielrunde.Player);
                }

                if (GamepadHelper.TryRead(controller2, out var pad2))
                {
                    ProcessControllerInput(pad2, ZweiterEingabeSpieler);
                }

                if (!tasteGelesen)
                {
                    Thread.Sleep(5); // CPU schonen (auch bei angeschlossenem Controller)
                }
            }
        }

        static void ProcessKey(ConsoleKey key)
        {
            switch (key)
            {
                // Spieler 1 (Pfeiltasten)
                case ConsoleKey.UpArrow: UpdatePlayerDirection(Spielrunde.Player, Hoch); break;
                case ConsoleKey.DownArrow: UpdatePlayerDirection(Spielrunde.Player, Runter); break;
                case ConsoleKey.LeftArrow: UpdatePlayerDirection(Spielrunde.Player, Links); break;
                case ConsoleKey.RightArrow: UpdatePlayerDirection(Spielrunde.Player, Rechts); break;

                // Spieler 2 (WASD)
                case ConsoleKey.W: UpdatePlayerDirection(ZweiterEingabeSpieler, Hoch); break;
                case ConsoleKey.S: UpdatePlayerDirection(ZweiterEingabeSpieler, Runter); break;
                case ConsoleKey.A: UpdatePlayerDirection(ZweiterEingabeSpieler, Links); break;
                case ConsoleKey.D: UpdatePlayerDirection(ZweiterEingabeSpieler, Rechts); break;

                // Spiel beenden
                case ConsoleKey.Escape:
                    Spielrunde.Gameovertype = GameOverType.Exit;
                    break;
            }
        }

        // Verarbeitet D-Pad, linken Stick und die Beenden-Tasten eines Controllers
        static void ProcessControllerInput(Gamepad gamepad, Player player)
        {
            GamepadButtonFlags buttons = gamepad.Buttons;

            if (buttons.HasFlag(GamepadButtonFlags.DPadUp)) UpdatePlayerDirection(player, Hoch);
            else if (buttons.HasFlag(GamepadButtonFlags.DPadDown)) UpdatePlayerDirection(player, Runter);
            else if (buttons.HasFlag(GamepadButtonFlags.DPadLeft)) UpdatePlayerDirection(player, Links);
            else if (buttons.HasFlag(GamepadButtonFlags.DPadRight)) UpdatePlayerDirection(player, Rechts);

            short stickX = gamepad.LeftThumbX;
            short stickY = gamepad.LeftThumbY;

            if (Math.Abs(stickX) > GamepadHelper.GameDeadzone)
            {
                UpdatePlayerDirection(player, stickX > 0 ? Rechts : Links);
            }
            else if (Math.Abs(stickY) > GamepadHelper.GameDeadzone)
            {
                // XInput: Y ist nach oben positiv, im Konsolen-Raster nach unten
                UpdatePlayerDirection(player, stickY > 0 ? Hoch : Runter);
            }

            if (gamepad.IstAbbrechen())
            {
                Spielrunde.Gameovertype = GameOverType.Exit;
            }
        }

        static char KopfSkin(Position richtung) => richtung switch
        {
            { X: 1 } => '>',
            { X: -1 } => '<',
            { Y: 1 } => 'v',
            _ => '^'
        };

        // Setzt die neue Richtung (inkl. Kopfzeichen) eines Spielers
        static void UpdatePlayerDirection(Player p, Position neueRichtung)
        {
            // Gespiegelte Steuerung bei Chaos-Steuerung
            if (Spielvalues.Gamemode == Gamemodes.ChaosSteuerung)
            {
                neueRichtung = new Position(-neueRichtung.X, -neueRichtung.Y);
            }

            // Pro Tick nur eine Änderung, und keine Umkehr um 180°
            bool istUmkehr = p.Richtung == new Position(-neueRichtung.X, -neueRichtung.Y);

            if (p.Aenderung && !istUmkehr)
            {
                p.Richtung = neueRichtung;
                p.HeadSkin = KopfSkin(neueRichtung);
                p.Aenderung = false;
            }
        }
    }
}
