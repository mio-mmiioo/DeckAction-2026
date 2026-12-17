using UnityEngine;

public interface IBoss4State
{
    BOSS_4_STATE state { get; }
    void Entry();
    void Update();
    void Exit();
}

/// <summary>
/// ボス4の状態
/// </summary>
public enum BOSS_4_STATE
{
    B_4_STATE_MOVE,
    B_4_STATE_ATTACK1,
    MAX_B_4_STATE
}
