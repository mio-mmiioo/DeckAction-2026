using NUnit.Framework.Constraints;
using System.Collections;
using System.Linq;
using UnityEngine;

public class B4P2Flower : MonoBehaviour
{
    [Tooltip("花のビームプレハブを設定してください")]
    [SerializeField] GameObject flowerBeamPrefab;

    [Tooltip("ビームを生成する位置のオフセットを設定してください")]
    [SerializeField] private Vector3 offset = new Vector3(0.0f, 1.0f, 0.0f);

    [SerializeField] private Vector3 startScale = new Vector3(0.4f, 0.0f, 0.0f);

    private B4P2FlowerManager flowerManager;
    private EnemyGrowInterval grow;

    void Awake()
    {
        grow = GetComponent<EnemyGrowInterval>();
        transform.localScale = startScale;
    }

    public void Create()
    {
        StartCoroutine(CreateFlower());
    }

    private IEnumerator CreateFlower()
    {
        // 成長段階
        for (int count = 0; count < grow.intervals.Count(); count++)
        {
            yield return StartCoroutine(grow.ChangeScaleY(grow.scales[count], grow.intervals[count]));
        }
    }

    public void BeamAttack()
    {

    }

    public void SetManager(B4P2FlowerManager manager)
    {
        flowerManager = manager;
    }
}
