using UnityEngine;

/// <summary>
/// 各ボスにセットされ、Boss4BossManagerから情報を受け取る
/// </summary>
public class BossInfoHandler : MonoBehaviour
{
    protected Boss4BossManager bossManager;

    public void Init()
    {
        gameObject.tag = "Enemy"; // タグの変更
        Debug.Log("タグが変更された");

        // その他、色の変更など
    }

    public void SetBossManager(Boss4BossManager manager)
    {
        bossManager = manager;
        GetComponent<CharaSetAttackTurn>().SetIsAttackTurn(true); // 現在のターンを設定
    }
}
