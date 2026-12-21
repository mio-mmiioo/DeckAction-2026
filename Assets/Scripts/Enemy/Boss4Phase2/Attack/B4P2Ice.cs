using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class B4P2Ice : MonoBehaviour
{
    [Tooltip("攻撃力")]
    [SerializeField] private int attackPower = 5;

    [Tooltip("1段階目から2段階目へ移るときの待ち時間")]
    [SerializeField] private float firstWaitTime = 2.0f;

    [Tooltip("2段階目から小さくしていく前の待ち時間")]
    [SerializeField] private float secondWaitTime = 3.0f;

    private float defaultScaleX = 0.5f; // 初期のxのスケール

    private EnemyGrowInterval grow;
    private B4P2IceManager iceManager;

    void Awake()
    {
        transform.localScale = new Vector3(defaultScaleX, 0.0f, 0.0f);
        grow = GetComponent<EnemyGrowInterval>();
    }

    /// <summary>
    /// 氷の成長を開始する
    /// </summary>
    public void StartGrow()
    {
        StartCoroutine(Grow());
    }

    /// <summary>
    /// 氷が成長して、消えるまで
    /// </summary>
    private IEnumerator Grow()
    {
        for (int count = 0; count < grow.scales.Count(); count++)
        {
            yield return StartCoroutine(grow.ChangeScaleY(grow.scales[count], grow.intervals[count]));
            if (count == 0)
            {
                yield return new WaitForSeconds(firstWaitTime);
                GetComponent<BoxCollider2D>().enabled = true; // 攻撃判定を有効にする
            }
            else if (count == 1)
            {
                yield return new WaitForSeconds(secondWaitTime);
            }
        }
        // 小さくし終えたら削除する
        iceManager.Remove(gameObject);
        Destroy(gameObject);
    }

    public void SetManager(B4P2IceManager manager)
    {
        iceManager = manager;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CharaHp charaHp = other.GetComponent<CharaHp>();
            Debug.Log($"プレイヤーは{this.name}から" + attackPower + "の攻撃を受けた");
            charaHp.TakeDamage(attackPower);
        }
    }
}
