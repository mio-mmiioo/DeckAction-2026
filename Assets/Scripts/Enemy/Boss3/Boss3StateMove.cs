using UnityEngine;

public class Boss3StateMove : IBoss3State
{
    private Boss3 boss3;
    public BOSS_3_STATE state => BOSS_3_STATE.B_3_STATE_MOVE;

    private CharaSetAttackTurn attackTurn; // ターン管理


    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss3</param>
    public Boss3StateMove(Boss3 e)
    {
        boss3 = e;
        attackTurn = e.GetComponent<CharaSetAttackTurn>();
    }

    public void Entry()
    {
        Debug.Log("ボス3の移動処理開始");
    }

    public void Update()
    {
    }

    public void Exit()
    {
    }
}
