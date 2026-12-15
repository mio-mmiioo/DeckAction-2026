using System.Collections.Generic;
using UnityEngine;

public class Boss2EnemyManager : MonoBehaviour
{
    [Tooltip("EnemyBのプレハブを設定してください")]
    [SerializeField] private GameObject enemyBPrefab;

    [Header("敵の生成位置")]
    [SerializeField] private Vector3 createPos1 = new Vector3( 1.0f,  1.0f, 1.0f);
    [SerializeField] private Vector3 createPos2 = new Vector3(-1.0f, -1.0f, 1.0f);
    [SerializeField] private Vector3 target1 = new Vector3(6.0f, 3.0f, 0.0f);
    [SerializeField] private Vector3 target2 = new Vector3(-6.0f, 3.0f, 0.0f);

    private List<GameObject> enemies = new List<GameObject>(); // 生成した敵を管理する

    /// <summary>
    /// 敵を生成する
    /// </summary>
    public void CreateEnemyB()
    {
        //Transform parent = GetComponentInParent<Boss2>().transform.parent;
        GameObject obj = Instantiate(enemyBPrefab, transform.parent.position + createPos1, Quaternion.identity);
        enemies.Add(obj);
        obj = Instantiate(enemyBPrefab, transform.parent.position + createPos2, Quaternion.identity);
        enemies.Add(obj);
    }

    /// <summary>
    /// 生成した敵を動かす
    /// </summary>
    public void MoveEnemyB()
    {
        enemies[0].GetComponent<EnemyFloat>().Move3(target1, enemies[0].transform.position);
        enemies[1].GetComponent<EnemyFloat>().Move3(target2, enemies[1].transform.position);
    }

    public void AttackEnemyB()
    {
        enemies[0].GetComponent<EnemyB>().Attack1();
        enemies[1].GetComponent<EnemyB>().Attack1();
    }

    /// <summary>
    /// 管理しているすべての敵を削除する
    /// </summary>
    public void DestroyEnemies()
    {
        //if (enemies.Count <= 0)
        //{
        //    return;
        //}

        //while (true)
        //{
        //    Destroy(enemies[0]);
        //    if (enemies.Count == 0)
        //    {
        //        break;
        //    }
        //}
    }

    public bool GetIsEndEnemyMove()
    {
        bool ret = false;
        if (enemies[0].GetComponent<EnemyFloat>().GetIsIdleMove() == true)
        {
            ret = true;
        }

        return ret;
    }
}
