using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace GorillaKit
{
    [RequireComponent(typeof(XRGrabInteractable))]
    public class Grab : MonoBehaviour
    {
        protected XRGrabInteractable grab;

        private void Awake()
        {
            grab = GetComponent<XRGrabInteractable>();
        }

        private void OnEnable()
        {
            grab.selectEntered.AddListener(OnGrab);
            grab.selectExited.AddListener(OnRelease);
        }

        private void OnDisable()
        {
            grab.selectEntered.RemoveListener(OnGrab);
            grab.selectExited.RemoveListener(OnRelease);
        }

        protected virtual void OnGrab(SelectEnterEventArgs args) { }
        protected virtual void OnRelease(SelectExitEventArgs args) { }
    }
}