using System.Collections.Generic;
using UnityEngine;

public class Boss4P2StateContext : MonoBehaviour
{
    private IBoss4P2State currentState; // 現在の状態
    private IBoss4P2State prevState; // 前回の状態

    Dictionary<BOSS_4P2_STATE, IBoss4P2State> stateTable;

    public void Init(Boss4P2 boss4P2, BOSS_4P2_STATE initState)
    {
        // 初期化されている場合は戻る
        if (stateTable != null)
        {
            Debug.Log("ボス4第二形態のステートの初期化がすでに行われている");
            return;
        }

        Dictionary<BOSS_4P2_STATE, IBoss4P2State> table = new()
        {
            { BOSS_4P2_STATE.B_4P2_STATE_MOVE, new Boss4P2StateMove(boss4P2) },
            { BOSS_4P2_STATE.B_4P2_STATE_ATTACK1, new Boss4P2StateAttack1(boss4P2) },
            { BOSS_4P2_STATE.B_4P2_STATE_ATTACK2, new Boss4P2StateAttack2(boss4P2) },
            { BOSS_4P2_STATE.B_4P2_STATE_ATTACK3, new Boss4P2StateAttack3(boss4P2) },
            { BOSS_4P2_STATE.B_4P2_STATE_ATTACK4, new Boss4P2StateAttack4(boss4P2) },
        };
        stateTable = table;
        var nextState = stateTable[initState];
        prevState = currentState;
        currentState = nextState;
        currentState.Entry();
    }

    public void ChangeState(BOSS_4P2_STATE next)
    {
        if (stateTable == null)
        {
            return;
        }
        if (currentState == null || currentState.state == next)
        {
            return;
        }

        var nextState = stateTable[next];
        prevState = currentState;
        currentState = nextState;
        prevState.Exit();
        currentState.Entry();
    }

    public void Update()
    {
        if (currentState != null)
        {
            currentState.Update();
        }
    }
}
