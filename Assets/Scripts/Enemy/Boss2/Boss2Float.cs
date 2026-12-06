using System.Collections;
using UnityEngine;

public class Boss2Float : MonoBehaviour
{
    [Header("残像関連")]
    [Tooltip("FadeBoss2を設定してください")]
    [SerializeField] private GameObject afterImagePrefab;

    [Tooltip("次の残像を生成するまでの時間を指定してください")]
    [SerializeField] private float afterImageInterval = 0.05f;

    private Transform boss2Transform;
    private const float FLOAT_HEIGHT = 0.3f; // 浮く高さ
    private const float FLOAT_WIDTH = 0.2f; // 浮く横幅
    private const float MOVE_SPEED = 1.5f; // 移動速度
    private const float HORIZONTAL_SPEED_FACTOR = 0.7f;


    // 現在地から指定地点への移動
    private const float PARABOLA_HEIGHT_FACTOR = 4.0f; // 放物線の高さを計算するための係数
    private const float MOVE_TIME = 3.0f; // 移動時間
    private const float MOVE_FLOAT_HEIGHT = 1.0f; // 放物線の高さ

    private bool isIdleMove; // 動きをIdleにする場合true


    private Vector3 startPosition; // 初期位置

    void Start()
    {
        boss2Transform = GetComponent<Transform>();
        isIdleMove = true;
    }

    void Update()
    {
        if (isIdleMove == true)
        {
            boss2Transform.position = GetIdleMovePosition();
        }
    }

    public void Init(Vector3 position)
    {
        startPosition = position;
    }

    public Vector3 GetIdleMovePosition()
    {
        Vector3 ret;
        // 上下の揺れ
        float y = Mathf.Sin(Time.time * MOVE_SPEED) * FLOAT_HEIGHT;
        float x = Mathf.Sin(Time.time * MOVE_SPEED * HORIZONTAL_SPEED_FACTOR) * FLOAT_WIDTH;
        ret = startPosition + new Vector3(x, y, 0.0f);
        return ret;
    }

    /// <summary>
    /// 放物線上に移動する
    /// </summary>
    /// <param name="targetPosition">移動後の位置</param>
    /// <param name="startPosition">開始の位置</param>
    public void Move1(Vector3 targetPosition, Vector3 startPosition)
    {
        StartCoroutine(Move1Coroutine(targetPosition, startPosition, false));
    }

    /// <summary>
    /// 指定箇所まで二段階で移動する
    /// </summary>
    /// <param name="targetPosition">移動後の位置</param>
    /// <param name="startPosition">開始の位置</param>
    public void Move2(Vector3 targetPosition, Vector3 startPosition)
    {
        StartCoroutine(Move2Coroutine(targetPosition, startPosition, false));
    }


    /// <summary>
    /// 放物線上に移動する
    /// </summary>
    /// <param name="targetPosition">移動先の座標</param>
    /// <param name="startPosition">開始位置</param>
    /// <param name="isUpwardConvex">上に凸の放物線ならtrue</param>
    private IEnumerator Move1Coroutine(Vector3 targetPosition, Vector3 startPosition, bool isUpwardConvex)
    {
        isIdleMove = false;
        float afterImageTimer = 0.0f;
        float direction = 0.0f;
        if (isUpwardConvex == true)
        {
            direction = 1.0f;
        }
        else
        {
            direction = -1.0f;
        }
        float t = 0;
        while (t < 1.0f)
        {
            afterImageTimer += Time.deltaTime;
            float speedMultiplier = 1.0f + 2.0f * Mathf.Sin(t * Mathf.PI); // 現在の進行度空速度倍率を計算
            t += (Time.deltaTime / MOVE_TIME) * speedMultiplier;
            t = Mathf.Clamp01(t);
            Vector3 position = Vector3.Lerp(startPosition, targetPosition, t); // 視点から終点までの直線移動
            float height = PARABOLA_HEIGHT_FACTOR * MOVE_FLOAT_HEIGHT * t * (1.0f - t);
            position.y += direction * height;
            boss2Transform.position = position;

            // 残像生成
            if (afterImageTimer >= afterImageInterval)
            {
                afterImageTimer = 0.0f;
                CreateAfterImage();
            }

            yield return null;
        }
        boss2Transform.position = targetPosition;
        Init(targetPosition);
        isIdleMove = true;
    }

    private IEnumerator Move2Coroutine(Vector3 targetPosition, Vector3 startPosition, bool isUpwardConvex)
    {
        Vector3 midPos = (targetPosition + startPosition) / 2.0f;

        yield return StartCoroutine(Move1Coroutine(midPos, startPosition, true));
        yield return StartCoroutine(Move1Coroutine(targetPosition, midPos, false));
    }

    /// <summary>
    /// 移動処理がIdleか否かを返す
    /// </summary>
    /// <returns>Idleならtrue</returns>
    public bool IsGetIdleMove()
    {
        return isIdleMove;
    }
    
    /// <summary>
    /// 残像生成
    /// </summary>
    private void CreateAfterImage()
    {
        SpriteRenderer original = GetComponent<SpriteRenderer>();
        GameObject obj = Instantiate(afterImagePrefab);
        obj.GetComponent<Boss2FadeImage>().Init(original);
    }
}
