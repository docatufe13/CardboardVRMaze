using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class MiniMapNode : MonoBehaviour, IInteractable
    {
        public MazeSession session;
        public ComfortCanvas comfort;
        public Transform destinationFeet;
        public bool lobbyReturn;
        public bool Available => session.CanPlay &&
            (lobbyReturn || session.movement == MazeSession.Travel.Miniature);
        public void Interact()
        {
            if (Available) comfort.Teleport(destinationFeet);
        }
    }
}
