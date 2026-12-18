using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class CharacterController2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private Sprite facingLeftSprite;
    [SerializeField] private Sprite facingRightSprite;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer characterSprite;
    private Sprite defaultFacingLeftSprite;
    private Sprite defaultFacingRightSprite;
    private bool isGrounded;
    private float horizontalInput;
    private bool isControlled;
    [SerializeField] private float fallRestartHeight = -5.6f;
    private static bool levelReloadRequested;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        characterSprite = GetComponent<SpriteRenderer>();
        defaultFacingLeftSprite = facingLeftSprite;
        defaultFacingRightSprite = facingRightSprite;
        levelReloadRequested = false;
    }

    public void ApplyPlayableSkin(int skinId)
    {
        facingLeftSprite = defaultFacingLeftSprite;
        facingRightSprite = defaultFacingRightSprite;

        if (skinId == CharacterSkinCatalog.RabbitSkin || skinId == CharacterSkinCatalog.BearSkin)
            CharacterSkinCatalog.TryGetSkinSprites(skinId, out facingLeftSprite, out facingRightSprite);

        if (characterSprite != null && facingRightSprite != null)
        {
            characterSprite.sprite = facingRightSprite;
            characterSprite.flipX = false;
        }
    }

    public void SetActive(bool active)
    {
        isControlled = active;
        if (!active)
        {
            horizontalInput = 0f;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private void Update()
    {
        if (!levelReloadRequested && transform.position.y <= fallRestartHeight)
        {
            levelReloadRequested = true;
            if (GameManager.Instance != null) GameManager.Instance.ResetLevelCoins();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
            return;
        }

        if (!isControlled) return;

        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (horizontalInput < 0f) SetFacing(false);
        else if (horizontalInput > 0f) SetFacing(true);

        isGrounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
            Jump();
    }

    private void FixedUpdate()
    {
        if (!isControlled) return;
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    public void Jump()
    {
        if (isGrounded) rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void SetFacing(bool right)
    {
        if (characterSprite == null) return;
        Sprite selected = right ? facingRightSprite : facingLeftSprite;
        if (selected != null)
        {
            characterSprite.sprite = selected;
            characterSprite.flipX = false;
            return;
        }

        Sprite fallback = right ? facingLeftSprite : facingRightSprite;
        if (fallback == null) return;
        characterSprite.sprite = fallback;
        characterSprite.flipX = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
    }
}
