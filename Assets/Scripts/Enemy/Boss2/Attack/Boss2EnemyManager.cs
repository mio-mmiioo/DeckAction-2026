using System.Collections.Generic;
using UnityEngine;

public class Boss2EnemyManager : MonoBehaviour
{
    [Tooltip("EnemyBのプレハブを設定してください")]
    [SerializeField] private GameObject enemyBPrefab;

    private List<GameObject> enemies = new List<GameObject>(); // 生成した敵を管理する

    public void CreateEnemyB(Vector3 position)
    {
        Transform parent = GetComponentInParent<Boss2>().transform.parent;
        GameObject obj = Instantiate(enemyBPrefab, position, Quaternion.identity, parent);
        enemies.Add(obj);
    }

    /// <summary>
    /// 管理しているすべての敵を削除する
    /// </summary>
    public void DestroyEnemies()
    {
        if (enemies.Count <= 0)
        {
            return;
        }

        while (true)
        {
            Destroy(enemies[0]);
            if (enemies.Count == 0)
            {
                break;
            }
        }
    }
}
