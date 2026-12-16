using UnityEngine;

public class Boss4P2StateAttack1 : IBoss4P2State
{
    private Boss4P2 boss4P2;
    public BOSS_4P2_STATE state => BOSS_4P2_STATE.B_4P2_STATE_ATTACK1;
    private CharaSetAttackTurn attackTurn; // ターン管理
    private B4P2IceManager manager;

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss4P2</param>
    public Boss4P2StateAttack1(Boss4P2 e)
    {
        boss4P2 = e;
        attackTurn = boss4P2.GetComponent<CharaSetAttackTurn>();
        manager = boss4P2.GetComponentInChildren<B4P2IceManager>();
    }

    public void Entry()
    {
        Debug.Log("ボス4攻撃開始");
        manager.CreateIceUnderPlayer();
    }

    public void Update()
    {
        boss4P2.Move();
    }

    public void Exit()
    {
    }
}
