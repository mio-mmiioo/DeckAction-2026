using NUnit.Framework;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    [SerializeField]
    [Tooltip("エネミーのデータベース")] EnemyDataBase enemyDataBase;


    [SerializeField] GameObject enemyAPrefab;
    [SerializeField] GameObject enemyBPrefab;
    [SerializeField] GameObject boss1Prefab;
    [SerializeField] GameObject boss2Prefab;
    

    private EnemySetTarget enemySetTarget;

    List<CharaHp> waveEnemy=new List<CharaHp>();

    public struct SpawnEnemyData
    {
        public GameObject prefab;
        public Vector3 spawnPosition;

        public SpawnEnemyData(GameObject pre, Vector3 sPosition)
        {
            prefab = pre;
            spawnPosition = sPosition;
        }
    }

    SpawnEnemyData[] wave2;

    void Start()
    {
        enemySetTarget = FindAnyObjectByType<EnemySetTarget>();

        wave2 = new SpawnEnemyData[]
        {
            new SpawnEnemyData(enemyBPrefab, new Vector3(4.0f, 0.0f, 0.0f)),
            new SpawnEnemyData(enemyBPrefab, new Vector3(6.0f, 0.0f, 0.0f))
        };
    }

    public void CreateWave()
    {

    }

    public GameObject CreateWave2Boss()
    {
        GameObject ret;
        ret = Instantiate(boss2Prefab, new Vector3(4.0f, 2.0f, 0.0f), Quaternion.identity, transform);
        
        if (enemySetTarget != null)
        {
            enemySetTarget.AddEnemyList(ret.transform);
        }
        else
        {
            Debug.Log("EnemySetTargetがWaveManagerで設定されていません");
        }
        return ret;
    }

    /// <summary>
    /// 敵を生成する
    /// </summary>
    /// <param name="enemyData">生成する敵のデータ</param>
    public void CreateEnemy(SpawnEnemyData[] enemyData)
    {
        foreach(SpawnEnemyData enemy in enemyData)
        {
            Instantiate(enemy.prefab, enemy.spawnPosition, Quaternion.identity, transform);
        }
    }
}
