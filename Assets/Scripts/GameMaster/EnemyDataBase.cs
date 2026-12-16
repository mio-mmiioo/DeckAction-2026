using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName ="EnemyData",menuName ="Scriptable Objects/EnemyData")]
public class EnemyDataBase : ScriptableObject
{
    public List<EnemyData> enemyData;
    public List<BossData> bossData;
}

[System.Serializable]
public struct EnemyData
{
    [Header("ゲームオブジェクト")] public GameObject gameObject;
    [Header("敵のタイプ")]         public ENEMY_TYPE type;
    [Header("初期位置")]           public Vector3 position;
}

[System.Serializable]
public struct BossData
{
    [Header("ゲームオブジェクト")] public GameObject gameObject;
    [Header("ボスのタイプ")]       public BOSS_TYPE type;
    [Header("初期位置")]           public Vector3 position;
}

public enum ENEMY_TYPE
{ 
    ENEMY_1,
    ENEMY_2,
    MAX_ENEMY
}


public enum BOSS_TYPE
{ 
    BOSS_1,
    BOSS_2,
    BOSS_3,
    BOSS_4,
    BOSS_4P2,
    MAX_BOSS,
}



