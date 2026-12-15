using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBallManager : MonoBehaviour
{
    [Serializable] public struct FireInfo
    {
        public Vector3 scale; // 大きさ
        public float chaseTime; // 追跡時間
        public float moveSpeed; // 移動速度
        public float rotateSpeed; // 回転速度、値が小さいほど大きく曲がる
    }

    [Tooltip("FireBallのPrefabを設定してください")]
    [SerializeField] private GameObject fireBallPrefab;

    [Tooltip("公転させる時間")]
    [SerializeField] private float orbitTime = 20.0f;

    [Tooltip("回転させる火の玉の数")]
    [SerializeField] private int maxFireBall = 4;

    [Tooltip("火の玉を発射する間隔")]
    [SerializeField] private float launchIntervalTime = 0.5f;

    [Header("各攻撃に使用する火の情報をセットしてください")]
    [SerializeField] FireInfo fireInfo1 = new FireInfo();
    [Tooltip("火の玉が生成される位置")]
    [SerializeField] private Vector3 createPosition;
    [SerializeField] FireInfo fireInfo2 = new FireInfo();
    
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

    public void CreateFireBall2()
    {
        StartCoroutine(FireBall2());
    }

    private IEnumerator FireBall1()
    {
        Vector3 enemyPosition = transform.parent.position;
        Vector3 spawnPosition = createPosition;
        if (enemyPosition.x > 0.0f)
        {
            Vector3 tmp = new Vector3(-createPosition.x, createPosition.y, createPosition.z);
            spawnPosition = tmp;
        }
        spawnPosition = spawnPosition + enemyPosition;

        // 火の玉を生成する
        GameObject fireBall = Instantiate(fireBallPrefab, spawnPosition, Quaternion.identity);
        fireBall.GetComponent<FireBall>().SetManager(this);
        fireBalls.Add(fireBall);

        // 飛ばす方向を指定する
        Vector2 direction = ((Vector2)player.position - (Vector2)spawnPosition).normalized;
        fireBall.GetComponent<FireBall>().Init(direction);
        fireBall.GetComponent<FireBall>().SetFireInfo(fireInfo1);
        fireBall.GetComponent<FireBall>().Launched();
        

        // 火の玉の追跡時間が有効な間、プレイヤーの座標を渡す
        while (fireBalls.Count > 0)
        {
            for (int count = 0; count < fireBalls.Count; count++)
            {
                if (fireBalls[count].GetComponent<FireBall>().GetChaseTimer() > 0.0f)
                {
                    fireBalls[count].GetComponent<FireBall>().SetPlayerPosition(player.position);
                }
            }
            yield return null;
        }
    }

    private IEnumerator FireBall2()
    {
        float timer = orbitTime;
        Vector3 spawnPosition = new Vector3(0.0f, 0.0f, 0.0f);
        // 火の玉を生成する
        float angle = 0.0f;
        for (int count = 0; count < maxFireBall; count++)
        {
            GameObject fireBall = Instantiate(fireBallPrefab, spawnPosition, Quaternion.identity);
            fireBall.GetComponent<FireBall>().SetManager(this);
            fireBalls.Add(fireBall);
            fireBalls[count].GetComponent<FireBall>().SetFireInfo(fireInfo2);
            fireBalls[count].GetComponent<FireBallOrbit>().SetManager(this);
            angle = (360.0f / maxFireBall) * count; // 角度を計算
            fireBalls[count].GetComponent<FireBallOrbit>().SetAngle(angle);
            fireBalls[count].GetComponent<FireBallOrbit>().Init();
        }

        // 一定時間敵の周りで回転させる
        while (timer > 0.0f && fireBalls.Count > 0)
        {
            timer -= Time.deltaTime;
            for (int count = 0; count < maxFireBall; count++)
            {
                fireBalls[count].GetComponent<FireBallOrbit>().Orbit();
            }
            yield return null;
        }

        int launchedCount = 0;
        float intervalTimer = launchIntervalTime;
        while (true)
        {
            intervalTimer -= Time.deltaTime;
            if (intervalTimer <= 0.0f)
            {
                // 飛ばす方向を指定する
                Vector2 pos = fireBalls[launchedCount].GetComponent<Transform>().position;
                Vector2 direction = ((Vector2)player.position - pos).normalized;
                fireBalls[launchedCount].GetComponent<FireBall>().Init(direction);
                fireBalls[launchedCount].GetComponent<FireBall>().Launched();

                launchedCount += 1;
                intervalTimer += launchIntervalTime;
            }

            if (launchedCount == maxFireBall)
            {
                break;
            }

            yield return null;
        }

        // 火の玉の追跡時間が有効な間、プレイヤーの座標を渡す
        while (fireBalls.Count > 0)
        {
            for (int count = 0; count < fireBalls.Count; count++)
            {
                if (fireBalls[count].GetComponent<FireBall>().GetChaseTimer() > 0.0f)
                {
                    fireBalls[count].GetComponent<FireBall>().SetPlayerPosition(player.position);
                }
            }
            yield return null;
        }
    }

    public void RemoveFireBall(GameObject fireBall)
    {
        fireBalls.Remove(fireBall);
    }

    public int GetFireBallCount()
    {
        return fireBalls.Count;
    }

    public void DestroyFireBall()
    {
        //if (fireBalls.Count <= 0)
        //{
        //    return;
        //}

        //while (true)
        //{
        //    Destroy(fireBalls[0]);
        //    if (fireBalls.Count == 0)
        //    {
        //        break;
        //    }
        //}

    }
}
