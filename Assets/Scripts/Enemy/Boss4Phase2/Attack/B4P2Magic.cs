using UnityEngine;

public class B4P2Magic : MonoBehaviour
{
    [Tooltip("移動速度")]
    [SerializeField] private float moveSpeed = 3.0f;

    [Tooltip("攻撃力")]
    [SerializeField] private int attackPower = 5;

    private B4P2MagicManager magicManager;
    private Rigidbody2D rb;
    private Vector2 direction;
    private bool isMove = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isMove == true)
        {
            rb.linearVelocity = direction * moveSpeed;
        }
    }

    public void CreateMagic(Vector2 dir)
    {
        direction = dir;
        isMove = true;
    }

    /// <summary>
    /// 飛ばす方向を指定する
    /// </summary>
    /// <param name="d">方向</param>
    public void SetDirection(Vector2 d)
    {
        direction = d;
    }

    public void SetManager(B4P2MagicManager manager)
    {
        magicManager = manager;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CharaHp charaHp = other.gameObject.GetComponent<CharaHp>();
            Debug.Log($"プレイヤーは{this.name}から" + attackPower + "の攻撃を受けた");
            charaHp.TakeDamage(attackPower);
            magicManager.Remove(gameObject);
            Destroy(gameObject);
        }
        if (other.gameObject.CompareTag("Ground"))
        {
            magicManager.Remove(gameObject);
            Destroy(gameObject);
        }
    }
}
