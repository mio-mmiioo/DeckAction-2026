using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class B4P2FlowerManager : MonoBehaviour
{
    [Tooltip("花のオブジェクトを設定してください")]
    [SerializeField] private GameObject flowerPrefab;

    [Tooltip("生成場所を指定してください")]
    [SerializeField] private Vector3 spawnPosition;

    private List<GameObject> flowers = new List<GameObject>();

    public void CreateFlower()
    {
        GameObject flower = Instantiate(flowerPrefab, spawnPosition, Quaternion.identity);
        flowers.Add(flower);
        flower.GetComponent<B4P2Flower>().SetManager(this);
        flower.GetComponent<B4P2Flower>().Create();
    }

    public void DestroyFlowers()
    {
        foreach (GameObject flower in flowers)
        {
            if (flower != null)
            {
                Destroy(flower);
            }
        }
        flowers.Clear();
    }

    public void Remove(GameObject obj)
    {
        flowers.Remove(obj);
    }
}
