using UnityEngine;

public class Boss4 : MonoBehaviour
{
    private Boss4StateContext stateContext;
    private BOSS_4_STATE currentState;

    void Start()
    {
        stateContext = GetComponent<Boss4StateContext>();
        currentState = BOSS_4_STATE.B_4_STATE_MOVE;
        stateContext.Init(this, currentState);
    }

    void Update()
    {
        stateContext.Update();
    }

    public void Move()
    {
        currentState = BOSS_4_STATE.B_4_STATE_MOVE;
        stateContext.ChangeState(currentState);
    }

    public void Attack1()
    {
        currentState = BOSS_4_STATE.B_4_STATE_ATTACK1;
        stateContext.ChangeState(currentState);
    }
}
