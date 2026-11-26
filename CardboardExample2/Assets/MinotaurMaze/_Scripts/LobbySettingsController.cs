using TMPro;
using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class LobbySettingsController : MonoBehaviour
    {
        public MazeSession session;
        public TMP_Text mode, speed, dwell, pause;
        static readonly string[] speedNames = { "Spora", "Srednja", "Brza" };

        void Start() => Refresh();

        public void Apply(MenuActionButton.Action action)
        {
            switch (action)
            {
                case MenuActionButton.Action.Mode: session.ChangeMode(); break;
                case MenuActionButton.Action.Speed: session.ChangeSpeed(); break;
                case MenuActionButton.Action.Dwell: session.ChangeDwell(); break;
                case MenuActionButton.Action.Pause: session.TogglePause(); break;
                case MenuActionButton.Action.Quit: Application.Quit(); break;
            }
            Refresh();
        }

        void Refresh()
        {
            mode.text = session.movement == MazeSession.Travel.Walk ? "Kretanje · Look-to-Walk" : "Kretanje · 3D Minimapa";
            speed.text = $"Brzina · {speedNames[session.SpeedIndex]} ({session.Speed:0.0} m/s)";
            dwell.text = $"Zadržavanje · {session.Dwell:0.0} s";
            pause.text = session.Paused ? "Nastavi" : "Pauza";
        }
    }
}
