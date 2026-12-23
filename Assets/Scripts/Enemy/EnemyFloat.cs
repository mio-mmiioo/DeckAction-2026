using UnityEngine;
using System.Collections;

public class EnemyFloat : MonoBehaviour
{
    [Header("残像関連")]
    [Tooltip("FadeImageを設定してください")]
    [SerializeField] private GameObject afterImagePrefab;

    [Tooltip("次の残像を生成するまでの時間を指定してください")]
    [SerializeField] private float afterImageInterval = 0.05f;

    private Transform enemyTransform;

    [Header("通常時の浮遊の設定")]

    [Tooltip("変化する高さ")]
    [SerializeField] private float floatHeight = 0.3f;

    [Tooltip("変化する横幅")]
    [SerializeField] private float floatWidth = 0.2f;

    [Tooltip("移動速度")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float horizontalSpeedFactor = 0.7f;

    [Header("放物線移動の設定")]

    [Tooltip("移動時間")]
    [SerializeField] private float moveTime = 3.0f;

    [Tooltip("放物線の高さ")]
    [SerializeField] private float moveFloatHeight = 1.0f;

    private const float PARABOLA_HEIGHT_FACTOR = 4.0f; // 放物線の高さを計算するための係数


    private bool isIdleMove; // 動きをIdleにする場合true


    private CharaSetAttackTurn attackTurn;
    private Vector3 startPosition; // 初期位置

    void Awake()
    {
        enemyTransform = GetComponent<Transform>();
        attackTurn = GetComponent<CharaSetAttackTurn>();
        isIdleMove = true;
    }

    void Update()
    {
        if (isIdleMove == true && attackTurn.GetIsAttackTurn() == true)
        {
            enemyTransform.position = GetIdleMovePosition();
        }
    }

    public void SetStartPosition(Vector3 position)
    {
        startPosition = position;
    }

    public Vector3 GetIdleMovePosition()
    {
        Vector3 ret;
        // 上下の揺れ
        float y = Mathf.Sin(Time.time * moveSpeed) * floatHeight;
        float x = Mathf.Sin(Time.time * moveSpeed * horizontalSpeedFactor) * floatWidth;
        ret = startPosition + new Vector3(x, y, 0.0f);
        return ret;
    }

    /// <summary>
    /// 放物線上に移動する( 上に凸 )
    /// </summary>
    /// <param name="targetPosition">移動後の位置</param>
    /// <param name="startPosition">開始の位置</param>
    public void Move1(Vector3 targetPosition, Vector3 startPosition)
    {
        StartCoroutine(Move1Coroutine(targetPosition, startPosition, true));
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
    /// 放物線上に移動する( 下に凸 )
    /// </summary>
    /// <param name="targetPosition">移動後の位置</param>
    /// <param name="startPosition">開始の位置</param>
    public void Move3(Vector3 targetPosition, Vector3 startPosition)
    {
        StartCoroutine(Move1Coroutine(targetPosition, startPosition, false));
    }


    /// <summary>
    /// 放物線上に移動する
    /// </summary>
    /// <param name="targetPosition">移動先の座標</param>
    /// <param name="startPosition">開始位置</param>
    /// <param name="isUpwardConvex">上に凸の放物線ならtrue</param>
    public IEnumerator Move1Coroutine(Vector3 targetPosition, Vector3 startPosition, bool isUpwardConvex)
    {
        isIdleMove = false;
        float afterImageTimer = 0.0f;
        
        // 放物線の凸の方向を確認する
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
            t += (Time.deltaTime / moveTime) * speedMultiplier;
            t = Mathf.Clamp01(t);
            Vector3 position = Vector3.Lerp(startPosition, targetPosition, t); // 視点から終点までの直線移動
            float height = PARABOLA_HEIGHT_FACTOR * moveFloatHeight * t * (1.0f - t);
            position.y += direction * height;
            enemyTransform.position = position;

            // 残像生成
            if (afterImageTimer >= afterImageInterval)
            {
                afterImageTimer = 0.0f;
                CreateAfterImage();
            }

            yield return null;
        }
        enemyTransform.position = targetPosition;
        SetStartPosition(targetPosition);
        isIdleMove = true;
    }

    public IEnumerator Move2Coroutine(Vector3 targetPosition, Vector3 startPosition, bool isUpwardConvex)
    {
        Vector3 midPos = (targetPosition + startPosition) / 2.0f;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sortingOrder = 1;
        yield return StartCoroutine(Move1Coroutine(midPos, startPosition, true));
        sr.sortingOrder = -1;
        yield return StartCoroutine(Move1Coroutine(targetPosition, midPos, false));
    }

    /// <summary>
    /// 移動処理がIdleか否かを返す
    /// </summary>
    /// <returns>Idleならtrue</returns>
    public bool GetIsIdleMove()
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
        obj.GetComponent<FadeImage>().Init(original);
    }
}
