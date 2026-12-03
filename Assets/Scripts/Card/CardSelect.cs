using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// 拾ったカードを選ぶ
/// </summary>

public class CardSelect : MonoBehaviour
{

    private BaseCard baseCard;

    [SerializeField] List<Transform> panelList=new List<Transform>();
    [SerializeField] List<BaseCard> selectList = new List<BaseCard>();

    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    void SetSelectCard()
    {

    }
}
