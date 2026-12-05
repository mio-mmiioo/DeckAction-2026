using System.Collections;
using UnityEngine;

public class Boss2Float : MonoBehaviour
{
    private Transform boss2Transform;
    private const float FLOAT_HEIGHT = 0.3f; // 浮く高さ
    private const float FLOAT_WIDTH = 0.2f; // 浮く横幅
    private const float MOVE_SPEED = 1.5f; // 移動速度
    private const float HORIZONTAL_SPEED_FACTOR = 0.7f;


    // 現在地から指定地点への移動
    private const float PARABOLA_HEIGHT_FACTOR = 4.0f; // 放物線の高さを計算するための係数
    private const float MOVE_TIME = 5.0f; // 移動時間
    private const float MOVE_FLOAT_HEIGHT = 1.0f;


    private Vector3 startPosition; // 初期位置

    void Start()
    {
        boss2Transform = GetComponent<Transform>();
    }

    public void Init(Vector3 position)
    {
        startPosition = position;
    }

    public Vector3 GetMovePosition()
    {
        Vector3 ret;
        // 上下の揺れ
        float y = Mathf.Sin(Time.time * MOVE_SPEED) * FLOAT_HEIGHT;
        float x = Mathf.Sin(Time.time * MOVE_SPEED * HORIZONTAL_SPEED_FACTOR) * FLOAT_WIDTH;
        ret = startPosition + new Vector3(x, y, 0.0f);
        return ret;
    }

    public void Move(Vector3 targetPosition, Vector3 startPosition)
    {
        StartCoroutine(Move1Coroutine(targetPosition, startPosition));
    }

    private IEnumerator Move1Coroutine(Vector3 targetPosition, Vector3 startPosition)
    {
        float t = 0;
        while (t < 1.0f)
        {
            float speedMultiplier = 1.0f + 2.0f * Mathf.Sin(t * Mathf.PI); // 現在の進行度空速度倍率を計算
            t += (Time.deltaTime / MOVE_TIME) * speedMultiplier;
            t = Mathf.Clamp01(t);
            Vector3 position = Vector3.Lerp(startPosition, targetPosition, t); // 視点から終点までの直線移動
            float height = PARABOLA_HEIGHT_FACTOR * MOVE_FLOAT_HEIGHT * t * (1.0f - t);
            position.y -= height;
            boss2Transform.position = position;
            yield return null;
        }
        boss2Transform.position = targetPosition;
    }
}
