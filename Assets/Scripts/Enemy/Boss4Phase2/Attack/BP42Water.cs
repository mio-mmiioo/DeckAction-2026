using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class BP42Water : MonoBehaviour
{
    [Tooltip("攻撃力")]
    [SerializeField] private int attackPower = 5;

    [Tooltip("移動速度")]
    [SerializeField] private float moveSpeed = 3.0f;

    private Rigidbody2D rb;
    private bool isStartFall = false;

    private void Awake()
    {
        rb.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isStartFall == true)
        {
            rb.linearVelocity = Vector2.down * moveSpeed;
        }
    }

    public void StartFall()
    {
        isStartFall = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CharaHp charaHp = other.GetComponent<CharaHp>();
            Debug.Log($"プレイヤーは{this.name}から" + attackPower + "の攻撃を受けた");
            charaHp.TakeDamage(attackPower);
        }
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
