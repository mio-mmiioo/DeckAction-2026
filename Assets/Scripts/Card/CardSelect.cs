using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static Unity.VisualScripting.Metadata;

/// <summary>
/// 拾ったカードを選ぶ
/// </summary>

public class CardSelect : MonoBehaviour
{

    private BaseCard baseCard;
    private CardManager cardManager;
    private CardCreator cardCreator; 

    private TurnManager turnManager;

    private Image curtain;// カード選択中のカーテン

    private bool isSelectTurn = false;
    public int enemyTurnDrawCard;// 敵ターンで引くカードの枚数

    [SerializeField] List<RectTransform> panelList=new List<RectTransform>();// カードを表示するパネルのリスト

    [SerializeField] private CardAbilityTable cardAbilityTable;

    private bool isSetCard;

    private bool isPanelSet;

    private int panelCount;

    private float setTimer;

    private float SET_TIME=0.1f;//パネルが上から降ってくる秒数

    void Start()
    {
        turnManager = FindAnyObjectByType<TurnManager>();
        cardManager=FindAnyObjectByType<CardManager>();
        cardCreator= FindAnyObjectByType<CardCreator>();
        curtain = GetComponent<Image>();
        curtain.enabled = false;
        foreach (RectTransform child in transform)
        {
            panelList.Add(child);
        }
        setTimer = SET_TIME;
        isSetCard = false;
    }

    
    void Update()
    {
        if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN && isSelectTurn)
        {
            curtain.enabled = true;

            
            if (!isSetCard)
            {
                isSetCard = CreateSelectCard();
            }
            else
            {
                isSetCard = CheckSelectCard();
            }

            if (panelCount < panelList.Count)
            {
                SetPanelPos(panelCount,isSetCard);
            }


            if (enemyTurnDrawCard <= 0 && !isSetCard)
            {
                curtain.enabled = false;
                isSelectTurn = false;
            }


        }
        else if (turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN)
        {
            isSelectTurn = true;
            isPanelSet = false;
        }

        if(Input.GetKeyDown(KeyCode.J)&&!isSetCard)
        {
            enemyTurnDrawCard++;
            CreateSelectCard();
            isSelectTurn = true;
            curtain.enabled = true;
            isSetCard = true;
        }


    }

    private bool CreateSelectCard()
    {
        if (enemyTurnDrawCard > 0)
        {
            for (int i = 0; i < 3; i++)
            {
                BaseCard obj = cardCreator.CreateCard(panelList[i]);
                obj.isSelectTime = true;
                obj.SelectScale();
                CreateSelectText(i);
            }
            return true;
        }

        return false;
    }

    private void CreateSelectText(int i)
    {
        TextMeshProUGUI text = panelList[i].GetComponentInChildren<TextMeshProUGUI>();
        CardParameterData data = panelList[i].GetComponentInChildren<BaseCard>().GetCardParameter();
        text.text= cardAbilityTable.CardAbilityList[data.cardRarity].CardAbilities[data.cardAbility].explation;
    }


    private void DestroySelectCard()
    {
        for (int i = 0; i < panelList.Count; i++)
        {
            panelList[i].GetComponent<SelectPanel>().isSelectTurn=false;
            BaseCard selectCard = panelList[i].GetComponentInChildren<BaseCard>();
            if (selectCard != null)
            {
                Destroy(selectCard.gameObject);
            }
        }
        panelCount = 0;
    }

    private bool CheckSelectCard()
    {
        if(enemyTurnDrawCard>=0)
        {
            for (int i = 0; i < panelList.Count; i++)
            {
                BaseCard selectCard = panelList[i].GetComponentInChildren<BaseCard>();
                if (selectCard.isSelect&&selectCard)
                {
                    selectCard.isSelectTime = false;
                    selectCard.HandScale();
                    cardManager.AddHands(selectCard);
                    DestroySelectCard();
                    enemyTurnDrawCard--;
                    return false;
                }
            }
        }

        return true;
    }

    private void SetPanelPos(int i,bool enable)
    {
        setTimer -= Time.deltaTime;
        if (setTimer < 0)
        {
            panelList[i].GetComponent<SelectPanel>().isSelectTurn = enable;
            panelCount++;
            setTimer = SET_TIME;
        }
        
    }
}
