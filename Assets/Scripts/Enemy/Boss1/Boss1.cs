using UnityEngine;
using UnityEngine.Rendering;

public class Boss1 : MonoBehaviour
{
    private Boss1StateContext stateContext;//Boss1のStateを管理する
    private BOSS_1_STATE currentState;
    private CharaState boss1State;
    private Animator animator;

    void Start()
    {
        stateContext = GetComponent<Boss1StateContext>();
        boss1State = GetComponent<CharaState>();
        currentState = BOSS_1_STATE.B_1_STATE_IDLE;
        stateContext.Init(this, currentState);
        animator = GetComponent<Animator>();
        animator.Play("Idle");

    }

    void Update()
    {
        stateContext.Update();
        SetIsAttacking();
    }

    public void Jump()
    {
        currentState = BOSS_1_STATE.B_1_STATE_JUMP;
        stateContext.ChangeState(currentState);
    }

    public void Idle()
    {
        currentState = BOSS_1_STATE.B_1_STATE_IDLE;
        stateContext.ChangeState(currentState);
    }

    private void SetIsAttacking()
    {
        bool flag = true;
        if (currentState == BOSS_1_STATE.B_1_STATE_IDLE)
        {
            flag = false;
        }
        boss1State.SetIsAttackingState(flag);
    }

    public bool IsAttackTimeRemaining()
    {
        if (GetComponentInParent<TurnManager>().GetTimer() > 0.0f)
        {
            return true;
        }
        return false;
    }
}
