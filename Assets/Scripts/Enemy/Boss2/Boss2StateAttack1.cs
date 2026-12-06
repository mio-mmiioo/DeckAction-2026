using UnityEngine;
using UnityEngine.InputSystem;

public class Boss2StateAttack1 : IBoss2State
{
    private Boss2 boss2;
    public BOSS_2_STATE state => BOSS_2_STATE.B_2_STATE_ATTACK_1;

    private GameObject boss2Attack;
    private Boss2Float boss2Float;

    private const float TARGET_X = 8.0f; // 移動後のx座標
    private const float START_X = 3.0f; // 開始前のx座標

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

        float direction = 0.0f;
        if (boss2.transform.position.x > 0.0f)
        {
            direction = -1.0f;
        }
        else
        {
            direction = 1.0f;
        }

        Vector3 targetPosition = new Vector3(direction * TARGET_X, boss2.transform.position.y, 0.0f);
        Vector3 startPosition = new Vector3((direction * -1.0f) * START_X, boss2.transform.position.y, 0.0f);
        boss2Float.Move2(targetPosition, startPosition);
    }

    public void Update()
    {
        //boss2.transform.position = boss2Float.GetIdleMovePosition();
        if (boss2Attack.GetComponent<SwordManager>().GetSwords() <= 0)
        {
            Debug.Log("攻撃1を終了");
            boss2.Move();
        }
    }

    public void Exit()
    {
    }
}
