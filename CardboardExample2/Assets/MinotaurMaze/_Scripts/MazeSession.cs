using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class MazeSession : MonoBehaviour
    {
        public enum Travel { Walk, Miniature }
        public Travel movement;
        [SerializeField, Range(0, 2)] int speedIndex = 1;
        [SerializeField, Range(0, 2)] int dwellIndex = 1;
        readonly float[] speeds = { 1.3f, 1.8f, 3f };
        readonly float[] durations = { 1f, 1.5f, 2f };
        public int SpeedIndex => speedIndex;
        public float Speed => speeds[speedIndex];
        public float Dwell => durations[dwellIndex];
        public bool Paused { get; private set; }
        public bool Teleporting { get; set; }
        public bool CanPlay => !Paused && !Teleporting;

        public void ChangeMode() => movement = movement == Travel.Walk ? Travel.Miniature : Travel.Walk;
        public void ChangeSpeed() => speedIndex = (speedIndex + 1) % speeds.Length;
        public void ChangeDwell() => dwellIndex = (dwellIndex + 1) % durations.Length;

        public void TogglePause()
        {
            Paused = !Paused;
            Time.timeScale = Paused ? 0f : 1f;
        }

        void OnDisable()
        {
            Paused = false;
            Time.timeScale = 1f;
        }
    }
}
