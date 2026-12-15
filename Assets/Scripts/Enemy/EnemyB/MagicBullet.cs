using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class MagicBullet : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.0f;

    private Rigidbody2D rb;
    private MagicBulletManager manager;
    private Vector3 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = direction * moveSpeed;
    }

    public void SetManager(MagicBulletManager magicBulletManager)
    {
        manager = magicBulletManager;
    }

    public void Init(Vector3 targetPosition, Vector3 startPosition)
    {
        direction = (targetPosition - startPosition).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90.0f; // 向きを進行方向に合わせる
        Quaternion.Euler(0, 0, angle);
    }

    // プレイヤーか地面に当たった場合は消す
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Ground"))
        {
            manager.Remove(gameObject);
            Destroy(gameObject);
        }
    }
}
