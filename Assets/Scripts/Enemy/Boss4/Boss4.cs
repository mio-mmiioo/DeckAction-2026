using UnityEngine;

public class Boss4 : MonoBehaviour
{
    private Boss4StateContext stateContext;
    private BOSS_4_STATE currentState;

    private CharaState boss4State;

    void Start()
    {
        stateContext = GetComponent<Boss4StateContext>();
        boss4State = GetComponent<CharaState>();
        currentState = BOSS_4_STATE.B_4_STATE_MOVE;
        stateContext.Init(this, currentState);
    }

    void Update()
    {
        stateContext.Update();
        SetIsAttaking();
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

    /// <summary>
    /// 攻撃中か否かをセットする
    /// </summary>
    private void SetIsAttaking()
    {
        // 生成したボスが攻撃中の場合、trueをセットする
        bool flag = GetComponentInChildren<Boss4BossManager>().GetIsAttacking();
        boss4State.SetIsAttackingState(flag);
    }
}
