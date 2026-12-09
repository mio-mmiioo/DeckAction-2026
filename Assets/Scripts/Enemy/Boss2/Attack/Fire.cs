using UnityEngine;

public class Fire : MonoBehaviour
{
    [Tooltip("火が燃え続ける時間")]
    [SerializeField] private float fireDuration = 5.0f;

    [Tooltip("火の攻撃力")]
    [SerializeField] private int attackPower = 5;

    private float timer;

    void Awake()
    {
        Debug.Log("火のプレハブが生成された");
        timer = fireDuration;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0.0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CharaHp charaHp = collision.gameObject.GetComponent<CharaHp>();
            charaHp.TakeDamage(attackPower);
        }
    }
}
