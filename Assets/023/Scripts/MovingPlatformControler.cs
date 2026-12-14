//Wiktoria Burniak, Paweł Gardzijewski
using UnityEngine;

namespace Game023
{
    public class MovingPlatformControler : MonoBehaviour
    {
        [Range(0.01f, 15.0f)][SerializeField] private float moveSpeed = 1f;
        [SerializeField] private float moveRange = 2.0f;
        private float startPositionX;
        private bool isMovingRight = false;

        void Awake()
        {
            startPositionX = this.transform.position.x;
        }

        void MoveRight()
        {
            transform.Translate(Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
        }

        void MoveLeft()
        {
            transform.Translate(-(Time.deltaTime * moveSpeed), 0.0f, 0.0f, Space.World);
        }

        // Update is called once per frame
        void Update()
        {
            if (isMovingRight)
            {
                if (this.transform.position.x < startPositionX + moveRange)
                {
                    MoveRight();
                }
                else
                {
                    isMovingRight = false;
                    MoveLeft();
                }
            }
            else
            {
                if (this.transform.position.x > startPositionX - moveRange)
                {
                    MoveLeft();
                }
                else
                {
                    isMovingRight = true;
                    MoveRight();
                }
            }
        }
    }
}
