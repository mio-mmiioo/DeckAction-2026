using Unity.Mathematics;
using UnityEngine;

public class EnemyBStateMove : IEnemyBState
{
    private EnemyB enemyB;
    public ENEMY_B_STATE state => ENEMY_B_STATE.E_B_STATE_MOVE;

    private CharaSetAttackTurn attackTurn; // ターン管理
    private EnemyFloat enemyFloat;

    public EnemyBStateMove(EnemyB e)
    {
        enemyB = e;
        attackTurn = e.GetComponent<CharaSetAttackTurn>();
        enemyFloat = e.GetComponent<EnemyFloat>();
    }

    public void Entry()
    {
        enemyFloat.SetStartPosition(enemyB.transform.position);
    }

    public void Update()
    {
        //if (attackTurn.GetIsAttackTurn() == true)
        //{
        //    enemyB.Attack1();
        //}
    }

    public void Exit()
    {

    }
}
