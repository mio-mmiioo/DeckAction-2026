using UnityEngine;

public class EnemyBFloat : MonoBehaviour
{
    [Header("通常時の浮遊の設定")]

    [Tooltip("変化する高さ")]
    [SerializeField] private float floatHeight = 0.3f;

    [Tooltip("変化する横幅")]
    [SerializeField] private float floatWidth = 0.2f;

    [Tooltip("移動速度")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float horizontalSpeedFactor = 0.7f;

    private Transform enemyTransform;
    private Vector3 startPosition;
    bool isIdle = true;

    void Start()
    {
        enemyTransform = GetComponent<Transform>();
    }

    void Update()
    {
        if (isIdle == true)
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
}
