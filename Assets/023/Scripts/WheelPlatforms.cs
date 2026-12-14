//Wiktoria Burniak, Paweł Gardzijewski
using UnityEngine;

namespace Game023
{
    public class WheelPlatforms : MonoBehaviour
    {
        [SerializeField] private GameObject platformPrefab;

        private const int PLATFORMS_NUM = 6;

        // promień okręgu i prędkość ruchu platform
        [SerializeField] private float radius = 3.0f;
        [SerializeField] private float platformSpeed = 2.0f;

        [SerializeField] private bool isMoving = true;

        private GameObject[] platformsArray;

        private Vector2[] positions;

        // indeks wierzchołka, do którego zmierza i-ta platforma
        private int[] targetIndex;

        private const float reachDistance = 0.05f;

        void Awake()
        {
            platformsArray = new GameObject[PLATFORMS_NUM];
            positions = new Vector2[PLATFORMS_NUM];
            targetIndex = new int[PLATFORMS_NUM];

            Vector2 center = transform.position;

            for (int i = 0; i < PLATFORMS_NUM; i++)
            {
                float angle = i * 2.0f * Mathf.PI / PLATFORMS_NUM;
                positions[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

                platformsArray[i] = Instantiate(platformPrefab, positions[i], Quaternion.identity);

                targetIndex[i] = (i + 1) % PLATFORMS_NUM;
            }
        }

        void Update()
        {
            if (!isMoving)
            {
                return;
            }

            for (int i = 0; i < PLATFORMS_NUM; i++)
            {
                Transform platform = platformsArray[i].transform;
                Vector2 destination = positions[targetIndex[i]];

                platform.position = Vector2.MoveTowards(platform.position, destination,
                    platformSpeed * Time.deltaTime);

                if (Vector2.Distance(platform.position, destination) < reachDistance)
                {
                    targetIndex[i] = (targetIndex[i] + 1) % PLATFORMS_NUM;
                }
            }
        }

        public void SetMoving(bool moving)
        {
            isMoving = moving;
        }
    }
}