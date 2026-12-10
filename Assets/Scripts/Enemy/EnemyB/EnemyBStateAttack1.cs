using UnityEngine;

public class EnemyBStateAttack1 : IEnemyBState
{
    private EnemyB enemyB;
    public ENEMY_B_STATE state => ENEMY_B_STATE.E_B_STATE_ATTACK1;

    private GameObject enemyBAttack;
    private EnemyBFloat enemyBFloat;
    private const float CHANGE_TIME = 2.0f;
    private float timer;

    public EnemyBStateAttack1(EnemyB e)
    {
        enemyB = e;
        enemyBAttack = GameObject.Find("EnemyBAttack");
        enemyBFloat = e.GetComponent<EnemyBFloat>();
        timer = CHANGE_TIME;
    }

    public void Entry()
    {
        enemyBFloat.SetStartPosition(enemyB.transform.position);
        enemyBAttack.GetComponent<MagicBulletManager>().CreateMagicBullet1();
        timer = CHANGE_TIME;
    }

    public void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0.0f)
        {
            enemyB.Move();
        }
    }

    public void Exit()
    {
    }
}
