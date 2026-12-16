using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class B4P2Ice : MonoBehaviour
{
    [Tooltip("攻撃力を指定してください")]
    [SerializeField] private int attackPower = 5;

    [Tooltip("1段階目から2段階目へ移るときの待ち時間")]
    [SerializeField] private float firstWaitTime = 2.0f;

    [Tooltip("2段階目から小さくしていく前の待ち時間")]
    [SerializeField] private float secondWaitTime = 3.0f;

    [Tooltip("氷の各段階の成長時間")]
    [SerializeField] private float[] growIntervals = { 1.0f, 0.3f, 2.0f };

    [Tooltip("氷の各段階のy方向の拡縮率")]
    [SerializeField] private float[] growScales = { 0.3f, 5.0f, 0.0f };

    private float defaultScaleX = 0.5f; // 初期のxのスケール

    private B4P2IceManager iceManager;

    void Awake()
    {
        transform.localScale = new Vector3(defaultScaleX, 0.0f, 0.0f);
    }

    /// <summary>
    /// 氷の成長を開始する
    /// </summary>
    public void StartGrow()
    {
        StartCoroutine(Grow());
    }

    /// <summary>
    /// 氷が成長して、消えるまで
    /// </summary>
    private IEnumerator Grow()
    {
        yield return StartCoroutine(ScaleChange(growScales[0], growIntervals[0])); // 1段階目の成長
        yield return new WaitForSeconds(firstWaitTime);

        GetComponent<BoxCollider2D>().enabled = true; // 攻撃判定を有効にする

        yield return StartCoroutine(ScaleChange(growScales[1], growIntervals[1])); // 2段階目の成長
        yield return new WaitForSeconds(secondWaitTime);

        yield return StartCoroutine(ScaleChange(growScales[2], growIntervals[2])); // 小さくする

        // 小さくし終えたら削除する
        iceManager.Remove(gameObject);
        Destroy(gameObject);
    }

    /// <summary>
    /// 指定の拡縮率に変更する
    /// </summary>
    /// <param name="targetScaleY">変更後のyの値</param>
    /// <param name="interval">変更にかける時間</param>
    private IEnumerator ScaleChange(float targetScaleY, float interval)
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = new Vector3(startScale.x, targetScaleY, startScale.z);
        float timer = interval;
        while (timer > 0.0f)
        {
            timer -= Time.deltaTime;
            float t = Mathf.Clamp01(1 - timer / interval);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
        transform.localScale = targetScale;
        //Debug.Log($"ScaleChange 終了: {targetScaleY}");
    }

    public void SetManager(B4P2IceManager manager)
    {
        iceManager = manager;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CharaHp charaHp = other.GetComponent<CharaHp>();
            Debug.Log($"プレイヤーは{this.name}から" + attackPower + "の攻撃を受けた");
            charaHp.TakeDamage(attackPower);
        }
    }

    private void SetLocalScaleX(float scaleX)
    {
        Vector3 scale = transform.localScale;
        scale.x = scaleX;
        transform.localScale = scale;
    }
}
