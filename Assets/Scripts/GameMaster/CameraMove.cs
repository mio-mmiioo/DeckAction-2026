using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMove : MonoBehaviour
{
    [Tooltip("エネミーターン時に上昇させる高さを設定してください")]
    [SerializeField] private float enemyTurnHeight = 3.0f;

    [Tooltip("カメラの移動速度を設定してください")]
    [SerializeField] private float moveSpeed = 2.0f;

    [Tooltip("プレイヤーのCharaSetAttackTurnを設定してください")]
    [SerializeField] private CharaSetAttackTurn playerAttackTurn;

    [Tooltip("プレイヤーターン時のカメラのサイズを設定してください")]
    [SerializeField] private float playerSize = 6.0f;

    [Tooltip("エネミーターン時のカメラのサイズを設定してください")]
    [SerializeField] private float enemySize = 4.3f;

    [Tooltip("カメラ拡縮にかける時間")]
    [SerializeField] private float zoomDurationTime = 0.5f;

    [Tooltip("EKeyとPKeyで各ターンの画面サイズに切り替える場合はtrueにしてください")]
    [SerializeField] private bool isUseKey = false;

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
        if (isUseKey == false)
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
        }
        else
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                ChangeCameraSize(enemySize);
            }
            else if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                ChangeCameraSize(playerSize);
            }
        }

        //transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// カメラの描画サイズを変更する
    /// </summary>
    /// <param name="targetSize">変更後のサイズ</param>
    public void ChangeCameraSize(float targetSize)
    {
        if (zoomCoroutine != null)
        {
            StopCoroutine(zoomCoroutine);
        }

        zoomCoroutine = StartCoroutine(ZoomCamera(targetSize));
    }

    /// <summary>
    /// カメラの画面を映すサイズを変更する
    /// </summary>
    /// <param name="targetSize">描画サイズ</param>
    private IEnumerator ZoomCamera(float targetSize)
    {
        float startSize = targetCamera.orthographicSize;
        float timer = zoomDurationTime;

        while(timer > 0.0f)
        {
            timer -= Time.deltaTime;
            float t = 1 - (timer / zoomDurationTime);
            t = Mathf.SmoothStep(0.0f, 1.0f, t);

            targetCamera.orthographicSize = Mathf.Lerp(startSize, targetSize, t);

            yield return null;
        }

        targetCamera.orthographicSize = targetSize;
        zoomCoroutine = null;
    }
}
