using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class ArenaAction : MonoBehaviour, IInteractable
    {
        public enum Kind { Banner, Lever, Chest }
        public Kind action;
        public ArenaPuzzle puzzle;
        public bool Available => puzzle.CanUse(action);
        public void Interact() => puzzle.Do(action);
    }
}
