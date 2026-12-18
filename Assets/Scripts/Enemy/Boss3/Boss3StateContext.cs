using System.Collections.Generic;
using UnityEngine;

public class Boss3StateContext : MonoBehaviour
{
    private IBoss3State currentState; // 現在の状態
    private IBoss3State prevState; // 前回の状態

    Dictionary<BOSS_3_STATE, IBoss3State> stateTable;

    public void Init(Boss3 boss3, BOSS_3_STATE initState)
    {
        // 初期化されている場合は戻る
        if (stateTable != null)
        {
            Debug.Log("ボス3のステートの初期化がすでに行われている");
            return;
        }

        Dictionary<BOSS_3_STATE, IBoss3State> table = new()
        {
            { BOSS_3_STATE.B_3_STATE_MOVE, new Boss3StateMove(boss3) }
        };
        stateTable = table;
        var nextState = stateTable[initState];
        prevState = currentState;
        currentState = nextState;
        currentState.Entry();
    }

    public void ChangeState(BOSS_3_STATE next)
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
