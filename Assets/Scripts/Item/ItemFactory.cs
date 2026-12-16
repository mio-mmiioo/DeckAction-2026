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
/// </summary>
public class ItemFactory : MonoBehaviour
{
    private bool isItemSet;// アイテムがすでに存在しているか true:ある

    [SerializeField]
    private bool isFix;// カードが固定の位置に出るかどうか

    private BoxCollider2D collider;

    private TurnManager turnManager;
    private ItemManager itemManager;
    private float maxX;
    private float minX;

    private float spawnHeight = -1.5f;// 生成の高さ

    private Vector3 itemPosition;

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
        collider = GetComponent<BoxCollider2D>();
        itemManager = FindAnyObjectByType<ItemManager>();
        Bounds bounds= collider.bounds;
        maxX = bounds.max.x;
        minX = bounds.min.x;
        turnManager = GetComponent<TurnManager>();
    }

    void Update()
    {
        if(turnManager.GetCurrentTurn()==TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            if(!isItemSet)
            {
                if(!isFix)
                {
                    itemPosition = CreateItemOver();
                }
                

                CardRarity.RARE_TYPE type = CardRaritySet();
                itemManager.ItemCardCreator(itemPosition, type,transform);
            }
        }
    }

    /// <summary>
    /// 床全体のランダムな場所を返す
    /// </summary>
    private Vector3 CreateItemOver()
    { 
        float itemX = Random.Range(minX, maxX);
        Vector3 position = new Vector3(itemX, spawnHeight, transform.position.z);
        return position;
    }

    
    private void SetPos(Vector3 pos)
    {
        
    }

    /// <summary>
    /// レアリティを中から決める
    /// </summary>
    /// <returns></returns>
    private CardRarity.RARE_TYPE CardRaritySet()
    {
        int rare = Random.Range(0, ((int)CardRarity.RARE_TYPE.MAX_RARE) - 1);

        if (!rarityFlags[rare])
        {
            CardRaritySet();
        }
      

        return (CardRarity.RARE_TYPE)rare;
    }
}
