using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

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
            cardSelect.enemyTurnDrawCard += 1;

            Destroy(gameObject);
        }

    }
}
