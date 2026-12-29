using UnityEngine;

public class FollowObject : MonoBehaviour
{
    public Transform target;
    public bool position;
    public bool rotation;
    
    private void Update()
    {
        if (position) transform.position = target.position;
        if (rotation) transform.rotation = target.rotation;
    }
}
