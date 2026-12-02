using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordManager : MonoBehaviour
{
    [Tooltip("剣のプレハブを設定してください")]
    [SerializeField] private GameObject swordPrefab;

    [SerializeField] private float angleRange = 120.0f;

    Vector3 viewportPosition; // 剣生成の中心の位置
    private const float CENTER_X = 0.5f; // 画面に対するxの割合
    private const float TOP_Y = 0.5f; // 画面に対するyの割合

    private const int MAX_SWORD_COUNT = 7; // 剣の本数
    private const float LAUNCH_INTERVAL = 0.8f; // 剣を回転開始し、次の剣を回転開始するまでの時間
    private const float CREATE_INTERVAL = 0.1f; // 剣を生成する間隔


    private float launchIntervalTimer = 0.0f;
    private List<GameObject> swords = new List<GameObject>(); // 剣の発射までを管理する

    void Start()
    {
        viewportPosition = Camera.main.ViewportToWorldPoint(new Vector3(CENTER_X, TOP_Y, 0.0f));
    }

    void Update()
    {

    }

    public void CreateSword()
    {
        // 剣を生成する処理
        StartCoroutine(SwordAttack());
    }

    private IEnumerator SwordAttack()
    {
        Transform player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        
        // 剣を生成する
        for (int count = 0; count < MAX_SWORD_COUNT; count++)
        {
            float angle = -angleRange / 2.0f + angleRange / (MAX_SWORD_COUNT - 1) * count + 90.0f;
            float rad = angle * Mathf.Deg2Rad;

            Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * 3.0f;
            Vector2 spawnPosition = (Vector2)viewportPosition + offset;
            GameObject sword = Instantiate(swordPrefab, spawnPosition, Quaternion.identity);
            sword.GetComponent<Sword>().SetManager(this); // 剣単体に、管理者を伝える
            swords.Add(sword);

            yield return new WaitForSeconds(CREATE_INTERVAL);
        }

        List<GameObject> launchList = new List<GameObject>(swords);
        
        // 剣を飛ばす順番を決める
        for (int count = 0; count < launchList.Count; count++)
        {
            int randomIndex = Random.Range(0, launchList.Count);
            GameObject tmp = launchList[count];
            launchList[count] = launchList[randomIndex];
            launchList[randomIndex] = tmp;
        }

        int launchCount = 0; // 発射準備したカウント
        int launchedCount = 0; // 発射完了したカウント

        // 剣を回転させて飛ばす
        while (launchedCount < MAX_SWORD_COUNT)
        {
            launchIntervalTimer -= Time.deltaTime;

            // 剣を時間経過で回転開始させる
            if (launchIntervalTimer < 0.0f && launchCount < MAX_SWORD_COUNT)
            {
                Sword s = launchList[launchCount].GetComponent<Sword>();
                s.SetStartRotation();
                launchCount += 1;
                launchIntervalTimer += LAUNCH_INTERVAL;
            }

            // 回転可能なものから飛ばす処理を呼ぶ
            foreach (GameObject sword in launchList)
            {
                if (sword != null)
                {
                    Sword s = sword.GetComponent<Sword>();
                    if (s.GetCanLaunchSword() == true)
                    {
                        s.LaunchSword(player.position);
                        launchedCount += 1;
                    }
                }
            }

            yield return null;
        }
        //// 生成した剣をランダムに発射
        //while(launchList.Count > 0)
        //{
        //    int randomIndex = Random.Range(0, launchList.Count);
        //    GameObject selectedSword = launchList[randomIndex];
        //    launchList.RemoveAt(randomIndex);
        //    if (selectedSword != null)
        //    {
        //        Sword s = selectedSword.GetComponent<Sword>();
        //        s.LaunchSword(player.position); // プレイヤーのいる場所へ飛ばす
        //    }
        //    yield return new WaitForSeconds(LAUNCH_INTERVAL);
        //}
    }

    /// <summary>
    /// 削除するswrodをリストから取り除く
    /// </summary>
    /// <param name="sword">削除するsword</param>
    public void RemoveSword(GameObject sword)
    {
        swords.Remove(sword);
    }

    public int GetSwords()
    {
        return swords.Count;
    }
}
