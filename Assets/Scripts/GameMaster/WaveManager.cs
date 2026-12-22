using NUnit.Framework;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 敵を作成、管理する
/// </summary>
public class WaveManager : MonoBehaviour
{
    [SerializeField]
    [Tooltip("エネミーのデータベース")] EnemyDataBase enemyDataBase;

    private EnemySetTarget enemySetTarget;

    List<GameObject> waveEnemyList=new List<GameObject>();

    private GameObject wavewBoss;

    void Start()
    {

    }

    /// <summary>
    /// ボスを生成する
    /// </summary>
    /// <param name="type"></param>
    /// <param name="pos"></param>
    public void CreateWave(BOSS_TYPE type)
    {
        for (int i=0;i<enemyDataBase.bossData.Count;i++)
        {
            if (enemyDataBase.bossData[i].type==type)
            {
                GameObject boss;
                boss = Instantiate(enemyDataBase.bossData[i].gameObject, enemyDataBase.bossData[i].position, Quaternion.identity,transform);
                waveEnemyList.Add(boss);
                wavewBoss = boss;
                return;
            }
        }
    }

    /// <summary>
    /// ウェーブをクリアしているか返す
    /// true:クリア
    /// false:未クリア
    /// </summary>
    /// <returns></returns>
    public bool GetWaveClear()
    {
        for(int i=0;i<waveEnemyList.Count();i++)
        {
            CharaHp hp = waveEnemyList[i].gameObject.GetComponent<CharaHp>();
            if (hp.GetHP()>0)
            {
                return false;
            }
        }

        return true;
    }

    public GameObject GetWaveBoss()
    {
        return wavewBoss;
    }


    
}
