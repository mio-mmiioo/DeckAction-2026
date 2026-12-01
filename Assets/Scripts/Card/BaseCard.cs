using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.UI;
using JetBrains.Annotations;
using TMPro;

/// <summary>
/// BaseCardクラス。基本的なカードの挙動を定義するクラス。
/// </summary>

public class BaseCard : MonoBehaviour, IDragHandler,IBeginDragHandler,IEndDragHandler,IPointerClickHandler,IPointerEnterHandler,IPointerExitHandler
{

    // カードの状態を表すフラグ

    [Tooltip("//カードが使用済みかどうか true:使用 false:不使用")]
    public bool isUsed;

    [Tooltip("常に存在するカードかどうか true:存在する false:使い切り")]
    public bool isPassive;

    [Tooltip("捨てられたかどうか true:捨ててる false:捨ててない")]
    public bool isTrash;

    [Tooltip("捨てられるかどうか true:捨てられる false:捨てられない")]
    public bool canTrash;

    [Tooltip("カードがドラッグされているかどうか true:ドラッグ中 false:ドラッグしていない")]
    public bool isDrag;

    [Tooltip("カードが選択状態かどうか true:選択中 false:未選択")]
    public bool isPick;

    private int clickCount;// クリックされた回数をカウントする

    //[HideInInspector]
    public int cardID;//カードの種類を決定するID

    
    // カードの配置を記憶しておく変数
    private Vector3 localScale;// サイズ
    private Vector2 localPosition;// 位置
    private int prevSiblingIndex;// 表示順

    [SerializeField]private CardParameterData cardParameterData;// カードのパラメータを格納する構造体

    private CardEffectExplainer cardEffectExplainer;

    private TurnManager turnManager;

    private CardOut cardOut;

    private bool isEnemyTurnStart;

    private bool isTurnStart;

    private float enemyTurnHeight;

    Vector2 startPos;

    void Awake()
    {
        startPos = new Vector2(transform.position.x, transform.position.y);
        transform.position=new Vector2(startPos.x, startPos.y+100);
    }

    /// <summary>
    /// 生成時に呼ぶ関数。カードのパラメータを初期化する。
    /// </summary>
    /// <param name="data"></param>
    public void Initialize(CardParameterData data)
    {
        cardParameterData = data;
        SetCardType(cardParameterData.cardType);
    }

    /// <summary>
    /// 変数の初期化
    /// </summary>
    void Start()
    {
        isDrag = false;
        isUsed = false;
        isPassive = false;
        isTrash = false;
        isEnemyTurnStart = false;
        isTurnStart = false;
        Debug.Log("BaseCard OK");// 確認用ログ
        localScale = transform.localScale;
        turnManager = FindAnyObjectByType<TurnManager>();
        cardOut = GetComponent<CardOut>();
        //タグで説明欄を検索して取得する
        cardEffectExplainer = GameObject.FindGameObjectWithTag("Explainer").GetComponent<CardEffectExplainer>();
    }

    void Update()
    {
        // エネミーターンになった最初にカードの位置とサイズを元に戻す
        if (!isUsed && turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN && !isTurnStart)
        {
            isTurnStart = true;
            transform.localScale = localScale;
            transform.position = localPosition;
            transform.SetSiblingIndex(prevSiblingIndex);
        }

        // カードをフレームアウトさせる処理
        if (!isUsed && turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN&&!isEnemyTurnStart)
        {
            cardOut.OutCamera(gameObject);

        }

        
    }

    /// <summary>
    /// ドラッグ開始時にレイキャストの判定をオフにする
    /// </summary>
    /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!isUsed && turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            GetComponent<CanvasGroup>().blocksRaycasts = false;
            isDrag = true;
        }
    }


    /// <summary>
    /// ドラッグ中はマウスポインターと同じ座標にする
    /// </summary>
    /// <param name="eventData"></param>
    public void OnDrag(PointerEventData eventData)
    {
        if(!isUsed && turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            transform.position = eventData.position;
        }
        

    }

    /// <summary>
    /// ドラッグ終了時にカードを使用したか、初期位置に戻すかを判定し、レイキャストもオンにする
    /// </summary>
    /// <param name="eventData"></param>
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isUsed && turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            GetComponent<CanvasGroup>().blocksRaycasts = true;
            isDrag = false;
            OnPointerExit(eventData);
        }
        
    }


    /// <summary>
    /// デバッグ用破壊時のメッセージ
    /// </summary>
    void OnDestroy()
    {
        Debug.Log("BaseCard 破棄");
    }


    /// <summary>
    /// 一回のクリックで0.3秒後にダブルクリックかどうかを判定する関数
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerClick(PointerEventData eventData)
    {
        clickCount++;
        float clickTime = 0.3f;
        Invoke("OnDoubleClick", clickTime);
    }

    /// <summary>
    /// ダブルクリックされた場合にカードを使用済みにする関数
    /// </summary>
    private void OnDoubleClick()
    {
        if (!isUsed && turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            if (clickCount != 2)
            {
                clickCount = 0;
            }

            if (clickCount >= 2)
            {
                Debug.Log("カードがダブルクリックされました");
                isUsed = true;
                clickCount = 0;
            }
        }
        
    }

    /// <summary>
    ///  カードの上にマウスを乗せた時に拡大表示する
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        
        if (!isUsed && turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            localPosition = transform.position;
            Vector2 checkPos =new Vector2(localPosition.x, localPosition.y*2.0f);
            
            if (!Input.GetMouseButton(0))
            {
                transform.localScale = localScale * 1.3f;
                transform.position = checkPos;
                prevSiblingIndex = transform.GetSiblingIndex();
                transform.SetAsLastSibling();
            }

            if (cardEffectExplainer)
            {
                //マウスを乗せたとき、説明欄に情報を送る
                cardEffectExplainer.SetCardParameter(cardParameterData);
            }

        }

        
        
        
    }

    /// <summary>
    /// カードからマウスを離した時にもとに戻す
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isUsed && turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            transform.localScale = localScale;
            transform.position = localPosition;
            transform.SetSiblingIndex(prevSiblingIndex);
        }
        cardEffectExplainer.ResetCardParameter();
            
    }

    /// <summary>
    /// カードのビジュアルを決定する
    /// </summary>
    /// <param name="id"></param>
    public void SetCardType(int id)
    {
        cardID = id;

        CardVisual cardVisual = GetComponent<CardVisual>();
        cardVisual.SetCardImage(cardID);
    }

    public CardParameterData GetCardParameter()
    {
        return cardParameterData;
    }

    public void CardGoPlayer()
    {

    }


}
