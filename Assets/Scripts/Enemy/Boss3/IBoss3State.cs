using UnityEngine;

public interface IBoss3State
{
    BOSS_3_STATE state { get; }
    void Entry();
    void Update();
    void Exit();
}

public enum BOSS_3_STATE
{
    B_3_STATE_MOVE,
    MAX_B_3_STATE
}
