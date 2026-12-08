using UnityEngine;

public class Boss2StateAttack6 : IBoss2State
{
    private Boss2 boss2;
    public BOSS_2_STATE state => BOSS_2_STATE.B_2_STATE_ATTACK_6;

    private GameObject boss2Attack;

    public Boss2StateAttack6(Boss2 e)
    {
        boss2 = e;
        boss2Attack = GameObject.Find("Boss2Attack");
    }

    public void Entry()
    {
        boss2Attack.GetComponent<FireBallManager>().CreateFireBall2();
    }

    public void Update()
    {
        boss2.Move();
    }

    public void Exit()
    {
    }
}
