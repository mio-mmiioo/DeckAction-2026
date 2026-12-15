using NUnit.Framework;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    [SerializeField]
    [Tooltip("エネミーのデータベース")] EnemyDataBase enemyDataBase;


    private EnemySetTarget enemySetTarget;

    List<GameObject> waveEnemyList=new List<GameObject>();

    void Start()
    {

    }

    /// <summary>
    /// ボスを生成する
    /// </summary>
    /// <param name="type"></param>
    /// <param name="pos"></param>
    public void CreateWave(BOSS_TYPE type,Vector3 pos)
    {
        for(int i=0;i<enemyDataBase.bossData.Count;i++)
        {
            if (enemyDataBase.bossData[i].type==type)
            {
                GameObject ret;
                ret = Instantiate(enemyDataBase.bossData[i].gameObject, pos, Quaternion.identity);
                waveEnemyList.Add(ret);
            }
        }
    }


    
}
