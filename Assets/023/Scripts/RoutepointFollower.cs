//Wiktoria Burniak, Paweł Gardzijewski
using UnityEngine;

namespace Game023
{
    public class RoutepointFollower : MonoBehaviour
    {
        [SerializeField] private GameObject[] routepointArray;

        private int currentRoutepoint = 0;

        [SerializeField] private float platformSpeed = 2.0f;

        private const float reachDistance = 0.2f;

        // Update is called once per frame
        void Update()
        {
            if (routepointArray == null || routepointArray.Length == 0)
            {
                return;
            }

            float distance = Vector2.Distance(transform.position,
                routepointArray[currentRoutepoint].transform.position);

            if (distance < reachDistance)
            {
                currentRoutepoint = (currentRoutepoint + 1) % routepointArray.Length;
            }

            transform.position = Vector2.MoveTowards(transform.position,
                routepointArray[currentRoutepoint].transform.position,
                platformSpeed * Time.deltaTime);
        }
    }
}