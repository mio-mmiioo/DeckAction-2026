using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// アイテムの生成や、管理をするクラス
/// </summary>
public class ItemManager : MonoBehaviour
{

    [Tooltip("アイテムカードのプレハブを設定してください")]
    [SerializeField] private ItemCard itemCard;

    [Tooltip("プレイヤーのポジションを設定してください")]
    [SerializeField] private Transform playerTransform;// プレイヤーの位置

    [SerializeField] private List<ItemCard> itemCardList = new List<ItemCard>(); // フィールド上にあるアイテムのリスト

    [SerializeField] private float itemSpawnTimer; // アイテムが出現するまでのタイマー

    private int maxItem; // フィール上にあるアイテムの最大数

    private TurnManager turnManager;

    private List<ItemCard> item=new List<ItemCard>();

    void Start()
    {
        maxItem = 4;

        turnManager = FindAnyObjectByType<TurnManager>();


        Vector3 bottomLeft = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, Camera.main.nearClipPlane));
        Vector3 topRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, Camera.main.nearClipPlane));



    }

    void Update()
    {
        // 攻撃ターンじゃないときのみ生成する 攻撃ターンになったらリストを空にする
        if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            for (int i = 0; i < itemCardList.Count; i++)
            {
                Destroy(itemCardList[i].gameObject);
                itemCardList.RemoveAt(i);
            }
        }
       
        //アイテムカードにnullがあったら消す
        itemCardList.RemoveAll(item => item == null);

    }

    /// <summary>
    /// アイテムカードの生成をする関数
    /// </summary>
    public void ItemCardCreator(Vector3 pos, CardRarity.RARE_TYPE type, Transform transform)
    {
        // アイテムを生成してリストに入れる
        ItemCard item = Instantiate(itemCard, pos, Quaternion.identity);
        item.Initialize(type);
        itemCardList.Add(item);
        return;

    }
}

    