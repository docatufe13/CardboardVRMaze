using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Ftn.MinotaurMaze
{
    public sealed class ComfortCanvas : MonoBehaviour
    {
        public MazeSession session;
        public Image vignette;
        public Image blackout;
        public Rigidbody playerBody;
        public AudioClip teleportSound;
        Vector3 previousPosition;
        bool movedAtLastStep;
        [Min(0.04f)] public float fadeSeconds = 0.16f;

        void Awake()
        {
            previousPosition = playerBody.position;
            SetAlpha(vignette, 0f);
            SetAlpha(blackout, 0f);
        }

        void FixedUpdate()
        {
            Vector3 position = playerBody.position;
            Vector3 delta = Vector3.ProjectOnPlane(position - previousPosition, Vector3.up);
            movedAtLastStep = delta.sqrMagnitude > 0.000001f;
            previousPosition = position;
        }

        void LateUpdate()
        {
            float goal = movedAtLastStep && session.CanPlay && session.movement == MazeSession.Travel.Walk ? 0.72f : 0f;
            SetAlpha(vignette, Mathf.MoveTowards(vignette.color.a, goal, 3f * Time.unscaledDeltaTime));
        }

        static void SetAlpha(Image image, float alpha)
        {
            Color c = image.color;
            c.a = alpha;
            image.color = c;
        }

        public void Teleport(Transform feet)
        {
            if (session.CanPlay) StartCoroutine(Travel(feet.position));
        }

        IEnumerator Travel(Vector3 landing)
        {
            session.Teleporting = true;
            yield return Fade(1f);
            // Display one fully black frame before moving the rig.
            yield return null;
            playerBody.linearVelocity = Vector3.zero;
            playerBody.angularVelocity = Vector3.zero;
            playerBody.position = landing;
            if (teleportSound && global::AudioManager.Instance)
                global::AudioManager.Instance.PlaySound(teleportSound);
            previousPosition = landing;
            movedAtLastStep = false;
            yield return Fade(0f);
            session.Teleporting = false;
        }

        IEnumerator Fade(float goal)
        {
            while (blackout.color.a != goal)
            {
                SetAlpha(blackout, Mathf.MoveTowards(blackout.color.a, goal,
                    Time.unscaledDeltaTime / Mathf.Max(0.04f, fadeSeconds)));
                yield return null;
            }
        }
    }
}
