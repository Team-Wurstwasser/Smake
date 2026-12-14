using SharpDX.XInput;
using Smake.Enums;
using Smake.Input;
using Smake.SFX;

namespace Smake.Menues
{
    // Gemeinsame Basis aller Menüs mit Auswahlliste.
    // Übernimmt Hauptschleife, Eingabe-Thread (Tastatur + Controller) und das Weiterschalten der Auswahl;
    // die konkreten Menüs liefern nur Anzahl der Einträge, Zeichnen und Reaktion auf die Auswahl.
    public abstract class MenuBase : IView
    {
        const int PollIntervalMs = 5;

        // Zuletzt gedrückte Taste (ConsoleKey), 0 = keine. Wird vom Eingabe-Thread geschrieben
        // und vom Menü-Thread atomar abgeholt.
        int eingabe;

        volatile bool laeuft = true;
        Thread? eingabeThread;

        readonly Controller controller = new(UserIndex.One);
        bool controllerGesperrt;

        // Aktuell gewählter Eintrag (1-basiert)
        protected int Selected { get; private set; }

        // Anzahl der wählbaren Einträge
        protected abstract int ItemCount { get; }

        // Index der Hintergrundmusik in GameData.Filenames
        protected abstract int MusikId { get; }

        // Soll Escape (bzw. B/Start/Back am Controller) das Menü verlassen?
        protected virtual bool EscapeSchliesst => true;

        // Ansicht, die nach dem Schließen folgt
        protected ViewType NaechsteAnsicht { get; set; } = ViewType.MainMenu;

        // Wird einmal vor dem ersten Zeichnen aufgerufen
        protected virtual void OnOpen() { }

        // Zeichnet das Menü; der Cursor steht dabei bereits oben links
        protected abstract void Draw();

        // Enter/Leertaste/A auf dem Eintrag Nr. auswahl (1-basiert)
        protected abstract void OnSelect(int auswahl);

        // Alle weiteren Tasten (z. B. Pfeil links/rechts)
        protected virtual void OnKey(ConsoleKey key) { }

        public ViewType Run()
        {
            Sounds.Melodie(MusikId);

            OnOpen();
            Selected = 1;

            Console.Clear();
            Zeichne();

            StartEingabe();

            while (laeuft)
            {
                VerarbeiteEingabe();
                Thread.Sleep(PollIntervalMs); // kleine Pause, CPU schonen
            }

            return NaechsteAnsicht;
        }

        // Beendet die Eingabeschleife und damit das Menü
        protected void Beenden()
        {
            laeuft = false;
            eingabeThread?.Join();
        }

        // Pfeil vor dem gewählten Eintrag (position ist 1-basiert)
        protected string Zeiger(int position) => position == Selected ? ">>" : "  ";

        protected void WaehleErstenEintrag() => Selected = 1;

        // Auswahl verschieben; am Ende der Liste geht es von vorne los
        void BewegeAuswahl(int schritt)
        {
            int neu = Selected + schritt;

            Selected = neu > ItemCount ? 1
                : neu < 1 ? ItemCount
                : neu;
        }

        void VerarbeiteEingabe()
        {
            var taste = (ConsoleKey)Interlocked.Exchange(ref eingabe, 0);

            switch (taste)
            {
                case ConsoleKey.UpArrow:
                    BewegeAuswahl(-1);
                    break;
                case ConsoleKey.DownArrow:
                    BewegeAuswahl(1);
                    break;
                case ConsoleKey.Enter:
                case ConsoleKey.Spacebar:
                    OnSelect(Selected);
                    break;
                case ConsoleKey.Escape when EscapeSchliesst:
                    Beenden();
                    break;
                default:
                    OnKey(taste);
                    break;
            }

            Zeichne();
        }

        void Zeichne()
        {
            Console.SetCursorPosition(0, 0);
            Draw();
        }

        // ----- Eingabe-Thread -----

        void StartEingabe()
        {
            eingabeThread = new Thread(LeseEingaben);
            eingabeThread.Start();
        }

        // Läuft in einem eigenen Thread: liest Tastatur und übersetzt Controller-Eingaben in Tasten
        void LeseEingaben()
        {
            while (laeuft)
            {
                if (Console.KeyAvailable)
                {
                    Interlocked.Exchange(ref eingabe, (int)Console.ReadKey(true).Key);
                }
                else
                {
                    LeseController();
                    Thread.Sleep(PollIntervalMs); // CPU schonen
                }
            }
        }

        void LeseController()
        {
            if (!GamepadHelper.TryRead(controller, out var gamepad))
                return;

            bool hoch = gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadUp) || gamepad.LeftThumbY > GamepadHelper.MenuDeadzone;
            bool runter = gamepad.Buttons.HasFlag(GamepadButtonFlags.DPadDown) || gamepad.LeftThumbY < -GamepadHelper.MenuDeadzone;
            bool bestaetigen = gamepad.IstBestaetigen();
            bool abbrechen = gamepad.IstAbbrechen();

            if (!(hoch || runter || bestaetigen || abbrechen))
            {
                // Wieder freischalten
                controllerGesperrt = false;
                return;
            }

            // Nur reagieren, wenn die Taste nach dem letzten Druck losgelassen wurde
            if (controllerGesperrt)
                return;

            ConsoleKey taste = hoch ? ConsoleKey.UpArrow
                : runter ? ConsoleKey.DownArrow
                : bestaetigen ? ConsoleKey.Enter
                : ConsoleKey.Escape;

            Interlocked.Exchange(ref eingabe, (int)taste);
            controllerGesperrt = true;
        }
    }
}
