using System.Collections;
using UnityEngine;
using System.Collections;

public class Boss2StateAttack1 : IBoss2State
{
    private Boss2 boss2;
    public BOSS_2_STATE state => BOSS_2_STATE.B_2_STATE_ATTACK_1;

    private GameObject boss2Attack;
    private Boss2Float boss2Float;

    // 最初の移動
    private const float ENTRY_TARGET_X = 4.0f; // 移動後のx座標
    private const float ENTRY_START_X = ENTRY_TARGET_X; // 開始前のx座標
    
    // 最後の移動
    private const float END_TARGET_X = 9.0f;
    private const float END_START_X = ENTRY_START_X;

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss2</param>
    public Boss2StateAttack1(Boss2 e)
    {
        boss2 = e;
        boss2Attack = GameObject.Find("Boss2Attack");
        boss2Float = boss2.GetComponent<Boss2Float>();
    }

    public void Entry()
    {
        boss2Attack.GetComponent<SwordManager>().CreateSword();
        boss2Float.Init(boss2.transform.position);

        Vector3 targetPosition = new Vector3(GetDirection() * ENTRY_TARGET_X, boss2.transform.position.y, 0.0f);
        Vector3 startPosition = new Vector3((GetDirection() * -1.0f) * ENTRY_START_X, boss2.transform.position.y, 0.0f);
        boss2Float.Move1(targetPosition, startPosition);

    }

    public void Update()
    {
        if (boss2Attack.GetComponent<SwordManager>().GetSwords() <= 0)
        {
            boss2.Move();
        }
    }

    public void Exit()
    {
    }

    /// <summary>
    /// 現在地をもとに向かう方向を取得する
    /// </summary>
    /// <returns>xが正の場合、負の値-1.0fを返す</returns>
    private float GetDirection()
    {
        float direction = 0.0f;
        if(boss2.transform.position.x > 0.0f)
        {
            direction = -1.0f;
        }
        else
        {
            direction = 1.0f;
        }
        return direction;
    }
}
