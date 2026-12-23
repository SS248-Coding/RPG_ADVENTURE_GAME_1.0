using UnityEngine;
using UnityEngine.UI;
using System.Collections; 

public class Player : MonoBehaviour

{

    public int coinsCollected = 0;

    public float moveSpeed = 5f;
    private Rigidbody2D rb;

    public float jumpForce = 10f;

    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool isGrounded;

    private Animator animator;

    public int extraJumpsValue = 1;
    private int extraJumps;

    public int health = 100;
    private SpriteRenderer spriteRenderer;

    private AudioSource audioSource;

    public Image healthBar;

    public AudioClip jumpSFX;
    public AudioClip damageSFX;
    public AudioClip coinSFX;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
        extraJumps = extraJumpsValue;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>(); 
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
      
        float moveInput = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (isGrounded)
        {
            extraJumps = extraJumpsValue;
        }

        if (Input.GetKeyDown(KeyCode.Space)) {
            if (isGrounded)
            {
                Debug.Log("Worked");
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                PlaySFX(jumpSFX);
            } else if (extraJumps > 0)
            {
                Debug.Log("Worked");
                PlaySFX(jumpSFX);
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                extraJumps--;
            }
        }

        SetAnimation(moveInput);

        healthBar.fillAmount = (float)health / 100f;

        if (rb.position.y < -16f)
        {
            Die();
        }
    }

    private void FixedUpdate() {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void SetAnimation(float moveInput)
    {
        if (isGrounded)
        {
            if (moveInput == 0)
            {
                animator.Play("Player_Idle");
            } else
            {
                if (moveInput > 0)
                {
                    transform.localScale = new Vector3(1, 1, 1);
                } else
                {
                    transform.localScale = new Vector3(-1, 1, 1);
                }
                animator.Play("Player_Run");
            }
        } else
        {
          if (rb.linearVelocity.y > 0)
          {
            animator.Play("Player_Jump");
          } else
          {
            animator.Play("Player_Fall");
          }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Damage"))
        {
            health -= 25;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            StartCoroutine(FlashRed());
            PlaySFX(damageSFX);
            if (health <= 0)
            {
                // Handle player death (e.g., reload scene, show game over screen, etc.)
                Die();
                Debug.Log("Player is dead!");
            }
        }
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    private void PlaySFX(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.Play();
    }

    
}
