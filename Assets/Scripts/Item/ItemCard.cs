using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.UI;

/// <summary>
/// エネミターン中に拾うカード
/// </summary>
public class ItemCard : MonoBehaviour
{
    private CardSelect cardSelect;

    private float DELETE_TIME = 5.0f;

    private float deleteTimer;//消去用タイマー

    private float startPos;//スタート時点でのY座標    

    private float updownSpeed;//上下の速度

    private bool isEnter;// プレイヤーと接触していたらtrue:

    private CardRarity.RARE_TYPE rareType;
    void Start()
    {
        cardSelect = FindAnyObjectByType<CardSelect>();
        deleteTimer = DELETE_TIME;
        startPos = transform.position.y;
        updownSpeed = 2.0f;
        isEnter = false;
    }

    public void Initialize(CardRarity.RARE_TYPE type)
    {
        SpriteRenderer sprite  = GetComponent<SpriteRenderer>();
        rareType = type;
        if (rareType == CardRarity.RARE_TYPE.RARE_1) 
        {
            sprite.color = Color.blue;
        }
        else if(rareType == CardRarity.RARE_TYPE.RARE_2)
        {
            sprite.color = Color.darkMagenta;
        }
        else if(rareType == CardRarity.RARE_TYPE.RARE_3)
        {
            sprite.color = Color.orange;
        }
        else if(rareType == CardRarity.RARE_TYPE.RARE_4)
        {
            sprite.color = Color.green;
        }

    }

    void Update()
    {
        // タイマーが過ぎたら消去
        if (deleteTimer > 0)
        {
            deleteTimer -= Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }

        // ふわふわ浮かせる
        float updown= startPos + Mathf.Cos(Time.time * updownSpeed) * 0.25f;//上下の動き

        transform.position = new Vector2(transform.position.x, updown);

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player")&&!isEnter)
        {
            isEnter = true;
            cardSelect.SetQueue(rareType);

            Destroy(gameObject);
        }

    }
}
