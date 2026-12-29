using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using Normal.Realtime;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(RealtimeView))]
[RequireComponent(typeof(RealtimeTransform))]
public class NetworkedGrabbable : MonoBehaviour {
    private XRGrabInteractable grabInteractable;
    private RealtimeView realtimeView;

    private void Awake() {
        grabInteractable = GetComponent<XRGrabInteractable>();
        realtimeView = GetComponent<RealtimeView>();
    }

    private void OnEnable() {
        grabInteractable.selectEntered.AddListener(OnGrab);
    }

    private void OnDisable() {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
    }

    private void OnGrab(SelectEnterEventArgs args) {
        realtimeView.RequestOwnership();
    }
}