using UnityEngine;

public class Boss4P2StateAttack1 : IBoss4P2State
{
    private Boss4P2 boss4P2;
    public BOSS_4P2_STATE state => BOSS_4P2_STATE.B_4P2_STATE_ATTACK1;
    private CharaSetAttackTurn attackTurn; // ターン管理

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss4P2</param>
    public Boss4P2StateAttack1(Boss4P2 e)
    {
        boss4P2 = e;
        attackTurn = e.GetComponent<CharaSetAttackTurn>();
    }

    public void Entry()
    {
        Debug.Log("ボス4第二形態の移動処理開始");
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
