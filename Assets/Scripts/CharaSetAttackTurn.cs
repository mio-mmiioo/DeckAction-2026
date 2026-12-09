using UnityEngine;

/// <summary>
/// キャラクターのターン切り替えに使用
/// </summary>
public class CharaSetAttackTurn : MonoBehaviour
{
    private bool isAttackTurn = false; // 攻撃ターンならtrue
    private bool isPrevAttackTurn = false; // 前回が攻撃ターンならtrue

    void LateUpdate()
    {
        isPrevAttackTurn = isAttackTurn;
    }

    /// <summary>
    /// 攻撃ターンかセットする
    /// </summary>
    /// <param name="flag">trueなら攻撃ターン</param>
    public void SetIsAttackTurn(bool flag)
    {
        isAttackTurn = flag;
    }

    /// <summary>
    /// 攻撃ターンか取得する
    /// </summary>
    /// <returns>攻撃ターンならtrue</returns>
    public bool GetIsAttackTurn()
    {
        return isAttackTurn;
    }

    /// <summary>
    /// ターンが切り替わった瞬間か取得する
    /// </summary>
    /// <returns>ターンが切り替わった瞬間の場合true</returns>
    public bool GetIsChangeTurn()
    {
        return (isAttackTurn != isPrevAttackTurn);
    }
}
