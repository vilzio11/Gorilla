using GorillaKit;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace Blocks
{
    public class Item : Grab
    {
        // after grab wait for release, on collision snap to grid
        public GameObject blockPrefab;
        public float blockSize = 0.5f;
        
        private bool wasGrabbed;
        private bool wasReleased;

        private void OnCollisionEnter(Collision collision)
        {
            if (wasGrabbed && wasReleased)
            {
                wasGrabbed = false;
                wasReleased = false;
                Instantiate(blockPrefab, SnapToGrid(blockSize), Quaternion.identity);
                Destroy(gameObject);
            }
        }

        protected override void OnGrab(SelectEnterEventArgs args)
        {
            wasGrabbed = true;
        }

        protected override void OnRelease(SelectExitEventArgs args)
        {
            if (wasGrabbed) wasReleased = true;
        }

        private Vector3 SnapToGrid(float gridSize)
        {
            var pos = new Vector3(
                Mathf.Round(transform.position.x / gridSize) * gridSize, 
                Mathf.Round(transform.position.y / gridSize) * gridSize + gridSize/2,
                Mathf.Round(transform.position.z / gridSize) * gridSize);

            return pos;
        }
    }
}
