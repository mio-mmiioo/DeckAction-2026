using UnityEngine;

public class Boss2StateAttack2 : IBoss2State
{
    private Boss2 boss2;
    public BOSS_2_STATE state => BOSS_2_STATE.B_2_STATE_ATTACK_2;

    private GameObject boss2Attack;
    private const float CHANGE_TIME = 2.0f;
    private float timer;

    public Boss2StateAttack2(Boss2 e)
    {
        boss2 = e;
        boss2Attack = GameObject.Find("Boss2Attack");
        timer = CHANGE_TIME;
    }

    public void Entry()
    {
        boss2Attack.GetComponent<FireBallManager>().CreateFireBall1();
        timer = CHANGE_TIME;
    }

    public void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0.0f)
        {
            boss2.Move();
        }
    }

    public void Exit()
    {
    }
}
