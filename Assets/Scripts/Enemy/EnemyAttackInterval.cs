using Unity.VisualScripting;
using UnityEngine;

public class EnemyAttackInterval : MonoBehaviour
{
    [Tooltip("次の攻撃に開始許可が出るまでの時間")]
    [SerializeField] private float intervalTime = 1.0f;

    private bool isStartTimer; // タイマーを動かすならtrue
    private bool isChangeAttack; // 攻撃が可能ならtrue
    private float intervalTimer; // タイマー

    void Start()
    {
        isChangeAttack = false;
    }

    void Update()
    {
        if (isStartTimer == true)
        {
            intervalTimer -= Time.deltaTime;
            if (intervalTimer <= 0.0f)
            {
                isStartTimer = false;
                isChangeAttack = true;
            }
        }
    }

    public void StartTimer()
    {
        isStartTimer = true;
        intervalTimer = intervalTime;
    }

    public bool GetIsChangeAttack()
    {
        return isChangeAttack;
    }
}
