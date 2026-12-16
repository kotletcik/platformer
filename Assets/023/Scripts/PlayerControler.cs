//Wiktoria Burniak, Paweł Gardzijewski
using UnityEngine;

namespace Game023
{
    public class PlayerControler : MonoBehaviour
    {
        private Rigidbody2D rb2D;
        private Animator animator;
        private bool isRunning = false;
        private SpriteRenderer spriteRenderer;


        [SerializeField] private LayerMask groundLayer;


        const float rayLength = 1.5f;

        private Vector2 startPosition;

        [Header("Movement parameters")]
        [Range(0.01f, 15.0f)][SerializeField] private float moveSpeed = 0.2f;
        [SerializeField] private float jumpForce = 6.0f;

        [Header("Attack parameters")]
        [SerializeField] private float attackRange = 1.4f;
        [SerializeField] private Vector2 attackOffset = new Vector2(0.9f, 0f);
        [SerializeField] private float attackDuration = 0.35f;
        [SerializeField] private float attackCooldown = 0.45f;

        private float attackTimer = 0f;
        private float attackCooldownTimer = 0f;
        private bool hasAttackParam = false;
        private bool hasIsAttackingParam = false;

        private bool isLadder = false;
        private bool isClimbing = false;

        private float vertical;

        private SwingingVine currentVine = null;
        private SwingingVine lastVine = null;
        private float vineGrabDistance = 3.0f;
        private float vineRegrabTimer = 0f;
        private float vineAirControlTimer = 0f;

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Exit"))
            {
                if (GameManager.instance.keysCompleted)
                {
                    GameManager.instance.AddPoints(100 * GameManager.instance.GetLives());
                    GameManager.instance.LevelCompleted();
                    Debug.Log("Level completed!");
                }
                else
                {
                    Debug.Log("zbierz wszystko");
                }
            }

            if (col.CompareTag("LevelFall"))
            {
                Debug.Log("Player has fallen....");
                ReleaseVine(false);
                rb2D.linearVelocity = Vector2.zero;
                GameManager.instance.AddLives(-1);
                transform.position = startPosition;
                //Debug.LogFormat("Utrata życia! Pozostała liczba żyć: {0}", GameManager.instance.GetLives());
            }

            if (col.CompareTag("Bonus"))
            {
                GameManager.instance.AddPoints(10);
                col.gameObject.SetActive(false);
            }

            if (col.CompareTag("Enemy"))
            {
                var eagle = col.GetComponent<EagleController>();
                var darkEnemy = col.GetComponent<DarkEnemyController>();
                if ((eagle != null && eagle.IsDead) || (darkEnemy != null && darkEnemy.IsDead))
                {
                    return;
                }

                if (attackTimer > 0f || transform.position.y > col.gameObject.transform.position.y)
                {
                    Debug.Log("Killed an enemy");
                    if (eagle != null)
                    {
                        eagle.Die();
                    }
                    else if (darkEnemy != null)
                    {
                        darkEnemy.Die();
                    }
                    else
                    {
                        col.gameObject.SetActive(false);
                    }
                    GameManager.instance.AddEagleKilled(1);
                }
                else
                {
                    ReleaseVine(false);
                    rb2D.linearVelocity = Vector2.zero;
                    transform.position = startPosition;
                    GameManager.instance.AddLives(-1);

                    //Debug.LogFormat("Utrata życia! Pozostała liczba żyć: {0}", GameManager.instance.GetLives());
                    Debug.Log("Game Over");
                }
            }
            if (col.CompareTag("Heart"))
            {
                GameManager.instance.AddLives(1);
                //Debug.LogFormat("Zdobyto życie! Aktualny stan: {0}", GameManager.instance.GetLives());
                col.gameObject.SetActive(false);
            }
            if (col.CompareTag("Key"))
            {
                Color gemColor = col.GetComponent<SpriteRenderer>().color;

                if (col.gameObject.name == "Gem")
                {
                    GameManager.instance.AddKeys(0, gemColor);
                }
                else if (col.gameObject.name == "Gem (1)")
                {
                    GameManager.instance.AddKeys(1, gemColor);
                }
                else if (col.gameObject.name == "Gem (2)")
                {
                    GameManager.instance.AddKeys(2, gemColor);
                }

                col.gameObject.SetActive(false);
            }

