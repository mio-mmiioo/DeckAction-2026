using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UIの表示切替をする
/// </summary>
public class UIManager : MonoBehaviour
{
    private TurnManager turnManager;

    private bool isPlayerTurn; // プレイヤーターンならtrue

    private bool isSelectTurn;

    void Start()
    {
        turnManager= GetComponent<TurnManager>();
        isPlayerTurn = false;
        SetPlayerUI(false);
        isSelectTurn = false;
    }

    
    void Update()
    {
        if(turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.PLAYER_TURN)
        {
            if(!isPlayerTurn)
            {
                isSelectTurn = true;
                SetPlayerUI(false);
                isPlayerTurn = true;
            }
            else if(!isSelectTurn)
            {
                SetPlayerUI(true);
            }
            
        }
        else if(turnManager.GetCurrentTurn() == TurnManager.TURN_TYPE.ENEMY_TURN)
        {
            SetPlayerUI(false);
            isPlayerTurn = false;
        }

    }


    private void SetPlayerUI(bool enable)
    {
        Image[] image = FindObjectsByType<Image>();

        foreach (Image im in image)
        {
            if (im.CompareTag("PlayerTurn_UI"))
            {
                im.enabled = enable;
            }
        }

    }

    public void SetSelectTurn(bool enable)
    {
        isSelectTurn = enable;
    }
}
