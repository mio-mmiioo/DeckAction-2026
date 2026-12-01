using UnityEngine;

public class CharaState : MonoBehaviour
{
    [SerializeField] private bool isAttackingState = false; // 攻撃中の状態ならtrue

    /// <summary>
    /// 攻撃中の状態か否かを設定する
    /// </summary>
    /// <param name="flag">攻撃中の状態ならtrue</param>
    public void SetIsAttackingState(bool flag)
    {
        isAttackingState = flag;
    }

    /// <summary>
    /// 攻撃中の状態か否かを取得する
    /// </summary>
    /// <returns>攻撃中の状態ならtrueが返る</returns>
    public bool GetIsAttackingState()
    {
        return isAttackingState;
    }
}
