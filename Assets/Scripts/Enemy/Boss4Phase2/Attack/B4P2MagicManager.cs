using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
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

            float x = Random.Range(-0.5f, -1.0f);
            float y = Random.Range(-0.2f, -1.0f);
            Vector2 direction = new Vector2(x, y);

            magic.GetComponent<B4P2Magic>().SetManager(this);
            magic.GetComponent<B4P2Magic>().CreateMagic(direction);
            yield return new WaitForSeconds(secondCreateInterval);
        }
    }

    /// <summary>
    /// 魔法攻撃を一つ生成
    /// </summary>
    private IEnumerator CreateMagic()
    {
        Vector3 spawnPosition = transform.parent.transform.position;
        GameObject magic = Instantiate(magicPrefab, spawnPosition, Quaternion.identity);
        Vector2 direction = new Vector2(-1.0f, -1.0f);
        magic.GetComponent<B4P2Magic>().SetManager(this);
        magic.GetComponent<B4P2Magic>().CreateMagic(direction);
        yield return null;
    }

    private IEnumerator CreateMagic(Vector3 spawnPosition, Vector2 direction)
    {
        GameObject magic = Instantiate(magicPrefab, spawnPosition, Quaternion.identity);
        magic.GetComponent<B4P2Magic>().SetManager(this);
        magic.GetComponent<B4P2Magic>().CreateMagic(direction);
        yield return null;
    }

    public void Remove(GameObject magic)
    {
        magics.Remove(magic);
    }
}
