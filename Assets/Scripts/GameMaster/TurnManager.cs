using UnityEngine;
using UnityEngine.InputSystem;

public class TurnManager : MonoBehaviour
{
    // ターンの種類
    public enum TURN_TYPE
    {
        ENEMY_TURN,
        PLAYER_TURN,
        MAX_TURN_TYPE
    }

    [SerializeField] private float playerTurnTime = 20.0f;
    [SerializeField] private float enemyTurnTime = 20.0f;

    private GameManager gameManager;
    private float turnTimer = 0.0f;

    private TurnDisplay turnDisplay;
    private TURN_TYPE currentTurn; // 現在のターン
    private TURN_TYPE prevTurn; // 前回のターン

    private const string PLAYER_TURN_MESSAGE = "PLAYER TURN"; // プレイヤーターン時に表示するメッセージ
    private const string ENEMY_TURN_MESSAGE = "ENEMY TURN"; // エネミーターン時に表示するメッセージ

    void Start()
    {
        gameManager = GetComponent<GameManager>();
        turnDisplay = GetComponent<TurnDisplay>();
    }

    /// <summary>
    /// 初期化
    /// </summary>
    public void Init()
    {
        Debug.Log("最初のプレイヤーターン呼び出し");
        // 最初はプレイヤーターンに設定する
        currentTurn = TURN_TYPE.PLAYER_TURN;
        turnDisplay.SetTurnText(PLAYER_TURN_MESSAGE);
        turnDisplay.ShowPlayerTurn(PLAYER_TURN_MESSAGE);
        turnTimer = playerTurnTime;

        prevTurn = currentTurn;
    }

    /// <summary>
    /// 更新処理
    /// </summary>
    public void TurnUpdate()
    {
        // 現在のターンをセット( キー入力 )
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            currentTurn = TURN_TYPE.PLAYER_TURN;
        }
        else if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            currentTurn = TURN_TYPE.ENEMY_TURN;
        }

        if (turnTimer > 0.0f)
        {
            turnTimer -= Time.deltaTime;
        }

        // 時間経過した場合
        if (turnTimer <= 0.0f)
        {
            // どのキャラも攻撃をしている最中でない場合
            if (gameManager.GetIsCharaAttacking() == false)
            {
                if (currentTurn == TURN_TYPE.ENEMY_TURN)
                {
                    currentTurn = TURN_TYPE.PLAYER_TURN;
                }
                else if (currentTurn == TURN_TYPE.PLAYER_TURN)
                {
                    currentTurn = TURN_TYPE.ENEMY_TURN;
                }
            }
        }

        turnDisplay.SetTurnTimer(turnTimer); // 秒数の表示

        // ターンが切り替わった演出
        if (IsChangeTurn() == true)
        {
            if (currentTurn == TURN_TYPE.PLAYER_TURN)
            {
                Debug.Log("プレイヤーターン開始");
                turnDisplay.SetTurnText(PLAYER_TURN_MESSAGE);
                turnDisplay.ShowPlayerTurn(PLAYER_TURN_MESSAGE);
                turnTimer = playerTurnTime;
            }
            else if (currentTurn == TURN_TYPE.ENEMY_TURN)
            {
                Debug.Log("エネミーターン開始");
                turnDisplay.SetTurnText(ENEMY_TURN_MESSAGE);
                turnDisplay.ShowEnemyTurn(ENEMY_TURN_MESSAGE);
                turnTimer = enemyTurnTime;
            }
        }

        prevTurn = currentTurn;
    }

    /// <summary>
    /// 現在のターンを取得する
    /// </summary>
    /// <returns>現在のターン</returns>
    public TURN_TYPE GetCurrentTurn()
    {
        return currentTurn;
    }

    ///// <summary>
    ///// プレイヤーターンにセットする( エネミーターン終了 )
    ///// </summary>
    //public void SetPlayerTurn()
    //{
    //    currentTurn = TURN_TYPE.PLAYER_TURN;
    //}

    ///// <summary>
    ///// エネミーターンにセットする( プレイヤーターン終了 )
    ///// </summary>
    //public void SetEnemyTurn()
    //{
    //    currentTurn = TURN_TYPE.ENEMY_TURN;
    //}

    /// <summary>
    /// ターンが切り替わった瞬間を返す
    /// </summary>
    /// <returns>切り替わった瞬間ならtrue</returns>
    public bool IsChangeTurn()
    {
        bool ret = false;
        if (currentTurn != prevTurn)
        {
            ret = true;
        }
        return ret;
    }

    /// <summary>
    /// 各ターンの残りの秒数を取得する
    /// </summary>
    /// <returns>秒数</returns>
    public float GetTimer()
    {
        return turnTimer;
    }
}
