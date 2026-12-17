using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Boss4StateMove : IBoss4State
{
    private Boss4 boss4;
    public BOSS_4_STATE state => BOSS_4_STATE.B_4_STATE_MOVE;

    private CharaSetAttackTurn attackTurn; // ターン管理


    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss4</param>
    public Boss4StateMove(Boss4 e)
    {
        boss4 = e;
        attackTurn = e.GetComponent<CharaSetAttackTurn>();
    }

    public void Entry()
    {
        Debug.Log("ボス4の移動処理開始");
    }

    public void Update()
    {
        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            Debug.Log("ボスを生成する");
            boss4.Attack1();
        }
    }

    public void Exit()
    {
    }
}
