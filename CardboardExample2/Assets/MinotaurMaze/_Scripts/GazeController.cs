using UnityEngine;
using UnityEngine.UI;

namespace Ftn.MinotaurMaze
{
    public sealed class GazeController : MonoBehaviour
    {
        public MazeSession session;
        public Image progress;
        public bool allowCardboardTrigger;
        GazeTarget focus;
        float elapsed;
        bool used;
        bool leaveMapNode;

        public bool Aiming => focus != null && focus.isActiveAndEnabled && !session.Teleporting;

        public void BeginFocus(GazeTarget target)
        {
            if (focus == target) return;
            focus = target;
            ResetDwell();
        }

        public void EndFocus(GazeTarget target)
        {
            if (focus != target) return;
            focus = null;
            ResetDwell();
        }

        void ResetDwell()
        {
            elapsed = 0f;
            used = false;
            if (progress != null) progress.fillAmount = 0f;
        }

        void Update()
        {
            if (session.Teleporting)
            {
                leaveMapNode = true;
                progress.fillAmount = 0f;
                return;
            }

            if (leaveMapNode)
            {
               // if (focus != null && focus.TryGetComponent(out MiniMapNode _)) return;
                leaveMapNode = false;
            }

            if (!Aiming || used || !focus.Available)
            {
                elapsed = 0f;
                progress.fillAmount = 0f;
                return;
            }

            elapsed += Time.unscaledDeltaTime;
            progress.fillAmount = Mathf.Clamp01(elapsed / session.Dwell);
            bool activate = elapsed >= session.Dwell;
#if UNITY_ANDROID && !UNITY_EDITOR
            activate |= allowCardboardTrigger && Google.XR.Cardboard.Api.IsTriggerPressed;
#endif
            if (!activate) return;

            used = true;
            progress.fillAmount = 0f;
            focus.Activate();
        }
    }
}
