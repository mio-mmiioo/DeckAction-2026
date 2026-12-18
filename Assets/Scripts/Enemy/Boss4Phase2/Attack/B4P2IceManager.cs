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

    [Tooltip("氷生成の横幅")]
    [SerializeField] private float spawnScaleWidth = 3.0f; 

    private Vector3 centerPosition;

    private List<GameObject> ices = new List<GameObject>(); // 氷を管理する

    void Awake()
    {
        centerPosition = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.0f, 0.0f)); // 画面の中心を取得
    }

    /// <summary>
    /// 指定箇所に氷を生成する
    /// </summary>
    public void CreateIce()
    {
        // 生成パターンを取得
        int patternIndex = UnityEngine.Random.Range(0, icePatterns.Count);
        IcePattern pattern = icePatterns[patternIndex];

        // 氷を生成
        Vector3 spawnPosition;
        foreach (int position in pattern.position)
        {
            spawnPosition = new Vector3(centerPosition.x - ((tileCount - 1) * tileSize / 2.0f) + position * tileSize, spawnHeight, 0.0f);
            GameObject ice = Instantiate(icePrefab, spawnPosition, Quaternion.identity);
            ice.GetComponent<B4P2Ice>().SetManager(this);
            ices.Add(ice);
        }

        // 成長を開始
        foreach (GameObject ice in ices)
        {
            ice.GetComponent<B4P2Ice>().StartGrow();
        }
    }

    /// <summary>
    /// プレイヤーの足元に氷を生成する
    /// </summary>
    public void CreateIceUnderPlayer()
    {
        // 生成箇所を設定
        Vector3 spawnPosition = GameObject.Find("Player").transform.position;
        spawnPosition.y = spawnHeight;

        // 氷を生成
        GameObject ice = Instantiate(icePrefab, spawnPosition, Quaternion.identity);
        ice.GetComponent<B4P2Ice>().SetManager(this);
        
        // 大きさをセット
        Vector3 localScale = ice.transform.localScale;
        localScale.x = spawnScaleWidth;
        ice.transform.localScale = localScale;
        
        ices.Add(ice);

        ice.GetComponent<B4P2Ice>().StartGrow(); // 成長を開始
    }

    public void Remove(GameObject ice)
    {
        ices.Remove(ice);
    }
}
