using UnityEngine;

public class B4P2Magic : MonoBehaviour
{
    [Tooltip("移動速度")]
    [SerializeField] private float moveSpeed = 3.0f;

    [Tooltip("攻撃力")]
    [SerializeField] private int attackPower = 5;

    private Rigidbody2D rb;
    private Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = direction * moveSpeed;
    }

    void CreateMagic(Vector2 dir)
    {
        direction = dir;
    }

    /// <summary>
    /// 飛ばす方向を指定する
    /// </summary>
    /// <param name="d">方向</param>
    public void SetDirection(Vector2 d)
    {
        direction = d;
    }

}
