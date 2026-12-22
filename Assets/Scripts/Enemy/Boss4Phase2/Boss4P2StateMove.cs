using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Boss4P2StateMove : IBoss4P2State
{
    private Boss4P2 boss4P2;
    public BOSS_4P2_STATE state => BOSS_4P2_STATE.B_4P2_STATE_MOVE;

    private CharaSetAttackTurn attackTurn; // ターン管理

    private bool isDebug = false; // ボタンで攻撃を決めたい場合はtrue
    private bool isFirstAttack = true; // 最初の攻撃を指定したい場合有効にする
    private bool isAttack4 = false;
    private const int ATTACK_PATTERN_COUNT = 4;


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
            if (isDebug == true)
            {
                if (Keyboard.current.mKey.wasPressedThisFrame)
                {
                    boss4P2.Attack3();
                }
                if (Keyboard.current.nKey.wasPressedThisFrame)
                {
                    boss4P2.Attack2();
                }
                if (Keyboard.current.bKey.wasPressedThisFrame)
                {
                    boss4P2.Attack4();
                }
            }
            else
            {
                int randomNumber = UnityEngine.Random.Range(0, ATTACK_PATTERN_COUNT);
                switch (randomNumber)
                {
                    case 0:
                        boss4P2.Attack1();
                        break;
                    case 1:
                        boss4P2.Attack2();
                        break;
                    case 2:
                        boss4P2.Attack3();
                        break;
                    case 3:
                        if (isAttack4 == false)
                        {
                            boss4P2.Attack4();

                        }
                        break;
                }
            }
        }
        else
        {
            if (attackTurn.GetIsChangeTurn() == true)
            {
                boss4P2.GetComponentInChildren<B4P2FlowerManager>().DestroyFlowers();
            }
        }
    }

    public void Exit()
    {
    }
}
