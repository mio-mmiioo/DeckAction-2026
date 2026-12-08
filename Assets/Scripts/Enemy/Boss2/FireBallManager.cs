using NUnit.Framework;
using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBallManager : MonoBehaviour
{
    [Tooltip("FireBallのPrefabを設定してください")]
    [SerializeField] private GameObject fireBallPrefab;
    
    private Transform player;
    private List<GameObject> fireBalls = new List<GameObject>();

    private void Start()
    {
        player = FindAnyObjectByType<Player>().GetComponent<Transform>();
    }

    public void CreateFireBall1()
    {
        StartCoroutine(FireBall1());
    }

    private IEnumerator FireBall1()
    {
        Vector3 spawnPosition = new Vector3(0.0f, 0.0f, 0.0f);
        // 火の玉を生成する
        GameObject fireBall = Instantiate(fireBallPrefab, spawnPosition, Quaternion.identity);
        fireBall.GetComponent<FireBall>().SetManager(this);
        fireBalls.Add(fireBall);

        // 最初の生成の方向を指定する
        Vector2 direction = ((Vector2)player.position - (Vector2)spawnPosition).normalized;
        fireBall.GetComponent<FireBall>().Init(direction);
        

        // 火の玉の追跡時間が有効な間、プレイヤーの座標を渡す
        while (fireBalls.Count > 0)
        {
            fireBall.GetComponent<FireBall>().SetPosition(player.position);
            yield return null;
        }
    }

    public void RemoveFireBall(GameObject fireBall)
    {
        fireBalls.Remove(fireBall);
    }
}
