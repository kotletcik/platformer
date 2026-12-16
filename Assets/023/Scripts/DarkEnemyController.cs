//Wiktoria Burniak, Paweł Gardzijewski
using System.Collections;
using UnityEngine;

namespace Game023
{
    public class DarkEnemyController : MonoBehaviour
    {
        [Header("Patrol")]
        [Range(0.01f, 15.0f)] [SerializeField] private float moveSpeed = 2.0f;
        [SerializeField] private float moveRange = 2.5f;
        [SerializeField] private bool startMovingRight = true;
        [SerializeField] private bool facesRightByDefault = true;

        [Header("Optional Floating")]
        [SerializeField] private float bobAmplitude = 0f;
        [SerializeField] private float bobSpeed = 2.5f;

        [Header("Death")]
        [SerializeField] private float deathDelay = 0.5f;

        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private Collider2D enemyCollider;
        private Vector3 startPosition;
        private bool isMovingRight;
        private bool isDead = false;

        public bool IsDead => isDead;

        void Awake()
        {
            startPosition = transform.position;
            isMovingRight = startMovingRight;
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            enemyCollider = GetComponent<Collider2D>();
            UpdateFacing();
        }

        void Update()
        {
            if (isDead) return;

            float step = moveSpeed * Time.deltaTime;
            float x = transform.position.x;

            if (isMovingRight)
            {
                if (x < startPosition.x + moveRange)
                {
                    x += step;
                }
                else
                {
                    isMovingRight = false;
                    x -= step;
                    UpdateFacing();
                }
            }
            else
            {
                if (x > startPosition.x - moveRange)
                {
                    x -= step;
                }
                else
                {
                    isMovingRight = true;
                    x += step;
                    UpdateFacing();
                }
            }

            float y = bobAmplitude > 0f
                ? startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobAmplitude
                : transform.position.y;

            transform.position = new Vector3(x, y, transform.position.z);
        }

        private void UpdateFacing()
        {
            if (spriteRenderer == null) return;
            spriteRenderer.flipX = facesRightByDefault ? !isMovingRight : isMovingRight;
        }

        public void Die()
        {
            if (isDead) return;
            isDead = true;

            if (enemyCollider != null)
            {
                enemyCollider.enabled = false;
            }

            if (animator != null)
            {
                foreach (var param in animator.parameters)
                {
                    if (param.name == "isDead")
                    {
                        animator.SetBool("isDead", true);
                        break;
                    }
                }
            }

            StartCoroutine(DisableAfterDeath());
        }

        private IEnumerator DisableAfterDeath()
        {
            yield return new WaitForSeconds(deathDelay);
            gameObject.SetActive(false);
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (isDead) return;
            if (col.CompareTag("Player"))
            {
                if (col.gameObject.transform.position.y > transform.position.y)
                {
                    Die();
                }
            }
        }
    }
}
