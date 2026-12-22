using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class B4P2MagicManager : MonoBehaviour
{
    [Tooltip("ボス4の魔法攻撃プレハブを設定してください")]
    [SerializeField] private GameObject magicPrefab;

    [Tooltip("次の攻撃を生成するまでの時間")]
    [SerializeField] private float attackInterval;

    [Tooltip("生成する魔法攻撃の数")]
    [SerializeField] private int maxMagicCount = 20;

    [Tooltip("魔法攻撃を生成する間隔")]
    [SerializeField] private float secondCreateInterval = 0.5f;

    [Header("飛ばす方向の設定")]

    [Tooltip("xの最小の閾値")]
    [SerializeField] private float minX = -0.5f;

    [Tooltip("xの最大の閾値")]
    [SerializeField] private float maxX = -1.0f;

    [Tooltip("yの最小の閾値")]
    [SerializeField] private float minY = -0.2f;

    [Tooltip("yの最大の閾値")]
    [SerializeField] private float maxY = -1.0f;

    private List<GameObject> magics = new List<GameObject>();

    /// <summary>
    ///  魔法攻撃を複数個生成する
    /// </summary>
    public void CreateMagics()
    {
        StartCoroutine(FanCreateMagic());
    }

    /// <summary>
    /// 扇状に魔法攻撃を複数個生成する
    /// </summary>
    public IEnumerator FanCreateMagic()
    {
        for (int count = 0; count < maxMagicCount; count++)
        {
            Vector3 spawnPosition = transform.parent.transform.position;
            GameObject magic = Instantiate(magicPrefab, spawnPosition, Quaternion.identity);

            float x = Random.Range(minX, maxX);
            float y = Random.Range(minY, maxY);
            Vector2 direction = new Vector2(x, y);

            magic.GetComponent<B4P2Magic>().SetManager(this);
            magic.GetComponent<B4P2Magic>().CreateMagic(direction);
            yield return new WaitForSeconds(secondCreateInterval);
        }
    }

    /// <summary>
    /// 魔法攻撃のオブジェクトの数を取得する
    /// </summary>
    /// <returns>オブジェクトの数</returns>
    public int GetMagics()
    {
        return magics.Count;
    }

    public void Remove(GameObject magic)
    {
        magics.Remove(magic);
    }
}
