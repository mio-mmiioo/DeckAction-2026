using System.Collections;
using UnityEngine;

public class WarpPortal : MonoBehaviour
{
    /// <summary>
    /// ワープホールを生成する
    /// </summary>
    /// <param name="appearTime">出現にかかる時間</param>
    /// <param name="maxScaleY">スケールyの最大値</param>
    public void Create(float appearTime, float maxScaleY, Vector3 position, Vector3 rotation)
    {
        Debug.Log("ワープホール作成開始");
        transform.position = position;
        transform.Rotate(rotation);
        StartCoroutine(CreatePortal(appearTime, maxScaleY));
    }

    public IEnumerator CreatePortal(float appearTime, float maxScaleY)
    {
        transform.localScale = new Vector3(transform.localScale.x, 0.0f, transform.localScale.z);

        float timer = appearTime;
        Vector3 scale = transform.localScale;
        scale.y = 0.0f;
        transform.localScale = scale;

        while (timer >= 0.0f)
        {
            timer -= Time.deltaTime;
            float t = Mathf.Clamp01(1.0f - (timer / appearTime));
            scale.y = Mathf.SmoothStep(0.0f, maxScaleY, t);
            transform.localScale = scale;
            yield return null;
        }
        scale.y = maxScaleY;
        transform.localScale = scale;
    }

    public IEnumerator ClosePortal(float closeTime, float maxScaleY)
    {
        float timer = closeTime;
        Vector3 scale = transform.localScale;
        float startY = scale.y;

        while (timer >= 0.0f)
        {
            timer -= Time.deltaTime;
            float tmp = Mathf.Clamp01(timer / closeTime);
            float t = Mathf.SmoothStep(0.0f, 1.0f, tmp); // 最後は早く閉じさせる
            scale.y = Mathf.SmoothStep(startY, 0.0f, t);
            transform.localScale = scale;
            yield return null;
        }
        scale.y = 0.0f;
        transform.localScale = scale;

        Destroy(gameObject); // 閉じたら削除
    }
}
