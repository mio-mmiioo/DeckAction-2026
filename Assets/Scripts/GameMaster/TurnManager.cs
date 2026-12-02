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

    private bool isClicked;

    void Awake()
    {
        gameManager = GetComponent<GameManager>();
        turnDisplay = GetComponent<TurnDisplay>();
    }

    /// <summary>
    /// 初期化
    /// </summary>
    public void Init()
    {
        currentTurn = TURN_TYPE.ENEMY_TURN;
        //turnDisplay.SetTurnText(ENEMY_TURN_MESSAGE);
        turnDisplay.ShowPlayerTurn(ENEMY_TURN_MESSAGE);
        turnTimer = playerTurnTime;

        prevTurn = currentTurn;
        isClicked = false;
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

        // エネミーターン時はタイマーを動かす
        if (currentTurn == TURN_TYPE.ENEMY_TURN)
        {
            if (turnTimer > 0.0f)
            {
                turnTimer -= Time.deltaTime;
            }
            turnDisplay.SetTurnTimer(turnTimer); // 秒数をセット
        }


        // どのキャラも攻撃をしている最中でない場合
        if (gameManager.GetIsCharaAttacking() == false)
        {
            // 時間経過した場合
            if (turnTimer <= 0.0f)
            {
                if (currentTurn == TURN_TYPE.ENEMY_TURN)
                {
                    currentTurn = TURN_TYPE.PLAYER_TURN;
                }
            }

            if (currentTurn == TURN_TYPE.PLAYER_TURN)
            {
                if (isClicked == true&&gameManager.GetIsCharaAttacking()==false)
                {
                    isClicked = false;
                    currentTurn = TURN_TYPE.ENEMY_TURN;
                }
            }
        }

        // ターンが切り替わった演出
        if (IsChangeTurn() == true)
        {
            if (currentTurn == TURN_TYPE.PLAYER_TURN)
            {
                turnDisplay.SetHideTurnTimer();
                Debug.Log("プレイヤーターン開始");
                //turnDisplay.SetTurnText(PLAYER_TURN_MESSAGE);
                turnDisplay.ShowPlayerTurn(PLAYER_TURN_MESSAGE);
                turnTimer = playerTurnTime;
            }
            else if (currentTurn == TURN_TYPE.ENEMY_TURN)
            {
                Debug.Log("エネミーターン開始");
                //turnDisplay.SetTurnText(ENEMY_TURN_MESSAGE);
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

    public void OnAttackButtonClicked()
    {
        Debug.Log("攻撃ボタンが押されました");
        isClicked = true;
    }
}
