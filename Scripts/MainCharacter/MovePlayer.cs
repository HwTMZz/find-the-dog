using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MovePlayer : MonoBehaviour
{
    private CharacterController character;
    private Animator animator;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Collider Sword;

    [SerializeField] private float speed = 1f;
    private float turnSmoothVelocity = 0f;
    [SerializeField] private float smoothTime = 0.1f;
    [SerializeField] private float sprintSpeed = 3.0f;
    private Vector3 finalVelocity;

    [SerializeField] private float jumpForce = 4.0f;
    [SerializeField] private float jumpDelay = 0.2f; // delay to play jump animation before applying movement
    private float ySpeed;

    [SerializeField] private float stopMovingDuringAttackDuration = 2f;

    private Vector3 horizontalVelocity = Vector3.zero;
    private int isWalkingHash;
    private int isRunningHash;
    private const string attackTrigger = "Attack";
    private const string jumpTrigger = "Jump";
    private bool prevWalking = false;
    private bool jumpTriggered = false;

    private bool isMovementStopped = false;

    // Dash settings
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 2.0f;
    private bool isDashing = false;
    private bool canDash = true;
    private Vector3 dashDirection = Vector3.zero;
    private bool canHeal = true;

    // Music fade settings
    [Header("Audio")]
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private float musicFadeDuration = 3f;

    //Hp
    public int Health = 100;
    [SerializeField] private Slider HealthBar;

    // death
    private bool isDead = false;

    void Start()
    {
        character = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        isWalkingHash = Animator.StringToHash("isWalking");
        isRunningHash = Animator.StringToHash("isRunning");

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        Sword.enabled = false;

        if (musicAudioSource == null)
        {
            musicAudioSource = FindObjectOfType<AudioSource>();
        }
    }

    void Update()
    {
        Movement();
        Attack();
        HandleAttack();
        Died();

        if (Input.GetKeyDown(KeyCode.E) && canHeal && Health < 100)
        {
            Health += 40;
            canHeal = false;
        }

        if (Health > 100)
        {
            Health = 100;
        }

    }

    void Movement()
    {
        if (isMovementStopped)
        {
            if (animator != null)
            {
                animator.SetBool(isWalkingHash, false);
                animator.SetBool(isRunningHash, false);
            }

            character.Move(Vector3.zero);
            prevWalking = false;
            return;
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(horizontal, 0, vertical).normalized;

        bool walking = direction.magnitude >= 0.1f;

        if (walking)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + (cameraTransform ? cameraTransform.eulerAngles.y : 0f);
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, smoothTime);
            transform.rotation = Quaternion.Euler(0, angle, 0);

            Vector3 moveDir = Quaternion.Euler(0, targetAngle, 0) * Vector3.forward;
            horizontalVelocity = moveDir.normalized * speed;
        }
        else
        {
            horizontalVelocity = Vector3.zero;
        }

        // Gravity
        if (character.isGrounded && ySpeed < 0f)
        {
            ySpeed = -2f;

            if (animator != null)
            {
                animator.ResetTrigger(jumpTrigger);
            }
            jumpTriggered = false;
        }

        ySpeed += Physics.gravity.y * Time.deltaTime;

        if (character.isGrounded && Input.GetButtonDown("Jump") && !jumpTriggered)
        {
            jumpTriggered = true;
            if (animator != null)
                animator.SetTrigger(jumpTrigger);
            StartCoroutine(JumpAfterDelay());
        }

        if (isDashing)
        {
            horizontalVelocity = dashDirection * dashSpeed;
        }

        finalVelocity = horizontalVelocity + Vector3.up * ySpeed;

        // Sprint
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.LeftControl))
        {
            finalVelocity = new Vector3(finalVelocity.x * sprintSpeed, finalVelocity.y, finalVelocity.z * sprintSpeed); // Sprint multiplier (no effect on y)
            if (animator != null)
                animator.SetBool(isRunningHash, true);
        }
        else
        {
            if (animator != null)
                animator.SetBool(isRunningHash, false);
        }

        // #####    #####   *****   *   *  _____
        // #    #   #   #   *       *   *       |
        // #    #   #####   *****   *****     \ | /
        // #    #   #   #       *   *   *      \|/
        // #####    #   #   *****   *   *       v

        if (Input.GetMouseButtonDown(1) && canDash && !isDashing)
        {
            if (!isMovementStopped)
            {
                Vector3 dir = horizontalVelocity;
                if (dir.sqrMagnitude < 0.01f)
                    dir = transform.forward;
                dashDirection = dir.normalized;
                StartCoroutine(DashCoroutine());
            }
        }

        character.Move(finalVelocity * Time.deltaTime);

        if (walking != prevWalking)
        {
            if (animator != null)
                animator.SetBool(isWalkingHash, walking);
            prevWalking = walking;
        }
    }

    void Attack()
    {
        Sword.enabled = false;
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName("Attack"))
        {
            if (Input.GetMouseButtonDown(0))
            {
                animator.SetTrigger(attackTrigger);
                StartCoroutine(StopMovingWhileAttack());
                StartCoroutine(EnableSwordAfterDelay(1f));
            }
        }
    }

    void HandleAttack()
    {
        if (animator.GetBool(attackTrigger))
        {
            finalVelocity = Vector3.zero;
        }
    }
    private IEnumerator EnableSwordAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Debug.Log("Enable Sword Collider");
        Sword.enabled = true;
    }

    private IEnumerator JumpAfterDelay()
    {
        yield return new WaitForSeconds(jumpDelay);
        ySpeed = jumpForce;
    }
    private IEnumerator StopMovingWhileAttack()
    {
        isMovementStopped = true;
        yield return new WaitForSeconds(stopMovingDuringAttackDuration);
        isMovementStopped = false;
    }

    private IEnumerator DashCoroutine()
    {
        canDash = false;
        isDashing = true;
        if (animator != null)
        {
            animator.SetBool(isRunningHash, true);
        }

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;

        // cooldown before next dash
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
        Debug.Log("Dash Ready");
    }

    void Died()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (Health <= 0 && !isDead)
        {
            isDead = true;
            animator.SetTrigger("Die");
            Debug.Log("Player Dead");

            StartCoroutine(FadeOutMusic(musicFadeDuration));

            StartCoroutine(GameOver());

            this.enabled = false;
        }
    }

    private IEnumerator FadeOutMusic(float duration)
    {
        if (musicAudioSource == null)
            yield break;

        float startVolume = musicAudioSource.volume;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            musicAudioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }
        musicAudioSource.volume = 0f;
    }

    public IEnumerator GameOver()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("Home");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "MonsterHit" && ControlMonster.PunchAttack)
        {
            animator.SetTrigger("Damage");
            Health -= 10;
            ControlMonster.PunchAttack = false;
            Debug.Log("Player Health: " + Health);
            HealthBar.value = Health;
        }
    }
}
