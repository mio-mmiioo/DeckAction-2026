using UnityEngine;
using System.Collections;

public class FadeImage : MonoBehaviour
{
    [Tooltip("フェードアウトする時間")]
    [SerializeField] private float fadeTime = 0.3f;

    [Tooltip("初期透明度")]
    [SerializeField] private float initialAlpha = 0.5f;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// 初期化
    /// </summary>
    /// <param name="original">残像を出すキャラの画像</param>
    public void Init(SpriteRenderer original)
    {
        sr.sprite = original.sprite;
        sr.flipX = original.flipX;
        sr.flipY = original.flipY;
        sr.sortingLayerID = original.sortingLayerID;
        sr.sortingOrder = original.sortingOrder - 1;

        transform.position = original.transform.position;
        transform.rotation = original.transform.rotation;
        transform.localScale = original.transform.lossyScale;

        Color color = original.color;
        color.a = initialAlpha;
        sr.color = color;

        StartCoroutine(FadeOut());
    }

    /// <summary>
    /// 初期化
    /// </summary>
    /// <param name="original">残像を出すキャラの画像</param>
    /// <param name="time">画像が残る時間</param>
    /// <param name="alpha">画像を表示する透明度(0.5f以下がおすすめ)</param>
    public void Init(SpriteRenderer original, float time, float alpha)
    {
        sr.sprite = original.sprite;
        sr.flipX = original.flipX;
        sr.flipY = original.flipY;
        sr.sortingLayerID = original.sortingLayerID;
        sr.sortingOrder = original.sortingOrder - 1;

        transform.position = original.transform.position;
        transform.rotation = original.transform.rotation;
        transform.localScale = original.transform.lossyScale;

        Color color = original.color;
        color.a = alpha;
        sr.color = color;

        StartCoroutine(FadeOut(time, alpha));
    }

    private IEnumerator FadeOut()
    {
        Color color = sr.color;
        float timer = 0.0f;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(initialAlpha, 0.0f, timer / fadeTime);
            sr.color = color;
            yield return null;
        }
        Destroy(gameObject);
    }

    private IEnumerator FadeOut(float time, float alpha)
    {
        Color color = sr.color;
        float timer = 0.0f;
        while (timer < time)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(alpha, 0.0f, timer / time);
            sr.color = color;
            yield return null;
        }
        Destroy(gameObject);
    }
}
