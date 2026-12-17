
using UnityEngine;

/// <summary>
/// カードを生成するクラス
/// </summary>
public class CardCreator : MonoBehaviour
{
    [Tooltip("カード情報のデーターベース")]
    [SerializeField] CardDataBase cardDataBase;

    [Tooltip("アビリティ情報のデータベース")]
    [SerializeField] CardAbilityTable cardAbilityTable;

    [Tooltip("BaseCardのプレハブ")]
    [SerializeField] private BaseCard baseCard;

    CardParameterData cardParameterData;

    // カードのパラメーターの確率用の変数
    private float[] cardPopRate;// カードの出現率

    private float[] cardRarityRate = { 55, 30, 10, 5 };// カードのレアリティの出現率

    [SerializeField]
    private float maxRarityRate;// カードのレアリティの最大値

    private float maxRate;


    void Start()
    {
        CalculationCardRarity();
        CalculationCardRate();
    }

    
    void Update()
    {
        
    }

    /// <summary>
    /// ランダムなカードを生成する
    /// </summary>
    /// <param name="transform"></param>
    /// <returns></returns>
    public BaseCard CreateCard(RectTransform transform)
    {
        BaseCard obj = Instantiate(baseCard, transform, false);
        cardParameterData = SetCardParametor();
        obj.Initialize(cardParameterData);
        return obj;
    }

    public BaseCard CreateCard(Transform transform)
    {
        BaseCard obj = Instantiate(baseCard, transform, false);
        cardParameterData = SetCardParametor();
        obj.Initialize(cardParameterData);
        return obj;
    }


    public BaseCard CreateCard(Transform transform,CardParameterData cardParameter)
    {
        BaseCard obj = Instantiate(baseCard, transform, false);
        obj.Initialize(cardParameter);
        return obj;
    }

    /// <summary>
    /// レア度を指定して生成する
    /// </summary>
    /// <param name="transform"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    public BaseCard CreateCard(RectTransform transform,CardRarity.RARE_TYPE type)
    {
        BaseCard obj = Instantiate(baseCard, transform, false);
        cardParameterData = SetCardParametor(type);
        obj.Initialize(cardParameterData);
        return obj;
    }


    /// <summary>
    /// カードのパラメーターを決める
    /// </summary>
    private CardParameterData   SetCardParametor()
    {
        CardParameterData data=new CardParameterData();
        data.cardType = DetermineCardType();
        data.cardDamage = SetCardRandomDamage(data.cardType);
        data.cardRarity = (CardRarity.RARE_TYPE)DetermineCardRarity();
        data.cardAbility = DetermineCardAbility(data.cardType, (int)data.cardRarity);
        return data;
    }

    /// <summary>
    /// レア度指定
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private CardParameterData SetCardParametor(CardRarity.RARE_TYPE type)
    {
        CardParameterData data = new CardParameterData();
        data.cardType = DetermineCardType();
        data.cardDamage = SetCardRandomDamage(data.cardType);
        data.cardRarity = type;
        data.cardAbility = DetermineCardAbility(data.cardType, (int)data.cardRarity);
        return data;
    }


    /// <summary>
    /// カードタイプの確率を事前に計算する
    /// </summary>
    private void CalculationCardRate()
    {
        maxRate = 0;
        cardPopRate = new float[cardDataBase.CardData.Count - 1];
        for (int i = 1; i < cardDataBase.CardData.Count; i++)
        {
            maxRate += cardDataBase.CardData[i].rate;
            cardPopRate[i - 1] = maxRate;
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
                return i + 1;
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
    private int DetermineCardAbility(int cardType, int cardRarity)
    {
        int random = Random.Range(0, cardAbilityTable.CardAbilityList[cardRarity].CardAbilities.Count);
        if (cardType != 1)
        {
            if (random == 2)
            {
                DetermineCardAbility(cardType, cardRarity);
            }
        }
        return random;
    }

    /// <summary>
    /// カードタイプを指定して生成する
    /// </summary>
    /// <param name="i"></param>
    public BaseCard AddCardTypeSet(CardType i)
    {
        BaseCard obj = new BaseCard();
        cardParameterData.cardType = (int)i;
        cardParameterData.cardDamage = SetCardRandomDamage(cardParameterData.cardType);
        cardParameterData.cardRarity = (CardRarity.RARE_TYPE)DetermineCardRarity();
        cardParameterData.cardAbility = DetermineCardAbility(cardParameterData.cardType, (int)cardParameterData.cardRarity);
        obj.Initialize(cardParameterData);
        return obj;
    }

}
