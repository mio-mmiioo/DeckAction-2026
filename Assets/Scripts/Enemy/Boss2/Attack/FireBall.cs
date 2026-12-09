using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

public class FireBall : MonoBehaviour
{
    [Tooltip("火が生成されるタイルの数")]
    [SerializeField] private float tileCount = 2;
    
    [Tooltip("タイル1枚のサイズ")]
    [SerializeField] private float tileSize = 0.64f;

    [Tooltip("火のプレハブを設定してください")]
    [SerializeField] private GameObject firePrefab;

    [SerializeField] private LayerMask groundLayer; 


    private float chaseTime = 2.0f; // 追跡時間
    private float moveSpeed = 0.01f; // 移動速度
    private float rotateSpeed = 180.0f; // 回転速度
    private float offsetY = 0.32f; // プレイヤーを狙う時のyの補正値

    private Rigidbody2D rb;
    private Vector2 moveDirection; // 移動方向
    private FireBallManager fireManager;
    private float chaseTimer; // 追跡時間を管理するタイマー
    private bool isLaunch; // 発射したならtrue

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        chaseTimer = chaseTime;
        isLaunch = false;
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

    public void SetPlayerPosition(Vector3 pos)
    {
        pos -= new Vector3(0.0f, offsetY, 0.0f);

        // 移動方向のセット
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

    public void Launched()
    {
        isLaunch = true;
    }

    public void SetFireInfo(FireBallManager.FireInfo fireInfo)
    {
        transform.localScale = fireInfo.scale;
        chaseTime = fireInfo.chaseTime;
        moveSpeed = fireInfo.moveSpeed;
        rotateSpeed = fireInfo.rotateSpeed;
    }

    /// <summary>
    /// 着弾箇所に火を生成する
    /// </summary>
    private void CreateFire()
    {
        for (int count = 0; count < tileCount; count++)
        {
            // レイを飛ばして、y座標を取得する
            Vector2 rayStart = (Vector2)transform.position;
            RaycastHit2D hit = Physics2D.Raycast(rayStart, Vector2.down, 20.0f, groundLayer);
            if (hit.collider != null)
            {
                float startX = transform.position.x - ((tileCount - 1) * tileSize / 2.0f);
                float spawnX = startX + count * tileSize;
                float spawnY = hit.point.y;
                Vector3 spawnPosition = new Vector3(spawnX, spawnY, 0.0f);
                Instantiate(firePrefab, spawnPosition, Quaternion.identity); // 生成
            }
        }
    }

    // プレイヤーか地面に当たった場合は消す
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isLaunch == false)
        {
            return;
        }

        if (other.CompareTag("Player") || other.CompareTag("Ground"))
        {
            if (fireManager != null)
            {
                fireManager.RemoveFireBall(gameObject);
            }
            Destroy(gameObject);
        }

        if (other.CompareTag("Ground"))
        {
            Debug.Log("火が生成される");
            CreateFire(); // 着弾箇所に火を生成する
        }
    }
}
