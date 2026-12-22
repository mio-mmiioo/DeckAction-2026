using UnityEngine;
using UnityEngine.InputSystem;

public class Boss4P2StateAttack4 : IBoss4P2State
{
    private Boss4P2 boss4P2;
    public BOSS_4P2_STATE state => BOSS_4P2_STATE.B_4P2_STATE_ATTACK4;

    private B4P2FlowerManager manager;

    private const float CHANGE_TIME = 1.0f;
    private float timer;

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss4P2</param>
    public Boss4P2StateAttack4(Boss4P2 e)
    {
        boss4P2 = e;
        manager = boss4P2.GetComponentInChildren<B4P2FlowerManager>();
    }

    public void Entry()
    {
        manager.CreateFlower();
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
