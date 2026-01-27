using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class playerController : MonoBehaviour
{
    public static playerController Instance;

    [Header("移動")]
    public float moveSpeed = 3f;

    [Header("分數")]
    public int baseCoinScore = 100;

    [Header("生命 UI")]
    public Toggle[] lifeToggles;

    [Header("動畫")]
    public Animator anim;
    public string hitAnim = "dieAnim";

    [Header("無敵")]
    public float invincibleDuration = 1.5f;

    private Rigidbody2D rb;
    private Collider2D col;
    private Vector2 moveInput;

    private int currentLives;
    private bool isInvincible;



    private Vector3 spawnPos;

    private void Awake()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();


        // ⭐ 核心設定：Dynamic + 無重力
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        spawnPos = transform.position;
    }

    private void Start()
    {
        currentLives = lifeToggles.Length;
        UpdateLifeUI();
    }

    private void Update()
    {
                if (GameManager.IsPaused) return;
        if (timer.Instance == null || !timer.Instance.played)
            return;

        moveInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;
    }

private void FixedUpdate()
{
    if (GameManager.IsPaused) 
    {
        rb.velocity = Vector2.zero;
        return;
    }

    rb.velocity = moveInput * moveSpeed;
}



private void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log("Hit: " + other.name);
    if (GameManager.IsPaused) return;

    if (other.CompareTag("Coin"))
    {
        scoreManager.Instance.AddCoin();
        Destroy(other.gameObject);
        return;
    }

    if (other.CompareTag("Obstacle"))
    {
        if (isInvincible) return;
        StartCoroutine(Hit());
    }
}


private void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.collider.CompareTag("Wall"))
    {
        // 牆壁只負責阻擋，不寫任何程式
        return;
    }
}



IEnumerator Hit()
{
    isInvincible = true;

    if (anim)
        anim.Play(hitAnim, -1, 0f);

    LoseLife();

    // 無敵期間：關掉 Collider
    col.enabled = false;

    yield return new WaitForSeconds(invincibleDuration);

    col.enabled = true;
    isInvincible = false;
}




    void LoseLife()
    {
        currentLives--;
        UpdateLifeUI();

        if (currentLives <= 0)
            Die();
    }

    void Die()
    {
        rb.velocity = Vector2.zero;
        enabled = false;
        GameManager.Instance.ShowGameOver();
    }

    void UpdateLifeUI()
    {
        for (int i = 0; i < lifeToggles.Length; i++)
            lifeToggles[i].isOn = i < currentLives;
    }

    public void ResetPlayer()
    {
        transform.position = spawnPos;
        rb.velocity = Vector2.zero;
        moveInput = Vector2.zero;

        currentLives = lifeToggles.Length;
        UpdateLifeUI();

        isInvincible = false;
        col.enabled = true;
        enabled = true;

        if (anim) anim.Play("Idle", -1, 0f);
    }
}
