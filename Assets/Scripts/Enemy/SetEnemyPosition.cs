using UnityEngine;

public class SetEnemyPosition : MonoBehaviour
{
    [SerializeField]private Vector3 playerTurnPosition;

    private float enemyOffsetY;

    private bool isTurnStart;

    private GameObject boss;
    private TurnManager turnManager;

    void Start()
    {
        playerTurnPosition = new Vector3(4.55f, -0.39f, 0);
        enemyOffsetY = 10.0f;
        isTurnStart = false;
        turnManager = FindAnyObjectByType<TurnManager>();
    }

    
    void Update()
    {
        if(!boss)
        {
            boss = FindAnyObjectByType<WaveManager>().GetWaveBoss();
        }
        else
        {
            if (turnManager.GetCurrentTurn()==TurnManager.TURN_TYPE.ENEMY_TURN && isTurnStart)
            {
                boss.transform.position = new Vector3(playerTurnPosition.x, playerTurnPosition.y + enemyOffsetY, 0);
                isTurnStart = false;
            }
            else if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN && !isTurnStart)
            {
                boss.transform.position = playerTurnPosition;
                isTurnStart = true;
            }
        }

        
    }
}
