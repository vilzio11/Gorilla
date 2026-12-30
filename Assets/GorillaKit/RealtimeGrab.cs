using Normal.Realtime;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace GorillaKit
{
    [RequireComponent(typeof(RealtimeTransform))]
    public class RealtimeGrab : Grab
    {
        private Rigidbody rb;
        private RealtimeTransform realtimeTransform;

        private void Start()
        {
            rb = GetComponent<Rigidbody>();
            realtimeTransform = GetComponent<RealtimeTransform>();
        }

        private void Update()
        {
            if (grab.isSelected && !realtimeTransform.isOwnedLocallySelf)
            {
                grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)grab);
            }
        }

        protected override void OnGrab(SelectEnterEventArgs args)
        {
            realtimeTransform.RequestOwnership();
        }

        protected override void OnRelease(SelectExitEventArgs args)
        {
            if (realtimeTransform.isOwnedLocallySelf)
            {
                rb.isKinematic = false;
            }
        }
    }
}