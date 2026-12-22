using System.Collections;
using UnityEngine;
//using UnityEngine.UIElements;

// 拡縮に使用する
public class EnemyGrowInterval : MonoBehaviour
{
    [Tooltip("各段階の成長時間")]
    [SerializeField] public float[] intervals = { 1.0f, 0.3f, 2.0f };

    [Tooltip("各段階の拡縮率")]
    [SerializeField] public float[] scales = { 0.3f, 5.0f, 0.0f };

    /// <summary>
    /// yのスケールを変更する
    /// </summary>
    /// <param name="targetScaleY">変更後のスケールy</param>
    /// <param name="interval">変更にかける時間</param>
    public IEnumerator ChangeScaleY(float targetScaleY, float interval)
    {
        Vector3 startScale = transform.localScale; // 開始時のスケール
        Vector3 targetScale = new Vector3(startScale.x, targetScaleY, startScale.z); // 変更後のスケール
        float timer = interval;
        while (timer > 0.0f)
        {
            timer -= Time.deltaTime;
            float t = Mathf.Clamp01(1.0f - timer / interval);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
        transform.localScale = targetScale;
    }

    /// <summary>
    /// xのスケールを変更する
    /// </summary>
    /// <param name="targetScaleX">変更後のスケール</param>
    /// <param name="interval">変更にかける時間</param>
    public IEnumerator ChangeScaleX(float targetScaleX, float interval)
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = new Vector3(targetScaleX, startScale.x, startScale.z);
        float timer = interval;
        while (timer > 0.0f)
        {
            timer -= Time.deltaTime;
            float t = Mathf.Clamp01(1.0f - timer / interval);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
        transform.localScale = targetScale;
    }

    /// <summary>
    /// スケールを変更する
    /// </summary>
    /// <param name="scale">変更後のスケール</param>
    /// <param name="interval">変更にかける時間</param>
    public IEnumerator ChangeScale(float scale, float interval)
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = new Vector2(1.0f, 1.0f) * scale;
        float timer = interval;
        while (timer > 0.0f)
        {
            timer -= Time.deltaTime;
            float t = Mathf.Clamp01(1.0f - timer / interval);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
        transform.localScale = targetScale;
    }
}
