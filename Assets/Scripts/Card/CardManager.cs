using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;


public class CardManager : MonoBehaviour
{
    [Tooltip("カード情報のデーターベース")]
    [SerializeField] CardDataBase cardDataBase;

    [Tooltip("アビリティ情報のデータベース")]
    [SerializeField] CardAbilityTable cardAbilityTable;


    [Tooltip("BaseCardのプレハブ")]
    [SerializeField] private BaseCard baseCard;

    [Tooltip("プレイヤーの手札のTransform")]
    [SerializeField] private Transform playerHand;

    [Tooltip("使用したカードの表示領域")]
    [SerializeField] GameObject useCardView;


    List<BaseCard> hands = new List<BaseCard>();// プレイヤーの手札のリスト
    [SerializeField]List<BaseCard> useCards = new List<BaseCard>();// 使用済みカードのリスト

    [SerializeField] List<BaseCard> selectCard = new List<BaseCard>();

    [Tooltip("手札の最大枚数")]
    [SerializeField] private int maxHands;

    private int labelCount; //カードの仮の数字

    private int MAX_USE_CARD=4; //カードを同時に使える最大枚数

    private HandsSort handsSort;// プレイヤーの手札を並べる

    // カードのパラメーターの確率用の変数
    private float[] cardPopRate;// カードの出現率

    private float[] cardRarityRate = { 55, 30, 10, 5 };// カードのレアリティの出現率

    [SerializeField]
    private float maxRarityRate;// カードのレアリティの最大値

    [SerializeField]
    private Transform selectField;//選ぶ場所


    private float maxRate;

    CardParameterData cardParameterData = new CardParameterData();// カードのパラメータを格納する構造体

    [HideInInspector] public bool isAllPhysical;//手札がすべて物理の時 true
    [HideInInspector] public bool isAllMagic;//手札がすべて魔法の時 true

    public int enemyTurnDrawCard;//エネミターンの間に集めたカードの枚数。プレイヤーターン開始時にドローする

    private TurnManager turnManager;
    private bool turnStart;

    private bool isSelectTime;

    private bool isSetCard;

    /// <summary>
    /// 変数の初期化
    /// </summary>
    void Start()
    {
        CalculationCardRarity();
        CalculationCardRate();

        maxHands = 4;
        labelCount = 1;
        handsSort = GetComponent<HandsSort>();
        Debug.Log("CardManager OK");

        turnManager = FindAnyObjectByType<TurnManager>();
        enemyTurnDrawCard = 0;
        isSelectTime = false;
        isSetCard = false;
    }

