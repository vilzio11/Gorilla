using UnityEngine;
using UnityEngine.Events;

namespace GorillaKit
{
    public class Trigger : MonoBehaviour
    {
        public LayerMask layerMask;
        public UnityEvent<Collider> onEnter;
        public UnityEvent<Collider> onExit;
        public bool toggle;
        public bool isActive;

        private void OnTriggerEnter(Collider other)
        {
            if (ValidateCollision(other))
            {
                Enter(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (ValidateCollision(other))
            {
                Exit(other);
            }
        }

        public void Enter(Collider other)
        {
            if (toggle)
            {
                isActive = !isActive;
                if (isActive)
                {
                    onEnter?.Invoke(other);
                    Debug.Log($"{other.name} toggled {gameObject.name}");
                }
                else
                {
                    onExit?.Invoke(other);
                    Debug.Log($"{other.name} untoggled {gameObject.name}");
                }
            }
            else if (!isActive)
            {
                isActive = true;
                onEnter?.Invoke(other);
                Debug.Log($"{other.name} pressed {gameObject.name}");
            }
        }
        
        public void Exit(Collider other)
        {
            if (!toggle && isActive)
            {
                isActive = false;
                onExit?.Invoke(other);
                Debug.Log($"{other.name} released {gameObject.name}");
            }
        }

        private bool ValidateCollision(Collider other)
        {
            return layerMask == (layerMask | (1 << other.gameObject.layer));
        }
    }
}