            if (col.CompareTag("MovingPlatform"))
            {
                transform.SetParent(col.transform);
            }

            if (col.CompareTag("Ladder"))
            {
                isLadder = true;
            }

            var vine = col.GetComponentInParent<SwingingVine>();
            if (vine != null && currentVine == null)
            {
                TryGrabVine(vine);
            }

        }

        void OnTriggerStay2D(Collider2D col)
        {
            if (currentVine != null)
            {
                return;
            }

            var vine = col.GetComponentInParent<SwingingVine>();
            if (vine != null)
            {
                TryGrabVine(vine);
            }
        }

        private void TryGrabVine(SwingingVine vine)
        {
            if (vine == lastVine && vineRegrabTimer > 0f)
            {
                return;
            }

            float vInput = Input.GetAxisRaw("Vertical");
            if (IsGrounded() && vInput <= 0f)
            {
                return;
            }

            currentVine = vine;
            isLadder = false;
            isClimbing = false;
            transform.SetParent(null);

            float entryHoriz = rb2D.linearVelocity.x;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) entryHoriz += moveSpeed * 0.5f;
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) entryHoriz -= moveSpeed * 0.5f;

            float distFromPivot = Vector2.Distance(vine.transform.position, transform.position);
            vineGrabDistance = vine.ClampGrabDistance(distFromPivot);

            rb2D.linearVelocity = Vector2.zero;
            rb2D.gravityScale = 0f;
            vine.OnPlayerGrab(entryHoriz);
            transform.position = vine.GetWorldPointAtDistance(vineGrabDistance);
        }

        private void ReleaseVine(bool launch)
        {
            if (currentVine == null)
            {
                return;
            }

            SwingingVine released = currentVine;
            released.OnPlayerRelease();
            currentVine = null;
            lastVine = released;
            vineRegrabTimer = 0.35f;
            rb2D.gravityScale = 1f;

            if (launch)
            {
                float inputX = 0f;
                if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) inputX += 1f;
                if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) inputX -= 1f;

                rb2D.linearVelocity = released.GetLaunchVelocity(inputX, vineGrabDistance);
                vineAirControlTimer = 0.25f;
            }
        }

        bool IsGrounded()
        {
            float effectiveRayLength = rayLength * Mathf.Max(1f, Mathf.Abs(transform.localScale.y));
            return Physics2D.Raycast(transform.position, Vector2.down, effectiveRayLength, groundLayer.value);
        }

        void Jump()
        {
            if (IsGrounded())
            {
                rb2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                Debug.Log("Jumping....");
            }
        }

        void Awake()
        {
            startPosition = transform.position;

            rb2D = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (animator != null)
            {
                foreach (var param in animator.parameters)
                {
                    if (param.name == "Attack") hasAttackParam = true;
                    else if (param.name == "isAttacking") hasIsAttackingParam = true;
                }
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag("MovingPlatform") && col.gameObject.activeInHierarchy)
            {
                transform.SetParent(null);
            }

            if (col.CompareTag("Ladder"))
            {
                isLadder = false;
                isClimbing = false;
            }
        }

        void FixedUpdate()
        {
            if (currentVine != null)
            {
                rb2D.gravityScale = 0f;
                rb2D.linearVelocity = Vector2.zero;
                return;
            }

            if (isClimbing)
            {
                rb2D.gravityScale = 0;
                rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, vertical * moveSpeed);
            }
            else
            {
                rb2D.gravityScale = 1;
                if (vineAirControlTimer <= 0f && IsGrounded() && Mathf.Abs(rb2D.linearVelocity.x) > 0.01f)
                {
                    rb2D.linearVelocity = new Vector2(0f, rb2D.linearVelocity.y);
                }
            }
        }
        // Update is called once per frame
        void Update()
        {
            if (GameManager.instance == null ||
                GameManager.instance.currentGameState != GameState.GS_GAME)
            {
                return;
            }

            if (vineRegrabTimer > 0f) vineRegrabTimer -= Time.deltaTime;
            if (vineAirControlTimer > 0f) vineAirControlTimer -= Time.deltaTime;
            if (attackTimer > 0f) attackTimer -= Time.deltaTime;
            if (attackCooldownTimer > 0f) attackCooldownTimer -= Time.deltaTime;
            if (hasIsAttackingParam) animator.SetBool("isAttacking", attackTimer > 0f);

            if (currentVine != null)
            {
                float swingX = 0f;
                if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                {
                    spriteRenderer.flipX = false;
                    swingX += 1f;
                }
                if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                {
                    spriteRenderer.flipX = true;
                    swingX -= 1f;
                }

                currentVine.SetSwingInput(swingX);

                float climbDir = Input.GetAxisRaw("Vertical");
                if (Mathf.Abs(climbDir) > 0.01f)
                {
                    vineGrabDistance = currentVine.ClampGrabDistance(vineGrabDistance - climbDir * moveSpeed * 0.6f * Time.deltaTime);
                }

                if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
                {
                    ReleaseVine(true);
                }

                animator.SetBool("isGrounded", false);
                animator.SetBool("isRunning", false);
                animator.SetBool("isClimbing", true);
                return;
            }

            isRunning = false;
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                spriteRenderer.flipX = false;
                isRunning = true;
                transform.Translate(Time.deltaTime * moveSpeed, 0.0f, 0.0f, Space.World);
            }

            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                spriteRenderer.flipX = true;
                isRunning = true;
                transform.Translate(-(Time.deltaTime * moveSpeed), 0.0f, 0.0f, Space.World);
            }

            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }

            if (!isClimbing &&
                (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(1)) &&
                attackCooldownTimer <= 0f)
            {
                PerformAttack();
            }

            vertical = Input.GetAxis("Vertical");

           
            if (isLadder && Mathf.Abs(vertical) > 0)
            {
                isClimbing = true;
            }

            Debug.DrawRay(transform.position, rayLength * Vector2.down, Color.white, 0.25f, false);
            animator.SetBool("isGrounded", IsGrounded());
            animator.SetBool("isRunning", isRunning);
            animator.SetBool("isClimbing", isClimbing);
        }

        private void PerformAttack()
        {
            attackTimer = attackDuration;
            attackCooldownTimer = attackCooldown;

            if (hasAttackParam) animator.SetTrigger("Attack");
            if (hasIsAttackingParam) animator.SetBool("isAttacking", true);

            float facing = spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f;
            float scale = Mathf.Max(1f, Mathf.Abs(transform.localScale.x));
            Vector2 hitCenter = (Vector2)transform.position + new Vector2(facing * attackOffset.x * scale, attackOffset.y * scale);

            Collider2D[] hits = Physics2D.OverlapCircleAll(hitCenter, attackRange * scale);
            foreach (var hit in hits)
            {
                if (!hit.CompareTag("Enemy")) continue;

                var eagle = hit.GetComponent<EagleController>();
                var darkEnemy = hit.GetComponent<DarkEnemyController>();
                if (eagle != null)
                {
                    if (!eagle.IsDead)
                    {
                        eagle.Die();
                        GameManager.instance.AddEagleKilled(1);
                    }
                }
                else if (darkEnemy != null)
                {
                    if (!darkEnemy.IsDead)
                    {
                        darkEnemy.Die();
                        GameManager.instance.AddEagleKilled(1);
                    }
                }
                else
                {
                    hit.gameObject.SetActive(false);
                    GameManager.instance.AddEagleKilled(1);
                }
            }
        }

        void OnDrawGizmosSelected()
        {
            float facing = spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f;
            float scale = Mathf.Max(1f, Mathf.Abs(transform.localScale.x));
            Vector3 hitCenter = transform.position + new Vector3(facing * attackOffset.x * scale, attackOffset.y * scale, 0f);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(hitCenter, attackRange * scale);
        }

        void LateUpdate()
        {
            if (currentVine != null)
            {
                transform.position = currentVine.GetWorldPointAtDistance(vineGrabDistance);
            }
        }
    }
}
