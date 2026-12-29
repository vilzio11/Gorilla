using Normal.Realtime;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Rigidbody), typeof(XRGrabInteractable), typeof(RealtimeTransform))]
public class NetworkGrabbable : MonoBehaviour
{
    private Rigidbody rb;
    private XRGrabInteractable grab;
    private RealtimeTransform realtimeTransform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grab = GetComponent<XRGrabInteractable>();
        realtimeTransform = GetComponent<RealtimeTransform>();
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

    private void Update()
    {
        // Someone else took it from our hand, so let go
        if (grab.isSelected && !realtimeTransform.isOwnedLocallySelf)
        {
            grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)grab);
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        // Only the owner can move a RealtimeTransform
        realtimeTransform.RequestOwnership();
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        // Still ours? Then turn physics back on so it falls or flies.
        // (Without this, a stolen object can stay frozen in the air.)
        if (realtimeTransform.isOwnedLocallySelf)
        {
            rb.isKinematic = false;
        }
    }
}