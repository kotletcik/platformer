using UnityEngine;

namespace Game023
{
    /// <summary>
    /// Keeps ambient atmospheric particle systems centered on the main camera
    /// so fog, spores, and fireflies surround the player throughout the level.
    /// </summary>
    public class DarkAtmosphereFollower : MonoBehaviour
    {
        [SerializeField] private Vector3 offset = new Vector3(0f, 0f, 0f);
        [SerializeField] private bool followX = true;
        [SerializeField] private bool followY = true;

        private Transform _target;

        private void LateUpdate()
        {
            if (_target == null && Camera.main != null)
            {
                _target = Camera.main.transform;
            }

            if (_target == null) return;

            Vector3 pos = transform.position;
            if (followX) pos.x = _target.position.x + offset.x;
            if (followY) pos.y = _target.position.y + offset.y;
            transform.position = pos;
        }
    }
}
