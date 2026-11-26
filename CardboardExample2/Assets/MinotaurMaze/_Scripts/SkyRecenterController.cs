using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class SkyRecenterController : MonoBehaviour, IInteractable
    {
        public Transform head, rig;
        public GameObject skyPanel;
        bool armed;
        float referenceYaw;

        void Awake() => referenceYaw = rig.eulerAngles.y;

        void Update()
        {
            transform.position = new Vector3(head.position.x, 8f, head.position.z);
            bool lookingUp = head.forward.y > Mathf.Sin(70f * Mathf.Deg2Rad);
            skyPanel.SetActive(lookingUp && !armed);
            // Capture the requested forward direction once the head is near level.
            if (!armed || Mathf.Abs(head.forward.y) > 0.34f) return;
            armed = false;
    #if UNITY_ANDROID && !UNITY_EDITOR
            Google.XR.Cardboard.Api.Recenter();
    #else
            float delta = Mathf.DeltaAngle(head.eulerAngles.y, referenceYaw);
            rig.Rotate(Vector3.up, delta, Space.World);
    #endif
        }
        public bool Available => !armed;
        public void Interact() => armed = true;
    }
}
