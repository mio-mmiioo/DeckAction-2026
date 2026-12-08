using System.Collections;
using Unity.Hierarchy;
using UnityEngine;

public class Sword : MonoBehaviour
{
    [Tooltip("剣の移動速度を設定してください")]
    [SerializeField] private float moveSpeed = 5.0f; // 剣の移動速度

    [Tooltip("剣の回転速度を設定してください")]
    [SerializeField] private float rotateSpeed = 0.2f;

    [Tooltip("剣を飛ばす前の最少の回転量を設定してください")]
    [SerializeField] private float rotateCount = 1.5f;

    [Tooltip("剣を飛ばす前に止める時間")]
    [SerializeField] private float waitTime = 0.5f;

    [Tooltip("剣を回転させる時間")]
    [SerializeField] private float rotateTime = 0.5f;

    private SwordManager swordManager;

    private Vector2 direction; // 剣を飛ばす方向
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private bool isRotate; // 回転しているならtrue
    private bool isLaunch; // 発射したならtrue

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        isRotate = false;
        isLaunch = false;
    }
    private void Update()
    {
        if (isRotate == true)
        {
            rotateTime -= Time.deltaTime;
            transform.Rotate(0.0f, 0.0f, rotateSpeed * Time.deltaTime);
        }
        // カメラに映らなくなった場合
        if (sr.isVisible == false)
        {
            if (swordManager != null)
            {
                swordManager.RemoveSword(gameObject);
            }
            Destroy(gameObject);
        }
    }

    public void SetManager(SwordManager manager)
    {
        swordManager = manager;
    }

    public void SetStartRotation()
    {
        isRotate = true;
    }

    private IEnumerator RotateToTarget(Vector3 targetPosition)
    {
        isRotate = false; //二重回転防止

        direction = (targetPosition - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90.0f; // 剣の向きを進行方向に合わせる

        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
            yield return null;
        }
        transform.rotation = targetRotation;

        yield return new WaitForSeconds(waitTime);
        rb.linearVelocity = direction * moveSpeed;
    }

    /// <summary>
    /// 剣を飛ばす
    /// </summary>
    /// <param name="targetPosition">飛ばす方向</param>
    public void LaunchSword(Vector3 targetPosition)
    {
        isLaunch = true;
        StartCoroutine(RotateToTarget(targetPosition));
    }

    /// <summary>
    /// 剣を発射してよいか確認する
    /// </summary>
    /// <returns>発射可能ならtrue</returns>
    public bool GetCanLaunchSword()
    {
        if(rotateTime < 0.0f && isLaunch == false)
        {
            return true;
        }
        return false;
    }
}
