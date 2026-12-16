using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class B4P2Ice : MonoBehaviour
{
    [Tooltip("1段階目から2段階目へ移るときの待ち時間")]
    [SerializeField] private float firstWaitTime = 2.0f;

    [Tooltip("2段階目から小さくしていく前の待ち時間")]
    [SerializeField] private float secondWaitTime = 0.5f;

    [Tooltip("氷の各段階の成長時間")]
    [SerializeField] private float[] growIntervals = { 1.0f, 0.3f, 2.0f };

    [Tooltip("氷の各段階のy方向の拡縮率")]
    [SerializeField] private float[] growScales = { 0.3f, 1.0f, 0.0f };

    private B4P2IceManager iceManager;

    void Awake()
    {
        transform.localScale = Vector3.zero;
    }

    public void StartGrow()
    {
        StartCoroutine(Grow());
    }

    //public void Grow1(float growInterval, float growScale)
    //{
    //    StartCoroutine(ScaleChange(growInterval, growScale));
    //}

    //public void Grow2(float growInterval, float growScale)
    //{
    //    StartCoroutine(ScaleChange(growInterval, growScale));
    //}

    private IEnumerator Grow()
    {
        yield return ScaleChange(growIntervals[0], growScales[0]); // 1段階目の成長
        yield return new WaitForSeconds(firstWaitTime);

        // 攻撃判定を有効にする

        yield return ScaleChange(growIntervals[1], growScales[1]); // 2段階目の成長
        yield return new WaitForSeconds(secondWaitTime);

        yield return ScaleChange(growIntervals[2], growScales[2]); // 小さくする

        iceManager.Remove(gameObject);
        Destroy(gameObject);
    }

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
    }

    public void SetManager(B4P2IceManager manager)
    {
        iceManager = manager;
    }
}
