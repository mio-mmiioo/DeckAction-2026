using UnityEngine;

public class EnemyBStateAttack1 : IEnemyBState
{
    private EnemyB enemyB;
    public ENEMY_B_STATE state => ENEMY_B_STATE.E_B_STATE_ATTACK1;

    private GameObject enemyBAttack;
    private EnemyFloat enemyFloat;
    private const float INTERVAL_TIME = 3.0f; // 次の攻撃を出現させるまでの時間
    private Vector3 createOffset = new Vector3(0.0f, 0.0f, 0.0f);
    private float timer;

    public EnemyBStateAttack1(EnemyB e)
    {
        enemyB = e;
        enemyBAttack = GameObject.Find("EnemyBAttack");
        enemyFloat = e.GetComponent<EnemyFloat>();
    }

    public void Entry()
    {
        timer = INTERVAL_TIME;
    }

    public void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0.0f)
        {
            Attack();
        }
    }

    public void Exit()
    {
    }

    private void Attack()
    {
        //enemyFloat.SetStartPosition(enemyB.transform.position);
        enemyBAttack.GetComponent<MagicBulletManager>().CreateMagicBullet1(enemyB.transform.position + createOffset);
        timer += INTERVAL_TIME;
    }
}
