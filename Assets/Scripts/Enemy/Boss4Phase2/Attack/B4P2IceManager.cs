using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[Serializable]
public class IcePattern
{
    [Tooltip("氷を生成するX方向のマス目")]
    public List<int> position = new List<int>();
}
public class B4P2IceManager : MonoBehaviour
{
    [Tooltip("ボス4の氷のプレハブを設定してください")]
    [SerializeField] private GameObject icePrefab;

    [Tooltip("タイル1枚のサイズ")]
    [SerializeField] private float tileSize = 0.64f;

    [Tooltip("氷を生成できる最大の数(マス目)")]
    [SerializeField] private int tileCount = 20;

    [Tooltip("氷の生成位置")]
    [SerializeField] private List<IcePattern> icePatterns = new List<IcePattern>();

    [Tooltip("氷生成の高さ")]
    [SerializeField] private float spawnHeight = -3.0f;

    [SerializeField] private float spawnScaleWidth = 3.0f; 

    private Vector3 centerPosition;

    private List<GameObject> ices = new List<GameObject>(); // 氷を管理する

    void Awake()
    {
        centerPosition = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.0f, 0.0f)); // 画面の中心を取得
    }

    /// <summary>
    /// 氷を生成する
    /// </summary>
    public void CreateIce()
    {
        int patternIndex = UnityEngine.Random.Range(0, icePatterns.Count);
        IcePattern pattern = icePatterns[patternIndex];


        Vector3 spawnPosition;
        foreach (int position in pattern.position)
        {
            spawnPosition = new Vector3(centerPosition.x - ((tileCount - 1) * tileSize / 2.0f) + position * tileSize, spawnHeight, 0.0f);
            GameObject ice = Instantiate(icePrefab, spawnPosition, Quaternion.identity);
            ice.GetComponent<B4P2Ice>().SetManager(this);
            ices.Add(ice);
        }

        foreach (GameObject ice in ices)
        {
            ice.GetComponent<B4P2Ice>().StartGrow();
        }
    }

    public void CreateIceUnderPlayer()
    {
        Vector3 spawnPosition = GameObject.Find("Player").transform.position;
        spawnPosition.y = spawnHeight;
        GameObject ice = Instantiate(icePrefab, spawnPosition, Quaternion.identity);
        ice.GetComponent<B4P2Ice>().SetManager(this);
        Vector3 localScale = ice.transform.localScale;
        localScale.x = spawnScaleWidth;
        ice.transform.localScale = localScale;
        ices.Add(ice);

        ice.GetComponent<B4P2Ice>().StartGrow();
    }

    public void Remove(GameObject ice)
    {
        ices.Remove(ice);
    }
}
