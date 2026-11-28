using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public sealed class ArenaPuzzle : MonoBehaviour
    {
        public enum Phase { Patrol, Charging, Inside, Closing, Trapped, ChestOpened }
        public Phase Current { get; private set; }
        public MazeSession session;
        public Transform minotaur, patrolA, patrolB, inside, lever;
        public GameObject banner,effect;
        public LiftDoor cageDoor;
        public ChestMotion chest;
        public Animator Animator, ChestAnim;
        public float patrolSpeed = 1f, chargeSpeed = 2f, modelYawOffset;
        public AudioClip VictorySong, CageDoor, FlagSound, ChestThump;
        public AudioManager audioManager;
        public TMP_Text text;
        

        bool towardB = true;
        Quaternion leverRest;

        void Start()
        {
            leverRest = lever.localRotation;
            foreach (Animator animator in minotaur.GetComponentsInChildren<Animator>())
                animator.applyRootMotion = false;
            foreach (Rigidbody body in minotaur.GetComponentsInChildren<Rigidbody>())
            {
                body.useGravity = false;
                body.isKinematic = true;
            }
        }

        void Update()
        {
            if (!session.CanPlay) return;
            if (Current == Phase.Closing)
            {
                if (cageDoor.IsShut) Current = Phase.Trapped;
                return;
            }
            if (Current != Phase.Patrol && Current != Phase.Charging) return;

            bool charging = Current == Phase.Charging;
            Vector3 destination = (charging ? inside : towardB ? patrolB : patrolA).position;
            Vector3 offset = destination - minotaur.position;
            if (Vector3.ProjectOnPlane(offset, Vector3.up).sqrMagnitude > 0.001f)
                minotaur.rotation = Quaternion.LookRotation(offset, Vector3.up)
                    * Quaternion.Euler(0f, modelYawOffset, 0f);

            minotaur.position = Vector3.MoveTowards(minotaur.position, destination,
                (charging ? chargeSpeed : patrolSpeed) * Time.deltaTime);
            if (minotaur.position != destination) return;

            if (charging) Current = Phase.Inside;
            else towardB = !towardB;
        }

        public bool CanUse(ArenaAction.Kind action)
        {
            if (!session.CanPlay) return false;
            switch (action)
            {
                case ArenaAction.Kind.Banner: return Current == Phase.Patrol;
                case ArenaAction.Kind.Lever:
                    return Current == Phase.Inside && !cageDoor.PlayerInOpening;
                case ArenaAction.Kind.Chest: return Current == Phase.Trapped;
                default: return false;
            }
        }


        public async Task Do(ArenaAction.Kind action)
        {
            if (!CanUse(action)) return;
            switch (action)
            {
                case ArenaAction.Kind.Banner:
                    Current = Phase.Charging;
                    Animator.SetTrigger("run");
                    banner.SetActive(false);
                    audioManager.PlaySound(FlagSound);
                    text.text = "Minotaur je u kavezu! Potraži nešto da ga zarobiš.";
                    break;
                case ArenaAction.Kind.Lever:
                    Current = Phase.Closing;
                    lever.localRotation = leverRest * Quaternion.Euler(-15f, 0f, 0f);
                    Animator.SetTrigger("cage");
                    cageDoor.Close();
                    audioManager.PlaySound(CageDoor);
                    chest.Unlock();
                    text.text = "Minotaur je zarobljen! Blago je tvoje!";
                    break;
                case ArenaAction.Kind.Chest:
                    Current = Phase.ChestOpened;
                    Animator.SetTrigger("win");
                    ChestAnim.SetTrigger("win");
                    effect.SetActive(true);
                    audioManager.PlaySound(ChestThump);
                    await Task.Delay(2000);
                    audioManager.PlayMusic(VictorySong, 100);
                    minotaur.rotation = Quaternion.Euler(0, 180, 0);
                    text.text = "Uživaj u pobedi!";
                    break;
            }
        }
    }
}
