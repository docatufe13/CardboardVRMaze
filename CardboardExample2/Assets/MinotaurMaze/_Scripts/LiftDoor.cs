using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class LiftDoor : MonoBehaviour, IInteractable
    {
        public MazeSession session;
        public Transform player;
        public Transform panel;
        public BoxCollider doorway;
        public bool startOpen, cageOnly;
        public float rise = 4f, speed = 5f;
        Vector3 shut;
        bool opening;

        public bool IsShut => !opening && panel.localPosition == shut;
        public bool Available => session.CanPlay && !cageOnly && !opening;
        public bool PlayerInOpening
        {
            get
            {
                Vector3 position = player.position + Vector3.up * 0.9f;
                Vector3 local = doorway.transform.InverseTransformPoint(position) - doorway.center;
                Vector3 half = doorway.size / 2f;
                Vector3 nearest = new Vector3(Mathf.Clamp(local.x, -half.x, half.x),
                    Mathf.Clamp(local.y, -half.y, half.y), Mathf.Clamp(local.z, -half.z, half.z));
                Vector3 closest = doorway.transform.TransformPoint(nearest + doorway.center);
                return Vector3.Distance(position, closest) < 0.55f;
            }
        }

        void Awake()
        {
            shut = panel.localPosition;
            opening = startOpen;
            doorway.enabled = !startOpen;
            if (startOpen) panel.localPosition = shut + Vector3.up * rise;
        }

        public void Interact()
        {
            if (Available) opening = true;
        }

        public void Close() => opening = false;

        void Update()
        {
            if (!opening && !doorway.enabled)
            {
                if (PlayerInOpening) return;
                doorway.enabled = true;
            }

            Vector3 goal = opening ? shut + Vector3.up * rise : shut;
            panel.localPosition = Vector3.MoveTowards(panel.localPosition, goal, speed * Time.deltaTime);
            if (opening && panel.localPosition == goal) doorway.enabled = false;
        }
    }
}
