using UnityEngine;

public class Boss3 : MonoBehaviour
{
    private Boss3StateContext stateContext;
    private BOSS_3_STATE currentState;

    void Start()
    {
        stateContext = GetComponent<Boss3StateContext>();
        currentState = BOSS_3_STATE.B_3_STATE_MOVE;
    }

    void Update()
    {
        stateContext.Update();
    }

    public void Move()
    {
        currentState = BOSS_3_STATE.B_3_STATE_MOVE;
        stateContext.ChangeState(currentState);
    }
}
