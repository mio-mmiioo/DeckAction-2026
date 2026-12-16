using UnityEngine;

public class Boss4P2 : MonoBehaviour
{
    private Boss4P2StateContext stateContext;
    private BOSS_4P2_STATE currentState;
    private CharaState boss4P2State;

    private TurnManager turnManager;

    void Start()
    {
        stateContext = GetComponent<Boss4P2StateContext>();
        boss4P2State = GetComponent<CharaState>();
        turnManager = FindAnyObjectByType<TurnManager>();
        currentState = BOSS_4P2_STATE.B_4P2_STATE_MOVE;
        stateContext.Init(this, currentState);
    }

    void Update()
    {
        stateContext.Update();
        SetIsAttacking();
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

    private void SetIsAttacking()
    {
        bool flag = true;
        switch (currentState)
        {
            case BOSS_4P2_STATE.B_4P2_STATE_MOVE:
                flag = false;
                break;
        }
        boss4P2State.SetIsAttackingState(flag);
    }
    public bool IsAttackingTimeRemaining()
    {
        if (turnManager.GetTimer() > 0.0f)
        {
            return true;
        }
        return false;
    }
}
