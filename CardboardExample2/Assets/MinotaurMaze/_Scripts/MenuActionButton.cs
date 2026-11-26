using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class MenuActionButton : MonoBehaviour, IInteractable
    {
        public enum Action { Mode, Speed, Dwell, Pause, Quit }
        public LobbySettingsController settings;
        public Action action;
        public bool Available => true;
        public void Interact() => settings.Apply(action);
    }
}
