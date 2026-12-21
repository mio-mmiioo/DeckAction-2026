using System.Collections.Generic;
using UnityEngine;

public class B4P2WaterManager : MonoBehaviour
{
    [Tooltip("ボス4の水滴のプレハブを設定してください")]
    [SerializeField] private GameObject waterPrefab;

    [Tooltip("ボス4の水滴を生成するy座標のオフセット")]
    [SerializeField] private float offsetY = 1.0f;

    private Vector3 spawnHeight;
    private List<GameObject> waters = new List<GameObject>(); // 水を管理する

    void Awake()
    {
        spawnHeight = Camera.main.ViewportToWorldPoint(new Vector3(0.0f, 1.0f, 0.0f));
    }

    public void CreateWaterUnderPlayer()
    {
        // 生成箇所を設定
        Vector3 spawnPosition = GameObject.Find("Player").transform.position;
        spawnPosition.y = spawnHeight.y - offsetY;

        // 水を生成
        GameObject water = Instantiate(waterPrefab, spawnPosition, Quaternion.identity);
        water.GetComponent<B4P2Water>().SetManager(this);

        // 大きさをセットする
        Vector3 localScale = water.transform.localScale;
        water.transform.localScale = localScale;
        waters.Add(water);
        water.GetComponent<B4P2Water>().CreateWater(); // 落下開始
    }

    public void Remove(GameObject water)
    {
        waters.Remove(water);
    }
}
