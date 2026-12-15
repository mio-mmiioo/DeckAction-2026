using System.Collections;
using UnityEngine;

public class B4P2Ice : MonoBehaviour
{
    [Tooltip("各段階の成長時間")]
    [SerializeField] private float[] growIntervals = { 1.0f, 0.3f };

    [Tooltip("各段階のy方向の拡縮率")]
    [SerializeField] private float[] growScales = { 0.3f, 1.0f };

    void Awake()
    {
        transform.localScale = Vector3.zero;
    }

    public void Grow1()
    {
        StartCoroutine(ScaleChange(growIntervals[0], growScales[0]));
    }

    public void Grow2()
    {
        StartCoroutine(ScaleChange(growIntervals[1], growScales[1]));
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
}
