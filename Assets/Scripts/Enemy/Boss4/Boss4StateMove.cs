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
        if (attackTurn.GetIsAttackTurn() == true)
        {
            if (Keyboard.current.nKey.wasPressedThisFrame)
            {
                Debug.Log("ボスを生成する");
                boss4.Attack1();
            }
        }
        else
        {
            // ターンが切り替わった瞬間に攻撃を消す
            if (attackTurn.GetIsChangeTurn() == true)
            {
                // 各ボスが生成した攻撃をすべて消す

                // 生成されている敵をすべて消す
                boss4.GetComponentInChildren<Boss4BossManager>().DestroyBosses();
            }
        }
    }

    public void Exit()
    {
    }
}
