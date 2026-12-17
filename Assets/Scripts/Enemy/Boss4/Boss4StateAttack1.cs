using UnityEngine;

public class Boss4StateAttack1 : IBoss4State
{
    private Boss4 boss4;
    public BOSS_4_STATE state => BOSS_4_STATE.B_4_STATE_ATTACK1;

    private Boss4BossManager bossManager;

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss4</param>
    public Boss4StateAttack1(Boss4 e)
    {
        boss4 = e;
        bossManager = boss4.GetComponentInChildren<Boss4BossManager>();
    }

    public void Entry()
    {
        bossManager.CreateBoss();
    }

    public void Update()
    {
        boss4.Move();
    }

    public void Exit()
    {
    }
}
