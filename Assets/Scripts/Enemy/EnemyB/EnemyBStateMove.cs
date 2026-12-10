using Unity.Mathematics;
using UnityEngine;

public class EnemyBStateMove : IEnemyBState
{
    private EnemyB enemyB;
    public ENEMY_B_STATE state => ENEMY_B_STATE.E_B_STATE_MOVE;

    private CharaSetAttackTurn attackTurn; // ターン管理
    private EnemyBFloat enemyBFloat;

    public EnemyBStateMove(EnemyB e)
    {
        enemyB = e;
        attackTurn = e.GetComponent<CharaSetAttackTurn>();
        enemyBFloat = e.GetComponent<EnemyBFloat>();
    }

    public void Entry()
    {
        enemyBFloat.SetStartPosition(enemyB.transform.position);
    }

    public void Update()
    {
        if (attackTurn.GetIsAttackTurn() == true)
        {
            enemyB.Attack1();
        }
    }

    public void Exit()
    {

    }
}
