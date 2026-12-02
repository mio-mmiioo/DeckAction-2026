using UnityEngine;

public class StartPlayerAttack : MonoBehaviour
{

    [SerializeField] private bool isAttackStart;

    void Start()
    {
        isAttackStart = false;
    }

    /// <summary>
    /// ボタンが押されたら攻撃開始
    /// </summary>


    public bool GetIsAttackTurn()
    {
       return isAttackStart;
    }

    public void SetIsAttackTurn(bool attack)
    {
        isAttackStart = attack;
    }
}
