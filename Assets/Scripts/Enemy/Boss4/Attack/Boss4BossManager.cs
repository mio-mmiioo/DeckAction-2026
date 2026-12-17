using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossInfo
{
    [Tooltip("生成するボスのプレハブを設定してください")]
    public GameObject bossPrefab;
}

public class Boss4BossManager : MonoBehaviour
{
    [Tooltip("生成したい敵の情報をセットしてください")]
    [SerializeField] private List<BossInfo> bossesInfo = new List<BossInfo>();

    [SerializeField] private Vector3 createPosition = new Vector3(0.0f, 0.0f, 0.0f);
    private List<GameObject> bosses = new List<GameObject>();

    public void CreateBoss()
    {
        // 生成するボスを取得
        int bossIndex = UnityEngine.Random.Range(0, bossesInfo.Count);
        BossInfo bossInfo = bossesInfo[bossIndex];

        // ボスの生成
        Vector3 spawnPosition = createPosition;
        GameObject boss = Instantiate(bossInfo.bossPrefab, spawnPosition, Quaternion.identity);
        boss.GetComponent<BossInfoHandler>().SetBossManager(this);
        boss.GetComponent<BossInfoHandler>().Init();
        bosses.Add(boss);
    }

    /// <summary>
    /// 指定したボスをリストから除く
    /// </summary>
    /// <param name="boss">リストから消したいボス</param>
    public void Remove(GameObject boss)
    {
        bosses.Remove(boss);
    }
}


