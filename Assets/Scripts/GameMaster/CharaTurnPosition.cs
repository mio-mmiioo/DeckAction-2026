using UnityEngine;

/// <summary>
/// ターン開始時に位置をセットする
/// </summary>
public class CharaTurnPosition : MonoBehaviour
{
    [Tooltip("プレイヤーターン時の座標")]
    [SerializeField] private Vector3 playerTurnPosition = new Vector3(0.0f, 0.0f, 0.0f);

    [Tooltip("エネミーターン時の座標")]
    [SerializeField] private Vector3 enemyTurnPosition = new Vector3(0.0f, 0.0f, 0.0f);

    private CharaSetAttackTurn attackTurn;
    private string tagName;

    void Awake()
    {
        attackTurn = GetComponent<CharaSetAttackTurn>();
        tagName = gameObject.tag;
    }

    void Update()
    {
        if (attackTurn.GetIsChangeTurn() == true)
        {
            if (tagName == "Player")
            {
                Player();
            }
            else if (tagName == "Enemy" || tagName == "Boss")
            {
                Enemy();
            }
        }
    }

    /// <summary>
    /// ボスや敵の対応
    /// </summary>
    private void Enemy()
    {
        // プレイヤーターンに切り替わっていた場合
        if (attackTurn.GetIsAttackTurn() == false)
        {
            enemyTurnPosition = transform.position;
            transform.position = playerTurnPosition;
        }
        // エネミーターンに切り替わっていた場合
        else
        {
            transform.position = enemyTurnPosition;
        }
    }

    private void Player()
    {
        // エネミータンに切り替わっていた場合
        if (attackTurn.GetIsAttackTurn() == false)
        {
            
        }
        // プレイヤーターンに切り替わっていた場合
        else
        {

        }
    }

    public void SetPlayerTurnPosition(Vector3 position)
    {
        playerTurnPosition = position;
    }

    public void SetEnemyTurnPosition(Vector3 position)
    {
        enemyTurnPosition = position;
    }

    public Vector3 GetPlayerTurnPosition()
    {
        return playerTurnPosition;
    }

    public Vector3 GetEnemyTurnPosition()
    {
        return enemyTurnPosition;
    }
}
