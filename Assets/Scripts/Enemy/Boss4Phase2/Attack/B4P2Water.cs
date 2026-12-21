using System.Collections;
using System.Linq;
using UnityEngine;

public class B4P2Water : MonoBehaviour
{
    [Tooltip("攻撃力")]
    [SerializeField] private int attackPower = 5;

    [Tooltip("移動速度")]
    [SerializeField] private float moveSpeed = 3.0f;

    [Tooltip("水滴の各段階の成長時間")]
    [SerializeField] private float[] growIntervals = { 0.1f, 0.1f, 0.1f, 0.1f, 0.1f };

    [Tooltip("水滴の各段階の拡縮率")]
    [SerializeField] private float[] growScales = { 0.2f, 0.5f, 0.7f, 0.9f, 1.0f };

    [Tooltip("成長後落下するまでの待ち時間")]
    [SerializeField] private float fallWaitTime = 0.5f;

    private Vector2 defaultScale = new Vector2(0.0f, 0.0f); // 初期のスケール

    private B4P2WaterManager waterManager; // 管理者
    private Rigidbody2D rb;
    private bool isStartFall = false;

    void Awake()
    {
        transform.localScale = defaultScale;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isStartFall == true)
        {
            rb.linearVelocity = Vector2.down * moveSpeed;
        }
    }

    public void CreateWater()
    {
        StartCoroutine(Grow());
    }

    public void SetManager(B4P2WaterManager manager)
    {
        waterManager = manager;
    }

    private IEnumerator Grow()
    {
        for(int count = 0; count < growIntervals.Count(); count++)
        {
            yield return StartCoroutine(ScaleChange(growScales[count], growIntervals[count]));
        }
        yield return new WaitForSeconds(fallWaitTime);
        isStartFall = true;

    }

    private IEnumerator ScaleChange(float scale, float interval)
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = new Vector2(1.0f, 1.0f) * scale;
        float timer = interval;
        while (timer > 0.0f)
        {
            timer -= Time.deltaTime;
            float t = Mathf.Clamp01(1 - timer / interval);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
        transform.localScale = targetScale;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CharaHp charaHp = other.gameObject.GetComponent<CharaHp>();
            Debug.Log($"プレイヤーは{this.name}から" + attackPower + "の攻撃を受けた");
            charaHp.TakeDamage(attackPower);
        }
        if (other.gameObject.CompareTag("Ground"))
        {
            waterManager.Remove(gameObject);
            Destroy(gameObject);
        }
    }
}
