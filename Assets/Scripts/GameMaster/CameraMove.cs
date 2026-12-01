using System.Collections;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Tooltip("エネミーターン時に上昇させる高さを設定してください")]
    [SerializeField] private float enemyTurnHeight = 3.0f;

    [Tooltip("カメラの移動速度を設定してください")]
    [SerializeField] private float moveSpeed = 2.0f;

    [Tooltip("プレイヤーのCharaSetAttackTurnを設定してください")]
    [SerializeField] private CharaSetAttackTurn playerAttackTurn;

    [SerializeField] private float playerSize = 6.0f;
    [SerializeField] private float enemySize = 4.3f;
    [SerializeField] private float zoomDuration = 0.5f;

    private Camera targetCamera;
    private Vector3 defaultPosition; // カメラの初期位置
    private Vector3 targetPosition; // 移動先の位置

    private Coroutine zoomCoroutine;

    void Start()
    {
        targetCamera = GetComponent<Camera>();
        defaultPosition = transform.position;
        targetPosition = defaultPosition;
    }

    void Update()
    {
        // 各ターンに合わせて目的地を設定
        if (playerAttackTurn.GetIsAttackTurn() == true)
        {
            //targetPosition = defaultPosition;
            ChangeCameraSize(playerSize);
        }
        else
        {
            //targetPosition = defaultPosition + new Vector3(0.0f, enemyTurnHeight, 0);
            ChangeCameraSize(enemySize);
        }

        //transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// エネミーターン時のカメラに設定する
    /// </summary>
    public void SetEnemyTurnCamera()
    {

    }

    /// <summary>
    /// プレイヤーターン時のカメラに設定する
    /// </summary>
    public void SetPlayerTurnCamera()
    {

    }

    public void ChangeCameraSize(float targetSize)
    {
        if (zoomCoroutine != null)
        {
            StopCoroutine(zoomCoroutine);
        }

        zoomCoroutine = StartCoroutine(ZoomCamera(targetSize));
    }

    private IEnumerator ZoomCamera(float targetSize)
    {
        float startSize = targetCamera.orthographicSize;
        float timer = zoomDuration;

        while(timer > 0.0f)
        {
            timer -= Time.deltaTime;
            float t = 1 - (timer / zoomDuration);
            t = Mathf.SmoothStep(0.0f, 1.0f, t);

            targetCamera.orthographicSize = Mathf.Lerp(startSize, targetSize, t);

            yield return null;
        }

        targetCamera.orthographicSize = targetSize;
        zoomCoroutine = null;
    }
}
