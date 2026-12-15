using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class Boss2StateAttack4 : IBoss2State
{
    private Boss2 boss2;
    public BOSS_2_STATE state => BOSS_2_STATE.B_2_STATE_ATTACK_4;

    private GameObject boss2Attack;
    private EnemyFloat boss2Float;
    private Vector3 targetPosition;

    private float START_X = 0.0f;
    private float START_Y = 0.0f;

    private float END_X = 4.0f;
    private float END_Y = 2.3f;

    private const float WAIT_TIME = 0.0f; // 生成後の待ち時間
    private float timer = 0.0f; // タイマー
    private bool isCreateEnemy = false; // 敵を生成した場合true
    private bool isMoveEnemy = false;
    private float direction; // 移動方向
    Boss2EnemyManager manager;

    /// <summary>
    /// 敵Bの状態
    /// </summary>
    private enum B2_ATTACK_4
    {
        B2_ATTACK_4_CREATE,
        B2_ATTACK_4_MOVE,
        B2_ATTACK_4_ATTACK,
        B2_ATTACK_4_END,
        MAX_B2_ATTACK_4
    }

    private B2_ATTACK_4 attack4State; // 敵Bの状態

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss2</param>
    public Boss2StateAttack4(Boss2 e)
    {
        boss2 = e;
        boss2Attack = GameObject.Find("Boss2Attack");
        manager = boss2Attack.GetComponent<Boss2EnemyManager>();
        boss2Float = boss2.GetComponent<EnemyFloat>();
        attack4State = B2_ATTACK_4.B2_ATTACK_4_CREATE;
    }

    public void Entry()
    {
        if (boss2.transform.position.x > 0.0f)
        {
            direction = -1.0f;
        }
        else
        {
            direction = 1.0f;
        }

        if (attack4State == B2_ATTACK_4.B2_ATTACK_4_CREATE)
        {
            targetPosition = new Vector3(direction * START_X, START_Y, 0.0f);
        }
        else
        {
            targetPosition = new Vector3(direction * END_X, END_Y, 0.0f);
        }
        boss2Float.Move1(targetPosition, boss2.transform.position);
        timer = WAIT_TIME;
    }

    public void Update()
    {
        if (boss2Float.GetIsIdleMove() == true)
        {
            //if (isCreateEnemy == false)
            //{
            //    manager.CreateEnemyB();
            //    isCreateEnemy = true;
            //    targetPosition = new Vector3(direction * END_X, END_Y, 0.0f);
            //    boss2Float.Move1(targetPosition, boss2.transform.position);
            //}

            //if (isCreateEnemy == true && isMoveEnemy == false)
            //{
            //    manager.MoveEnemyB();
            //    isMoveEnemy = true;
            //}

            timer -= Time.deltaTime;
            if (timer <= 0.0f)
            {
                switch (attack4State)
                {
                    case B2_ATTACK_4.B2_ATTACK_4_CREATE:
                        manager.CreateEnemyB();
                        attack4State = B2_ATTACK_4.B2_ATTACK_4_MOVE;
                        targetPosition = new Vector3(direction * END_X, END_Y, 0.0f);
                        boss2Float.Move1(targetPosition, boss2.transform.position);
                        break;
                    case B2_ATTACK_4.B2_ATTACK_4_MOVE:
                        manager.MoveEnemyB();
                        attack4State = B2_ATTACK_4.B2_ATTACK_4_ATTACK;
                        break;
                    case B2_ATTACK_4.B2_ATTACK_4_ATTACK:
                        manager.AttackEnemyB();
                        attack4State = B2_ATTACK_4.B2_ATTACK_4_END;
                        break;
                    case B2_ATTACK_4.B2_ATTACK_4_END:
                        boss2.Move();
                        break;
                }
            }
        }
    }

    public void Exit()
    {
    }
}
