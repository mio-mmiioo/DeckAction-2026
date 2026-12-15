using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// チュートリアルシーンのボタン用スクリプト
/// </summary>
public class TutorialButton : MonoBehaviour
{
    [SerializeField] private bool isPrevButton;
    [SerializeField] private bool isNextButton;

    void Start()
    {
        
    }

 
    void Update()
    {
        
    }

    public void SetEnable(int page)
    {
        if (isPrevButton)
        {
            if (page > 0)
            {
                GetComponent<Image>().enabled = true;
            }
            else
            {
                GetComponent<Image>().enabled = false;
            }
        }
    }
}
