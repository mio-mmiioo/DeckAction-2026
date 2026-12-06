using System.Collections;
using UnityEngine;

public class Boss2FadeImage : MonoBehaviour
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

    private IEnumerator FadeOut()
    {
        Color color = sr.color;
        float timer = 0.0f;
        while(timer < fadeTime)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(initialAlpha, 0.0f, timer / fadeTime);
            sr.color = color;
            yield return null;
        }
        Destroy(gameObject);
    }
}
