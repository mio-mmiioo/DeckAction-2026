using NUnit.Framework;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

/// <summary>
/// 拾ったカードを選ぶ
/// </summary>

public class CardSelect : MonoBehaviour
{

    private BaseCard baseCard;

    private CardManager cardManager;

    List<SelectCardSet> selectPanel = new List<SelectCardSet>();// プレイヤーの手札のリスト

    public int selectCount;//エネミターンの間に集めたカードの枚数。プレイヤーターン開始時にドローする

    UIManager uIManager;

    void Start()
    {
        GetComponentsInChildren<SelectCardSet>(selectPanel);
        uIManager= FindAnyObjectByType<UIManager>();
    }

    
    void Update()
    {
        if(selectCount>0)
        {
            CardSet();
        }
    }

   private void CardSet()
    {
        for(int i=0;i<selectPanel.Count;i++)
        {
            selectPanel[i].CardSet(FindAnyObjectByType<CardCreator>().GetCardParametor());
        }
    }

    private CardParameterData CreatSelectCard()
    {
        CardParameterData cardParameterData = new CardParameterData();
        //cardParameterData=FindAnyObjectByType<CardCreator>().
        return cardParameterData;
    }

    
}
