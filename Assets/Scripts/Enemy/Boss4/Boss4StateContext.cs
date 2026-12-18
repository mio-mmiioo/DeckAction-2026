using System.Collections.Generic;
using UnityEngine;

public class Boss4StateContext : MonoBehaviour
{
    private IBoss4State currentState; // 現在の状態
    private IBoss4State prevState; // 前回の状態

    Dictionary<BOSS_4_STATE, IBoss4State> stateTable;

    public void Init(Boss4 boss4, BOSS_4_STATE initState)
    {
        // 初期化されている場合は戻る
        if (stateTable != null)
        {
            Debug.Log("ボス4のステートの初期化がすでに行われている");
            return;
        }

        Dictionary<BOSS_4_STATE, IBoss4State> table = new()
        {
            { BOSS_4_STATE.B_4_STATE_MOVE, new Boss4StateMove(boss4) },
            { BOSS_4_STATE.B_4_STATE_ATTACK1, new Boss4StateAttack1(boss4) }
        };
        stateTable = table;
        var nextState = stateTable[initState];
        prevState = currentState;
        currentState = nextState;
        currentState.Entry();
    }

    public void ChangeState(BOSS_4_STATE next)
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
