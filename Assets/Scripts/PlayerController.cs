using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float jumpForce;
    public float gravityModifier;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public ParticleSystem hitEffect;

    public AudioClip jumpSfx;
    public AudioClip crashSfx;

    private Rigidbody rb;
    private InputAction jumpAction;
    private InputAction dashAction;
    private bool isOnGround = true;

    private int jumpCount = 0;
    private int maxJumps = 2;

    private Animator playerAnim;
    private AudioSource playerAudio;

    public bool gameOver = false;
    public bool isDashing = false;

    public int hp = 3;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Physics.gravity = new Vector3(0, -9.81f * gravityModifier, 0);

        jumpAction = InputSystem.actions.FindAction("Jump");
        dashAction = InputSystem.actions.FindAction("Sprint");

        gameOver = false;
    }

    // Update is called once per framee
    void Update()
    {
        if (dashAction != null)
        {
            isDashing = dashAction.IsPressed();
        }

        if (jumpAction.triggered && jumpCount < maxJumps && !gameOver)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(jumpForce * Vector3.up, ForceMode.Impulse);

            jumpCount++;
            isOnGround = false;

            playerAnim.SetTrigger("Jump_trig");
            dirtParticle.Stop();
            playerAudio.PlayOneShot(jumpSfx);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            hp -= 1;
            Debug.Log("HP: " + hp);

            if (hitEffect != null)
            {
                ParticleSystem effect = Instantiate(hitEffect, collision.transform.position, Quaternion.identity);

                effect.Play();

            }
            Destroy(collision.gameObject);
            playerAudio.PlayOneShot(crashSfx);
            if (hp <= 0)
            {
                Debug.Log("Game Over!");
                gameOver = true;
                playerAnim.SetBool("Death_b", true);
                playerAnim.SetInteger("DeathType_int", 1);
                explosionParticle.Play();
                dirtParticle.Stop();
                playerAudio.PlayOneShot(crashSfx);
            }
        }

    }
}