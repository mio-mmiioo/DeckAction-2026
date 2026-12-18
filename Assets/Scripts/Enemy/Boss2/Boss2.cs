using System.Diagnostics;
using UnityEngine;

public class Boss2 : MonoBehaviour
{
    private Boss2StateContext stateContext; // Boss2のStateを管理する
    private BOSS_2_STATE currentState;
    private CharaState boss2State;
    private TurnManager turnManager;
    private Animator animator;

    void Start()
    {
        turnManager = FindAnyObjectByType<TurnManager>();
        stateContext = GetComponent<Boss2StateContext>();
        boss2State = GetComponent<CharaState>();
        animator = GetComponent<Animator>();
        currentState = BOSS_2_STATE.B_2_STATE_MOVE;
        stateContext.Init(this, currentState);
        animator.Play("Idle");

    }

    void Update()
    {
        stateContext.Update();
        SetIsAttaking();
    }

    /// <summary>
    /// 剣を画面中央に生成して飛ばす
    /// </summary>
    public void Attack1()
    {
        animator.SetTrigger("SwordAttack");
        currentState = BOSS_2_STATE.B_2_STATE_ATTACK_1;
        stateContext.ChangeState(currentState);
    }

    /// <summary>
    /// 大きな火の玉を飛ばす
    /// </summary>
    public void Attack2()
    {
        currentState = BOSS_2_STATE.B_2_STATE_ATTACK_2;
        stateContext.ChangeState(currentState);
    }

    /// <summary>
    /// 天井から複数の氷柱を生成する
    /// </summary>
    public void Attack3()
    {
        animator.SetTrigger("IceAttack");
        currentState = BOSS_2_STATE.B_2_STATE_ATTACK_3;
        stateContext.ChangeState(currentState);
    }

    /// <summary>
    /// 雑魚を二体生成する
    /// </summary>
    public void Attack4()
    {
        currentState = BOSS_2_STATE.B_2_STATE_ATTACK_4;
        stateContext.ChangeState(currentState);
    }

    /// <summary>
    /// ワープホールを作成して攻撃を生成する
    /// </summary>
    public void Attack5()
    {
        currentState = BOSS_2_STATE.B_2_STATE_ATTACK_5;
        stateContext.ChangeState(currentState);
    }

    /// <summary>
    /// 火の玉を自身の周りに公転させた後に、プレイヤーの方へ飛ばす
    /// </summary>
    public void Attack6()
    {
        currentState = BOSS_2_STATE.B_2_STATE_ATTACK_6;
        stateContext.ChangeState(currentState);
    }

    public void Move()
    {
        animator.SetTrigger("Idle");
        currentState = BOSS_2_STATE.B_2_STATE_MOVE;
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
            case BOSS_2_STATE.B_2_STATE_MOVE:
                flag = false;
                break;
        }

        boss2State.SetIsAttackingState(flag);
    }

    public bool IsAttackTimeRemaining()
    {
        if (turnManager.GetTimer() > 0.0f)
        {
            return true;
        }
        return false;
    }

    // 破棄の直前にしたい処理
    void OnDestroy()
    {
        // 各攻撃のオブジェクトを消す
        GetComponentInChildren<FireBallManager>().DestroyFireBalls();
        GetComponentInChildren<Boss2EnemyManager>().DestroyEnemies();
    }
}
