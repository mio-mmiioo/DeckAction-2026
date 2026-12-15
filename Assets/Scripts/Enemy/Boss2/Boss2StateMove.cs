using UnityEngine;
using UnityEngine.InputSystem;

public class Boss2StateMove : IBoss2State
{
    private Boss2 boss2;
    public BOSS_2_STATE state => BOSS_2_STATE.B_2_STATE_MOVE;


    private EnemyFloat boss2Float;
    private CharaSetAttackTurn attackTurn; // ターン管理

    private const float ATTACK_INTERVAL_TIME = 0.0f; // 攻撃に間隔を持たせたい場合は使用する
    private float attackIntervalTimer;
    private const int ATTACK_PATTERN_COUNT = 4; // 攻撃の種類の数
    private bool isFirstAttack = true;
    private bool isAttack4 = false;

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss2</param>
    public Boss2StateMove(Boss2 e)
    {
        boss2 = e;
        attackTurn = e.GetComponent<CharaSetAttackTurn>();
        boss2Float = e.GetComponent<EnemyFloat>();
    }

    public void Entry()
    {
        boss2Float.SetStartPosition(boss2.transform.position);
        attackIntervalTimer = ATTACK_INTERVAL_TIME;
        if (isFirstAttack == true)
        {
            attackIntervalTimer = 2.0f;
        }
        isAttack4 = false;
    }

    public void Update()
    {
        boss2.transform.position = boss2Float.GetIdleMovePosition();
        
        if (attackTurn.GetIsAttackTurn() == true)
        {
            attackIntervalTimer -= Time.deltaTime;
            // 攻撃インターバルと残り時間が満たしている場合、攻撃をする
            if (attackIntervalTimer <= 0.0f && boss2.IsAttackTimeRemaining() == true)
            {
                Debug.Log("ボス2が攻撃を選択");
                int randomNumber = Random.Range(0, ATTACK_PATTERN_COUNT);
                if (isFirstAttack == true)
                {
                    randomNumber = 3;
                    isFirstAttack = false;
                }
                if (randomNumber == 0)
                {
                    boss2.Attack1();
                }
                if (randomNumber == 1)
                {
                    boss2.Attack2();
                }
                if (randomNumber == 2)
                {
                    boss2.Attack3();
                }
                if (randomNumber == 3 && isAttack4 == false)
                {
                    boss2.Attack4();
                    isAttack4 = true;
                }
            }

            if (Keyboard.current.nKey.wasPressedThisFrame)
            {
                boss2.Attack1();
            }
            if (Keyboard.current.bKey.wasPressedThisFrame)
            {
                boss2.Attack2();
            }
            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                boss2.Attack5();
            }
            if (Keyboard.current.vKey.wasPressedThisFrame)
            {
                boss2.Attack6();
            }
        }
        else
        {
            // ターンが切り替わった瞬間に攻撃を消す
            if (attackTurn.GetIsChangeTurn() == true)
            {
                Debug.Log("火の玉を消した");
                // 生き残りの火の玉をすべて消す
                FireBallManager fireBallManager = boss2.GetComponentInChildren<FireBallManager>();
                fireBallManager.DestroyFireBall();
                Boss2EnemyManager enemyManager = boss2.GetComponentInChildren<Boss2EnemyManager>();
                enemyManager.DestroyEnemies();
            }
        }
    }

    public void Exit()
    {
    }
}
