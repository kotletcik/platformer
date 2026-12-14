using UnityEngine;

namespace Game023
{
    public class SwingingVine : MonoBehaviour
    {
        [Header("Vine Geometry")]
        [SerializeField] private float vineLength = 5.5f;
        [SerializeField] private float minGrabDistance = 1.2f;

        [Header("Pendulum Physics")]
        [SerializeField] private float gravityTorque = 16.0f;
        [SerializeField] private float swingControlAccel = 14.0f;
        [SerializeField] private float damping = 1.2f;
        [SerializeField] private float maxAngleDegrees = 52f;
        [SerializeField] private float idleSwayAmplitudeDeg = 4.0f;
        [SerializeField] private float idleSwaySpeed = 1.6f;

        [Header("Launch Settings")]
        [SerializeField] private float launchTangentialMultiplier = 1.15f;
        [SerializeField] private float launchHorizontalBoost = 4.5f;
        [SerializeField] private float launchVerticalVelocity = 8.8f;

        private float angleRad = 0f;
        private float angularVelocity = 0f;
        private bool isOccupied = false;
        private float horizontalInput = 0f;
        private float idlePhaseOffset = 0f;

        public float VineLength => vineLength;
        public bool IsOccupied => isOccupied;

        void Awake()
        {
            idlePhaseOffset = transform.position.x * 0.7f;
        }

        public void SetVineLength(float length)
        {
            vineLength = Mathf.Max(2.0f, length);
        }

        public void OnPlayerGrab(float entryHorizontalVelocity)
        {
            isOccupied = true;
            angularVelocity += Mathf.Clamp(entryHorizontalVelocity * 0.45f, -3.5f, 3.5f);
        }

        public void OnPlayerRelease()
        {
            isOccupied = false;
            horizontalInput = 0f;
        }

        public void SetSwingInput(float input)
        {
            horizontalInput = Mathf.Clamp(input, -1f, 1f);
        }

        public float ClampGrabDistance(float distance)
        {
            return Mathf.Clamp(distance, minGrabDistance, Mathf.Max(minGrabDistance, vineLength - 0.35f));
        }

        public Vector3 GetWorldPointAtDistance(float distance)
        {
            Vector3 localOffset = new Vector3(0f, -distance, 0f);
            return transform.TransformPoint(localOffset);
        }

        public Vector2 GetLaunchVelocity(float playerInputX, float grabDistance)
        {
            // Tangential velocity from pendulum motion: v_t = omega * r along (cos(a), sin(a))
            float tangentialSpeed = angularVelocity * grabDistance * launchTangentialMultiplier;
            float vx = tangentialSpeed * Mathf.Cos(angleRad) + playerInputX * launchHorizontalBoost;
            float vy = launchVerticalVelocity + Mathf.Max(0f, tangentialSpeed * Mathf.Sin(angleRad) * 0.35f);
            return new Vector2(vx, vy);
        }

        void Update()
        {
            if (GameManager.instance != null && GameManager.instance.currentGameState != GameState.GS_GAME)
            {
                return;
            }

            float dt = Time.deltaTime;
            float maxRad = maxAngleDegrees * Mathf.Deg2Rad;

            if (isOccupied)
            {
                float gravityAcc = -(gravityTorque / Mathf.Max(1.0f, vineLength)) * Mathf.Sin(angleRad);
                float controlAcc = horizontalInput * swingControlAccel / Mathf.Max(1.0f, vineLength);

                angularVelocity += (gravityAcc + controlAcc) * dt;
                angularVelocity *= Mathf.Max(0f, 1f - damping * 0.35f * dt);
                angleRad += angularVelocity * dt;

                if (angleRad > maxRad)
                {
                    angleRad = maxRad;
                    if (angularVelocity > 0f) angularVelocity = 0f;
                }
                else if (angleRad < -maxRad)
                {
                    angleRad = -maxRad;
                    if (angularVelocity < 0f) angularVelocity = 0f;
                }
            }
            else
            {
                float targetIdleAngle = Mathf.Sin(Time.time * idleSwaySpeed + idlePhaseOffset) * (idleSwayAmplitudeDeg * Mathf.Deg2Rad);
                float springAcc = -(gravityTorque / Mathf.Max(1.0f, vineLength)) * Mathf.Sin(angleRad - targetIdleAngle);
                angularVelocity += springAcc * dt;
                angularVelocity *= Mathf.Max(0f, 1f - damping * dt);
                angleRad += angularVelocity * dt;
            }

            transform.localRotation = Quaternion.Euler(0f, 0f, angleRad * Mathf.Rad2Deg);
        }
    }
}
