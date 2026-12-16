using UnityEngine;

namespace Game023
{
    /// <summary>
    /// Applies horizontal parallax scrolling to a background layer relative to the main camera.
    /// </summary>
    public class DarkParallaxLayer : MonoBehaviour
    {
        [Range(0f, 1f)]
        public float parallaxFactor = 0.5f;

        private Transform camTransform;
        private Vector3 startPos;
        private Vector3 camStartPos;

        private void Start()
        {
            if (Camera.main != null)
            {
                camTransform = Camera.main.transform;
                camStartPos = camTransform.position;
            }
            startPos = transform.position;
        }

        private void LateUpdate()
        {
            if (camTransform == null) return;
            Vector3 delta = camTransform.position - camStartPos;
            transform.position = new Vector3(
                startPos.x + delta.x * parallaxFactor,
                startPos.y + delta.y * (parallaxFactor * 0.35f),
                startPos.z
            );
        }
    }
}
