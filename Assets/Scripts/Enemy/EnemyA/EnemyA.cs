using UnityEngine;

public class EnemyA : MonoBehaviour
{
    private EnemyAStateContext stateContext; // EnemyAのStateを管理する
    private ENEMY_A_STATE currentState;
    private CharaState enemyAState;
    private Animator animator; // アニメーション関連

    void Start()
    {
        stateContext = GetComponent<EnemyAStateContext>();
        stateContext.Init(this, ENEMY_A_STATE.E_A_STATE_MOVE);
        animator = GetComponent<Animator>();
        animator.Play("Idle");
    }

    void Update()
    {
        stateContext.Update();
        SetIsAttaking();
    }

    public void Attack()
    {
        currentState = ENEMY_A_STATE.E_A_STATE_ATTACK;
        stateContext.ChangeState(currentState);
    }

    public void Move()
    {
        currentState = ENEMY_A_STATE.E_A_STATE_MOVE;
        stateContext.ChangeState(currentState);
    }

    /// <summary>
    /// 攻撃中か否かを設定する
    /// </summary>
    private void SetIsAttaking()
    {
        bool flag = true;
        switch (currentState)
        {
            case ENEMY_A_STATE.E_A_STATE_MOVE:
                flag = false;
                break;
        }

        enemyAState.SetIsAttackingState(flag);
    }
}
