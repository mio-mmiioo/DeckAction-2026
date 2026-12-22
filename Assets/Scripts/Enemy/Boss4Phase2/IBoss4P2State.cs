using UnityEngine;

public interface IBoss4P2State
{
    BOSS_4P2_STATE state { get; }
    void Entry();
    void Update();
    void Exit();
}

/// <summary>
/// ボス4第二形態の状態
/// </summary>
public enum BOSS_4P2_STATE
{
    B_4P2_STATE_MOVE,
    B_4P2_STATE_ATTACK1,
    B_4P2_STATE_ATTACK2,
    B_4P2_STATE_ATTACK3,
    B_4P2_STATE_ATTACK4,
    MAX_B_4P2_STATE
}
