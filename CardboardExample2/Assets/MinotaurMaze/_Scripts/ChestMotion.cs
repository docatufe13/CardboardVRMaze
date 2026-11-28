using UnityEngine;

namespace Ftn.MinotaurMaze
{
    public class ChestMotion : MonoBehaviour, IInteractable
    {

        public Transform model;
        public GameObject effect;
        public bool canOpen = false;



        public bool triggerOnHover = false;
        public bool oneShot = true;
        public bool disableOnLookAway = false;

        private bool _hasTriggered = false;

        public bool Available => throw new System.NotImplementedException();

        private void Awake()
        {

        }

        public bool CanInteract()
        {
            return canOpen;
        }

        public void Unlock()
        {
            canOpen = true;
        }

        public void SetCanOpen(bool value)
        {
            canOpen = value;
        }

        public void OnGazeEnter()
        {
            if (!canOpen)
            {
                return;
            }

            if (triggerOnHover && CanInteract())
            {
                ExecuteTrigger();
                effect.SetActive(true);
            }
        }

        public void OnGazeExit()
        {
            if (disableOnLookAway && !oneShot)
            {


            }
        }

        public void OnActivate()
        {
            if (!triggerOnHover && CanInteract())
            {
                ExecuteTrigger();
            }
        }

        private void ExecuteTrigger()
        {
            _hasTriggered = true;
            
        
        }

        private void PlayClip(AudioClip clip)
        {
        }

        public void Interact()
        {
            throw new System.NotImplementedException();
        }
    }
}