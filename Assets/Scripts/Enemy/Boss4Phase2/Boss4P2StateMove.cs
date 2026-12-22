using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Boss4P2StateMove : IBoss4P2State
{
    private Boss4P2 boss4P2;
    public BOSS_4P2_STATE state => BOSS_4P2_STATE.B_4P2_STATE_MOVE;

    private CharaSetAttackTurn attackTurn; // ターン管理


    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss4P2</param>
    public Boss4P2StateMove(Boss4P2 e)
    {
        boss4P2 = e;
        attackTurn = e.GetComponent<CharaSetAttackTurn>();
    }

    public void Entry()
    {
        Debug.Log("ボス4第二形態の移動処理開始");
    }

    public void Update()
    {
        if (attackTurn.GetIsAttackTurn() == true)
        {
            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                boss4P2.Attack3();
            }
            if (Keyboard.current.nKey.wasPressedThisFrame)
            {
                boss4P2.Attack2();
            }
        }
    }

    public void Exit()
    {
    }
}
