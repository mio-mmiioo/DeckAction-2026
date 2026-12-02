using System.Linq;
using UnityEngine;

/// <summary>
/// カードを作成するクラス
/// </summary>
public class CardCreator : MonoBehaviour
{
    [Tooltip("カード情報のデーターベース")]
    [SerializeField] CardDataBase cardDataBase;

    [Tooltip("アビリティ情報のデータベース")]
    [SerializeField] CardAbilityTable cardAbilityTable;

    [Tooltip("BaseCardのプレハブ")]
    [SerializeField] private BaseCard baseCard;

    private CardParameterData cardParameterData = new CardParameterData();

    // カードのパラメーターの確率用の変数
    private float[] cardPopRate;// カードの出現率

    private float[] cardRarityRate = { 55, 30, 10, 5 };// カードのレアリティの出現率

    private float maxRate;// カードの出現率の最大値

    private float maxRarityRate;// カードのレアリティの出現率の最大値


    void Start()
    {
        CalculationCardRarity();
        CalculationCardRate();

    }


    void Update()
    {
        
    }


    /// <summary>
    /// カードのパラメーターを決める
    /// </summary>
    public CardParameterData GetCardParametor()
    {
        cardParameterData.cardType = DetermineCardType();
        cardParameterData.cardDamage = SetCardRandomDamage(cardParameterData.cardType);
        cardParameterData.cardRarity = DetermineCardRarity();
        cardParameterData.cardAbility = DetermineCardAbility(cardParameterData.cardType, cardParameterData.cardRarity);
        return cardParameterData;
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
        int random = Random.Range(0, cardAbilityTable.CardAbilityList[cardRarity].CardAbilities.Count());
        if (cardType != 1)
        {
            if (random == 2)
            {
                DetermineCardAbility(cardType, cardRarity);
            }
        }
        return random;
    }


}
