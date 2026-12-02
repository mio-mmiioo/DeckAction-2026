using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectCardSet : MonoBehaviour
{
    private TextMeshProUGUI abilityText;

    [SerializeField ]private CardAbilityTable cardAbilityTable;

    [SerializeField] private BaseCard baseCard;

    private Vector2 originalPosition;

    private float dawnHeight;


    void Start()
    {
        dawnHeight=-Screen.height/2;
    }

    void Update()
    {
        
    }

    /// <summary>
    /// カードを登録する
    /// </summary>
    /// <param name="cardParameterData"></param>
    public void CardSet(CardParameterData cardParameterData)
    {
        BaseCard obj = Instantiate(baseCard, transform, false);
        obj.Initialize(cardParameterData);
        SetAbilityText(cardParameterData.cardRarity, cardParameterData.cardAbility);
        
    }

    private void SetAbilityText(int rarity,int ability)
    {
        abilityText = GetComponentInChildren<TextMeshProUGUI>();
        abilityText.text = cardAbilityTable.CardAbilityList[rarity].CardAbilities[ability].explation; ;
    }

}
