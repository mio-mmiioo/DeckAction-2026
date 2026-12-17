using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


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
    private Queue<CardRarity.RARE_TYPE> pickCardQueue = new Queue<CardRarity.RARE_TYPE>();// 敵ターンで拾ったカード

    [SerializeField] private List<RectTransform> panelList=new List<RectTransform>();// カードを表示するパネルのリスト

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


            if (pickCardQueue.Count <= 0 && !isSetCard)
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
            SetQueue(CardRarity.RARE_TYPE.RARE_1);
            CreateSelectCard();
            isSelectTurn = true;
            curtain.enabled = true;
            isSetCard = true;
        }


    }

    private bool CreateSelectCard()
    {
        if (pickCardQueue.Count > 0)
        {
            CardRarity.RARE_TYPE type = pickCardQueue.Dequeue();
            for (int i = 0; i < 3; i++)
            {
                BaseCard obj = cardCreator.CreateCard(panelList[i],type);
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
        text.text= cardAbilityTable.CardAbilityList[(int)data.cardRarity].CardAbilities[data.cardAbility].explation;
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
        for (int i = 0; i < panelList.Count; i++)
        {
            BaseCard selectCard = panelList[i].GetComponentInChildren<BaseCard>();
            if (selectCard.isSelect && selectCard)
            {
                selectCard.isSelectTime = false;
                selectCard.HandScale();
                cardManager.AddHands(selectCard);
                DestroySelectCard();
                return false;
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

    public void SetQueue(CardRarity.RARE_TYPE type)
    {
        pickCardQueue.Enqueue(type);
    }
}
