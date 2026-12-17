using System;
using Unity.VisualScripting;
using UnityEngine;
using System.Runtime.InteropServices.WindowsRuntime;
using Random = UnityEngine.Random;
using UnityEngine.EventSystems;
using JetBrains.Annotations;
using System.Net;

/// <summary>
/// アイテムを出したい床にセットする
/// 詳細に設定したい場合は別途オブジェクトを作成してセットすること
/// </summary>
public class ItemFactory : MonoBehaviour
{
    [SerializeField]
    [Tooltip("カードを固定の位置に出しますか")]private bool isFix;// カードが固定の位置に出るかどうか、true:コンポーネントの位置に生成される

    private TurnManager turnManager;
    private ItemManager itemManager;
    private float maxX;
    private float minX;

    private float spawnHeight = -1.5f;// 生成の高さ
    [SerializeField]
    private Vector3 itemPosition;// アイテムを生成する場所

    private ItemCard itemCard;// 生成したカード

    private bool isItemSet;// アイテムがすでに存在しているか true:ある

    
    private float ITEM_TIME=2.0f;// アイテム再生成の時間

    private float itemTimer;// アイテムが生成されるまでのタイマー

    [Serializable]
    private struct RarityFlags
    {
        [Tooltip("チェックをつけると生成される")]
        public bool isRare_1;
        public bool isRare_2;
        public bool isRare_3;
        public bool isRare_4;

        // 1〜4の数字でチェック状態を取得できるようにする
        public bool this[int rarity] => rarity switch
        {
            1 => isRare_1,
            2 => isRare_2,
            3 => isRare_3,
            4 => isRare_4,
            _ => false
        };
    }

    [Header("生成するカードのレア度")]
    [SerializeField] private RarityFlags rarityFlags;

    void Start()
    {
        itemManager = FindAnyObjectByType<ItemManager>();
        turnManager = FindAnyObjectByType<TurnManager>();

        itemPosition = new Vector3(transform.position.x, transform.position.y-spawnHeight, transform.position.z);

        Vector2 size = transform.lossyScale;

        maxX = itemPosition.x + size.x / 2;
        minX = itemPosition.x - size.x / 2;
        isItemSet = false;
        itemTimer = ITEM_TIME;
    }

    void Update()
    {
        if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN)
        {
            if (!isItemSet)
            {
                itemTimer -= Time.deltaTime;

                if (itemTimer <= 0)
                {
                    if (!isFix)
                    {
                        itemPosition = CreateItemOver();// 固定されていない時はランダムな場所をとる
                    }

                    //カードを生成する
                    CardRarity.RARE_TYPE type = CardRaritySet();
                    itemCard = itemManager.ItemCardCreator(itemPosition, type, transform);
                    isItemSet = true;
                    itemTimer = ITEM_TIME;
                }


            }
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (!isFix)
            {
                itemPosition = CreateItemOver();
            }


            CardRarity.RARE_TYPE type = CardRaritySet();
            itemManager.ItemCardCreator(itemPosition, type, transform);
        }

        if(!itemCard)
        {
            isItemSet = false;
        }

    }

    /// <summary>
    /// 床全体のランダムな場所を返す
    /// </summary>
    private Vector3 CreateItemOver()
    { 
        float itemX = Random.Range(minX, maxX);
        Vector3 position = new Vector3(itemX, transform.position.y-spawnHeight, transform.position.z);
        return position;
    }

    /// <summary>
    /// レアリティを中から決める
    /// </summary>
    /// <returns></returns>
    private CardRarity.RARE_TYPE CardRaritySet()
    {

        int rare = Random.Range(0, ((int)CardRarity.RARE_TYPE.MAX_RARE));

        if (!rarityFlags[rare])
        {
            CardRaritySet();
        }

        return (CardRarity.RARE_TYPE)rare;
    }

    /// <summary>
    /// 生成したアイテムの位置を調整する
    /// 例：動く床など
    /// </summary>
    /// <returns></returns>
    private bool SetItemPos(float posX)
    {
        if(isItemSet)
        {
            itemCard.transform.position = new Vector3(posX, itemCard.transform.position.y, itemCard.transform.position.z);
            return true;
        }

        return false;
    }
}
