using UnityEngine;
using UnityEngine.InputSystem;

public class Boss4P2StateAttack2 : IBoss4P2State
{
    private Boss4P2 boss4P2;
    public BOSS_4P2_STATE state => BOSS_4P2_STATE.B_4P2_STATE_ATTACK2;

    private B4P2MagicManager manager;

    /// <summary>
    /// 敵を設定
    /// </summary>
    /// <param name="e">Boss4P2</param>
    public Boss4P2StateAttack2(Boss4P2 e)
    {
        boss4P2 = e;
        manager = boss4P2.GetComponentInChildren<B4P2MagicManager>();
    }

    public void Entry()
    {
        Debug.Log("ボス4の攻撃処理が呼ばれた");
        manager.CreateMagics();
    }

    public void Update()
    {
        if (manager.GetMagics() == 0)
        {
            boss4P2.Move();
        }
    }

    public void Exit()
    {
    }

}