    /// <summary>
    /// カードの状態を確認する
    /// </summary>
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.U))
        {
            AddHands(1, false);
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


        if (isSelectTime)
        {
            if (isSetCard)
            {
                CreateSelectCard();
            }

            isSetCard = CheckSelectCard();

            if (enemyTurnDrawCard<=0&&isSetCard)
            {
                isSelectTime = false;
            }
        }


        CardSort();

        if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN && turnStart)
        {
            turnStart = false;
            DestroyHands();
            isSetCard = true;
            isSelectTime = true;
            //enemyTurnDrawCard = 0;
        }
        else if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN)
        {
            turnStart = true;
        }

    }

    /// <summary>
    /// 基本的な手札の増加関数　
    /// value 増やしたい手札の枚数 
    /// trash 捨てたことでのドローかどうか true:捨てたことでのドロー false:通常のドロー
    /// </summary>
    /// <param name="value"></param>
    public void AddHands(int value, bool trash)
    {
        for (int i = 0; i < value; i++)
        {
            BaseCard obj = Instantiate(baseCard, playerHand, false);
            CardLabel label = obj.GetComponent<CardLabel>();
            string text = labelCount.ToString();

            SetCardParametor();
            obj.Initialize(cardParameterData);


            label.SetName(text);

            labelCount++;

            if (trash)
            {
                obj.canTrash = false;
            }
            else
            {
                obj.canTrash = true;
            }

            hands.Add(obj);
        }
        Debug.Log("CardSort呼び出し前");
        CardSort();
        Debug.Log("CardSort呼び出し後");
    }

    public void AddHands(BaseCard card)
    {
        hands.Add(card);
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
    /// カードのパラメーターを決める
    /// </summary>
    private void SetCardParametor()
    {
        cardParameterData.cardType = DetermineCardType();
        cardParameterData.cardDamage = SetCardRandomDamage(cardParameterData.cardType);
        cardParameterData.cardRarity = DetermineCardRarity();
        cardParameterData.cardAbility = DetermineCardAbility(cardParameterData.cardType, cardParameterData.cardRarity);
    }


    /// <summary>
    /// カードタイプの確率を事前に計算する
    /// </summary>
    private void CalculationCardRate()
   {
        maxRate = 0;
        cardPopRate = new float[cardDataBase.CardData.Count-1];
        for (int i = 1; i < cardDataBase.CardData.Count; i++)
        {
            maxRate += cardDataBase.CardData[i].rate;
            cardPopRate[i-1] = maxRate;
        }
    }


    /// <summary>
    /// カードのレア度を計算する
    /// </summary>
    private void CalculationCardRarity()
    {
        maxRarityRate = 0;
        for (int i = 0; i < cardRarityRate.Length; i++)
        {
            maxRarityRate += cardRarityRate[i];
            cardRarityRate[i] = maxRarityRate;
        }
    }

    /// <summary>
    /// 確率からカードタイプを決定する
    /// </summary>
    /// <returns></returns>
    private int DetermineCardType()
    {
        float random = Random.Range(0, maxRate);
        for (int i = 0; i < cardPopRate.Length; i++)
        {
            if (random < cardPopRate[i])
            {
                return i+1;
            }
        }

        return 0;
    }

    /// <summary>
    /// カードの攻撃力をランダムに決定する
    /// 最低値と最大値の間からランダムに決定する
    /// </summary>
    /// <param name="cardType"></param>
    /// <returns></returns>
    private int SetCardRandomDamage(int cardType)
    {
        int random = Random.Range(cardDataBase.CardData[cardType].minDamage, cardDataBase.CardData[cardType].maxDamage);
        return random;
    }


    /// <summary>
    /// カードのレア度を決定する
    /// </summary>
    /// <returns></returns>
    private int DetermineCardRarity()
    {
        float random = Random.Range(0, maxRarityRate);
        for (int i = 0; i < cardRarityRate.Length; i++)
        {
            if (random < cardRarityRate[i])
            {
                return i;
            }
        }
        return 0;
    }

    /// <summary>
    /// カードタイプとレアリティからアビリティをランダムで決める
    /// もし、特定のカードにしか付かない能力の時は再帰
    /// </summary>
    /// <param name="cardType"></param>
    /// <param name="cardRarity"></param>
    /// <returns></returns>
    private int DetermineCardAbility(int cardType,int cardRarity)
    {
        int random = Random.Range(0, cardAbilityTable.CardAbilityList[cardRarity].CardAbilities.Count());
        if(cardType!=1)
        {
            if(random==2)
            {
                DetermineCardAbility(cardType, cardRarity);
            }
        }
        return random;
    }

    /// <summary>
    /// 使用中のカードを手札に戻す
    /// 攻撃途中で敵が倒れた時に使用
    /// </summary>
    public void UseCardReturn()
    {
        for(int i=0;i<useCards.Count;i++)
        {
            BaseCard obj = Instantiate(baseCard, playerHand, false);
            cardParameterData = GetUseCard();
            obj.Initialize(cardParameterData);
            hands.Add(obj);
            CardSort();
        }
    }
    
    /// <summary>
    /// カードタイプを指定してドローする
    /// </summary>
    /// <param name="i"></param>
    public void AddCardTypeSet(CardType i)
    {
        BaseCard obj = Instantiate(baseCard, playerHand, false);
        cardParameterData.cardType = (int)i;
        cardParameterData.cardDamage = SetCardRandomDamage(cardParameterData.cardType);
        cardParameterData.cardRarity = DetermineCardRarity();
        cardParameterData.cardAbility = DetermineCardAbility(cardParameterData.cardType, cardParameterData.cardRarity);
        obj.Initialize(cardParameterData);
        AddHands(obj);
    }

   private void DestroyHands()
    {
        for(int i = hands.Count - 1; i >= 0; i--)
        {
            Destroy(hands[i].gameObject);
            hands.RemoveAt(i);
        }
    }

    private void DestroySelect()
    {
        for (int i =selectCard.Count-1; i>=0 ; i--)
        {
            Destroy(selectCard[i].gameObject);
            selectCard.RemoveAt(i);
            Debug.Log("削除" + i);
        }

        
        
    }

    public int GetUseCardCount()
    {
        return useCards.Count;
    }


    private void CreateSelectCard()
    {
        if(enemyTurnDrawCard>0&&selectCard.Count<=0)
        {
            for(int i=0;i<3;i++)
            {
                BaseCard obj = Instantiate(baseCard, selectField, false);
                SetCardParametor();
                obj.Initialize(cardParameterData);
                obj.isSelectTime = true;
                obj.SelectScale();
                selectCard.Add(obj);
            }
            enemyTurnDrawCard--;
        }
        

    }

    private bool CheckSelectCard()
    {
        for(int i=0;i<selectCard.Count;i++)
        {
            if (selectCard[i].isSelect)
            {
                selectCard[i].isSelectTime = false;
                selectCard[i].transform.SetParent(this.transform, false);
                AddHands(selectCard[i]);
                selectCard.RemoveAt(i);
                DestroySelect();
                return true;
            }
        }

        return false;
    }

}


