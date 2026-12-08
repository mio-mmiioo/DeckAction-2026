using UnityEngine;

public class FireBall : MonoBehaviour
{
    [Tooltip("追跡時間")]
    [SerializeField] private float chaseTime = 2.0f;

    [Tooltip("移動速度")]
    [SerializeField] private float moveSpeed = 0.01f;

    [Tooltip("回転速度、値が小さいほど大きくカーブします")]
    [SerializeField] private float rotateSpeed = 180.0f;

    private Rigidbody2D rb;
    private Vector2 moveDirection; // 移動方向
    private FireBallManager fireManager;
    private float chaseTimer; // 追跡時間を管理するタイマー
    private bool isLaunch; // 発射したならtrue

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        chaseTimer = chaseTime;
        isLaunch = true;
    }

    void Update()
    {
        if (isLaunch == true)
        {
            if (chaseTimer > 0.0f)
            {
                chaseTimer -= Time.deltaTime;
            }
            rb.linearVelocity = moveDirection * moveSpeed * Time.deltaTime;
        }
    }

    public void Init(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    public void SetPosition(Vector3 pos)
    {
        //transform.position = pos;

        // 移動方向もここでセット
        Vector2 targetDirection = ((Vector2)pos - rb.position).normalized;
        float angle = Vector2.SignedAngle(moveDirection, targetDirection);
        float rotation = Mathf.Clamp(angle, -rotateSpeed * Time.deltaTime, rotateSpeed * Time.deltaTime);
        moveDirection = Quaternion.Euler(0.0f, 0.0f, rotation) * moveDirection;
    }

    public void SetManager(FireBallManager manager)
    {
        fireManager = manager;
    }

    public float GetChaseTimer()
    {
        return chaseTimer;
    }


    // プレイヤーか地面に当たった場合は消す
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Ground"))
        {
            Debug.Log("火の玉は地面かプレイヤーとぶつかった");
            if (fireManager != null)
            {
                fireManager.RemoveFireBall(gameObject);
            }
            Destroy(gameObject);
        }
    }
}
