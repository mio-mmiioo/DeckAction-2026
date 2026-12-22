using System.Threading;
using UnityEngine;

public class Boss4P2StateAttack3 : IBoss4P2State
{
    private Boss4P2 boss4P2;
    public BOSS_4P2_STATE state => BOSS_4P2_STATE.B_4P2_STATE_ATTACK3;
    private B4P2WaterManager manager;

    private const float CHANGE_TIME = 1.0f;
    private float timer;

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss4P2</param>
    public Boss4P2StateAttack3(Boss4P2 e)
    {
        boss4P2 = e;
        manager = boss4P2.GetComponentInChildren<B4P2WaterManager>();
    }

    public void Entry()
    {
        manager.CreateWaterUnderPlayer();
        timer = CHANGE_TIME;
    }

    public void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0.0f)
        {
            boss4P2.Move();
        }
    }

    public void Exit()
    {
    }
}
