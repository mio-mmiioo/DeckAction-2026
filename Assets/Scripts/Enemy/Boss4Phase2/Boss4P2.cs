using UnityEngine;

public class Boss4P2 : MonoBehaviour
{
    private Boss4P2StateContext stateContext;
    private BOSS_4P2_STATE currentState;

    void Start()
    {
        stateContext = GetComponent<Boss4P2StateContext>();
        currentState = BOSS_4P2_STATE.B_4P2_STATE_MOVE;
        stateContext.Init(this, currentState);
    }

    void Update()
    {
        stateContext.Update();
    }

    public void Move()
    {
        currentState = BOSS_4P2_STATE.B_4P2_STATE_MOVE;
        stateContext.ChangeState(currentState);
    }

    public void Attack1()
    {
        currentState = BOSS_4P2_STATE.B_4P2_STATE_ATTACK1;
        stateContext.ChangeState(currentState);
    }

    public void Attack2()
    {
        currentState = BOSS_4P2_STATE.B_4P2_STATE_ATTACK2;
        stateContext.ChangeState(currentState);
    }

    public void Attack3()
    {
        currentState = BOSS_4P2_STATE.B_4P2_STATE_ATTACK3;
        stateContext.ChangeState(currentState);
    }
}
