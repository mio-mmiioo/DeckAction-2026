using UnityEngine;

public class FireBallOrbit : MonoBehaviour
{
    [Tooltip("敵と火の玉の距離")]
    [SerializeField] private float radius = 2.0f;

    [Tooltip("回転速度")]
    [SerializeField] private float rotateSpeed = 180.0f;

    [Tooltip("公転するときのyの変化量")]
    [SerializeField] private float scaleY = 0.2f;

    private Transform enemyTransform;
    private FireBallManager fireManager;
    private SpriteRenderer sr;
    private SpriteRenderer parentSr;

    private float angle; // 角度

    public void Init()
    {
        sr = GetComponent<SpriteRenderer>();
        enemyTransform = fireManager.transform.parent.transform;
        parentSr = fireManager.GetComponentInParent<SpriteRenderer>();
    }

    // 敵の周りで回転させる
    public void Orbit()
    {
        angle += rotateSpeed * Time.deltaTime;
        float radian = angle * Mathf.Deg2Rad;
        // 円運動する位置を計算
        float x = Mathf.Cos(radian) * radius;
        float y = Mathf.Sin(radian) * radius * scaleY;

        // yの位置によって、敵の前に描画するか否かを指定する
        if (y > 0.0f)
        {
            sr.sortingOrder = parentSr.sortingOrder - 1;
        }
        else
        {
            sr.sortingOrder = parentSr.sortingOrder + 1;
        }

        transform.position = enemyTransform.position + new Vector3(x, y, 0.0f);
    }

    public void SetAngle(float a)
    {
        angle = a;
    }

    public void SetManager(FireBallManager manager)
    {
        fireManager = manager;
    }
}
