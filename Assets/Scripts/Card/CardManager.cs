using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;


public class CardManager : MonoBehaviour
{ 
    [Tooltip("プレイヤーの手札のTransform")]
    [SerializeField] private Transform playerHand;

    [Tooltip("使用したカードの表示領域")]
    [SerializeField] GameObject useCardView;

    List<BaseCard> hands = new List<BaseCard>();// プレイヤーの手札のリスト
    [SerializeField]List<BaseCard> useCards = new List<BaseCard>();// 使用済みカードのリスト

    [Tooltip("手札の最大枚数")]
    [SerializeField] private int maxHands;

    private int labelCount; //カードの仮の数字

    private int MAX_USE_CARD=4; //カードを同時に使える最大枚数

    private HandsSort handsSort;// プレイヤーの手札を並べる

    [HideInInspector] public bool isAllPhysical;//手札がすべて物理の時 true
    [HideInInspector] public bool isAllMagic;//手札がすべて魔法の時 true

    private TurnManager turnManager;
    private bool turnStart;
    private bool isSelectTime;
    private CardCreator cardCreator;

    /// <summary>
    /// 変数の初期化
    /// </summary>
    void Start()
    {
        maxHands = 4;
        labelCount = 1;
        handsSort = GetComponent<HandsSort>();
        Debug.Log("CardManager OK");

        turnManager = FindAnyObjectByType<TurnManager>();
    }

    /// <summary>
    /// カードの状態を確認する
    /// </summary>
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.U))
        {
            //AddHands(1, false);
        }


        if (!isSelectTime)
        {
            // 手札の状態を確認するfor文
            for (int i = 0; i < hands.Count; i++)
            {
                // カードが使用されたの場合の処理
                if (hands[i].isUsed)
                {
                    if (useCards.Count < MAX_USE_CARD)
                    {
                        useCards.Add(hands[i]);
                        hands[i].transform.SetParent(useCardView.transform, false);
                        hands.RemoveAt(i);
                        CardSort();
                    }
                    else
                    {
                        hands[i].isUsed = false;
                    }
                }

            }

            for (int i = 0; i < useCards.Count; i++)
            {
                if (!useCards[i].isUsed)
                {
                    hands.Add(useCards[i]);
                    useCards[i].transform.SetParent(this.transform);
                    useCards.RemoveAt(i);
                }
            }
        }




        if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN && turnStart)
        {
            turnStart = false;
            DestroyHands();
            //enemyTurnDrawCard = 0;
        }
        else if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN)
        {
            turnStart = true;
        }
        else if(turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            CardSort();
        }

    }

    /// <summary>
    /// 基本的な手札の増加関数　
    /// value 増やしたい手札の枚数 
    /// trash 捨てたことでのドローかどうか true:捨てたことでのドロー false:通常のドロー
    /// </summary>
    /// <param name="value"></param>

    public void AddHands(BaseCard card)
    {
        hands.Add(card);
        card.transform.SetParent(playerHand, false);
        CardSort();
    }

    

    /// <summary>
    /// 使用されたキューの先頭のカードIDを取り出す関数
    /// 0は失敗
    /// </summary>
    /// <returns></returns>
    public CardParameterData GetUseCard()
    {
        CardParameterData param=new CardParameterData(0,0,0,0);
        if (useCards.Count != 0)
        {
            BaseCard card = useCards[0];
            useCards.RemoveAt(0);

            param = card.GetCardParameter();

            Destroy(card.gameObject);
            return param;
        }


        return param;

    }


    /// <summary>
    /// 手札のリストをソートして表示もソートする
    /// </summary>
    private void CardSort()
    {
        hands.Sort((x, y) => x.cardID - y.cardID);

        handsSort.CardViewSortMedian(hands);
    }

    /// <summary>
    /// 使用中のカードを手札に戻す
    /// 攻撃途中で敵が倒れた時に使用
    /// </summary>
    public void UseCardReturn()
    {
        for(int i=0;i<useCards.Count;i++)
        {
            CardParameterData cardParameterData;
            cardParameterData = GetUseCard();
            BaseCard baseCard = cardCreator.CreateCard(this.transform, cardParameterData);
            hands.Add(baseCard);
            CardSort();
        }
    }

   private void DestroyHands()
    {
        for(int i = hands.Count - 1; i >= 0; i--)
        {
            Destroy(hands[i].gameObject);
            hands.RemoveAt(i);
        }
    }

    public int GetUseCardCount()
    {
        return useCards.Count;
    }

    public void AddCardTypeSet(CardType cardType)
    {
        //BaseCard obj = cardCreator.AddCardTypeSet(cardType);
        //AddHands(obj);
    }

}


